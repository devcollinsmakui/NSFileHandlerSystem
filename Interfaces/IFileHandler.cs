using System;
using Amazon;
using Microsoft.AspNetCore.Http;
using NSFileHandler.Enums;
using NSFileHandler.Models;

namespace NSFileHandler.Interfaces;
/// <summary>
/// 
/// </summary>
public interface IFileHandler
{
    /// <summary>
    /// Handles file uploading
    /// </summary>
    /// <param name="files">Takes IFormfile input</param>
    /// <returns></returns>
    Task Upload(IFormFile files);

    /// <summary>
    /// Submit uploaded file/files 
    /// </summary>
    /// <param name="metadata">File Metadata instance </param>
    /// <param name="storage"> Takes an enum that specifies the Storageprovider</param>
    /// <param name="uploadContainer">Parent directory/bucket/container where file will be stored</param>
    /// <param name="accessKey">takes access key as a string for AWS storage provider and null for other types of storage provider.</param>
    /// <param name="secretkey">takes secret key as a string for AWS storage provider and null for other types of storage provider.</param>
    /// <param name="regionEndpoint">takes RegionEndpoint for AWS storage provider and null for other types of storage provider.</param>
    /// <returns></returns>
    Task SaveUploadStreamAsync(FileMetadata metadata, StorageProvider storage, string uploadContainer, string? accessKey, string? secretkey, RegionEndpoint? regionEndpoint);
    /// <summary>
    /// Uploads files to a temporary storage for further actions;
    /// </summary>
    /// <param name="container">specifies the temporary folder/directory</param>
    /// <param name="boundary">value of boundary/string segment as a string</param>
    /// <param name="stream">takes the HTTP request stream</param>
    /// <returns></returns>
    Task<FileMetadata> UploadToTemporary(string container, string boundary, Stream stream);
    /// <summary>
    /// Deletes the specified file.
    /// </summary>
    /// <param name="fileName">name/path of the file to be deleted</param>
    void DeleteFile(string fileName);

    /// <summary>
    /// Downloads the specified file.
    /// </summary>
    /// <param name="filePath">path of the file to be downloaded.</param>
    /// <param name="cancellationToken">cancellation token.</param>
    /// <returns></returns>
    Task<MemoryStream?> DownLoadStreamAsync(string filePath, CancellationToken cancellationToken);
}
