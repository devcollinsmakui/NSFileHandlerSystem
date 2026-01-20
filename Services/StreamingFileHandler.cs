using System;
using System.Threading.Tasks;
using Amazon;
using Google.Apis.Util;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using NSFileHandler.Enums;
using NSFileHandler.Interfaces;
using NSFileHandler.Models;
using NSFileHandler.StorageProviders;

namespace NSFileHandler.Services;

public class StreamingFileHandler : IFileHandler
{
    public void DeleteFile(string filePath)
    {
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }

    public async Task Upload(IFormFile file)
    {
        if (file.Length > 0)
        {
            await LocalStorageProvider.UploadToLocal(file);
        }
    }
    public async Task<FileMetadata> UploadToTemporary(string container, string boundary, Stream stream)
    {
        var reader = new MultipartReader(boundary, stream);

        if (!Directory.Exists(container))
        {
            Directory.CreateDirectory(container);
        }
        var filePath = "";

        var section = await reader.ReadNextSectionAsync();

        while (section != null)
        {
            var fileSection = section.AsFileSection();
            if (fileSection != null)
            {
                filePath = Path.Combine(container, fileSection.FileName);
                await using var fileStream = new FileStream(filePath, FileMode.Create);
                Console.WriteLine(UploadProgressTracker.TrackUploadProgress(fileStream));
                await fileSection.FileStream.CopyToAsync(fileStream);
            }

            section = await reader.ReadNextSectionAsync();
        }
        return FileMetadataService.GetFileMetadata(filePath);
    }

    public async Task SaveUploadStreamAsync(FileMetadata metadata, StorageProvider storage, string uploadContainer, string? accessKey, string? secretKey, RegionEndpoint? regionEndpoint)
    {
        string temporaryPath = metadata.FullPath;
        string fileName = metadata.FileName!;
        if (!File.Exists(temporaryPath))
        {
            switch (storage)
            {
                case StorageProvider.Local:
                    await LocalStorageProvider.UploadStreamToLocalAsync(uploadContainer, temporaryPath, fileName);
                    break;

                case StorageProvider.Aws:
                    AwsS3StorageProvider awsS3 = new AwsS3StorageProvider(accessKey!, secretKey!, regionEndpoint!);
                    await awsS3.UploadToAwsS3(temporaryPath, fileName, uploadContainer);
                    break;

                case StorageProvider.Azure:
                    await AzureBlobStorageProvider.UploadFromStreamAsync(temporaryPath, uploadContainer);
                    break;

                case StorageProvider.Gcp:
                    await GoogleCloudStorageProvider.UploadToGCP(uploadContainer, temporaryPath, fileName);
                    break;

                default:
                    await LocalStorageProvider.UploadStreamToLocalAsync(uploadContainer, temporaryPath, fileName);
                    break;

            }
        }
    }

    public async Task<MemoryStream?> DownLoadStreamAsync(string filePath, CancellationToken cancellationToken)
    {
        if (File.Exists(filePath))
        {
            var memory = new MemoryStream();
            using (var fileStream = new FileStream(filePath, FileMode.Open))
            {
                await fileStream.CopyToAsync(memory, cancellationToken);
            }
            memory.Position = 0;
            return memory;
        }
        else return null;
    }

}
