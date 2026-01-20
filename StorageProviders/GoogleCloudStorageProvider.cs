using System;
using System.Threading.Tasks;
using Google.Cloud.Storage.V1;

namespace NSFileHandler.StorageProviders;
/// <summary>
/// Handles google cloud storage provider.
/// </summary>
public class GoogleCloudStorageProvider
{
    /// <summary>
    /// Uploads to Google cloud storage provider
    /// </summary>
    /// <param name="bucketName">takes the directory to which the file will be uploaded as string </param>
    /// <param name="localPath">takes the path of the file to be uploaded.</param>
    /// <param name="fileName">takes the new name for the uploaded file</param>
    /// <returns>awaitable Task.</returns>
    public static async Task UploadToGCP(string bucketName, string localPath, string fileName)
    {
        var storage = StorageClient.Create();
        await using var fileStream = File.OpenRead(localPath);

        storage.UploadObject(bucketName, fileName, null,fileStream);
    }
}
