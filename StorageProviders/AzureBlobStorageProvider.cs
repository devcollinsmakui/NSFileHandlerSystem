using System;
using Azure.Identity;
using Azure.Storage.Blobs;

namespace NSFileHandler.StorageProviders;
/// <summary>
/// Handles the Azure Blob storage provider
/// </summary>
public class AzureBlobStorageProvider
{
    /// <summary>
    /// gets or sets the storage path
    /// </summary>
    private static string Uri { get; set; } = "";
    /// <summary>
    /// get the azure storage Uri.
    /// </summary>
    /// <param name="accountName">azure account name</param>
    public static void GetAzurePath(string accountName)
    {
        Uri = $"https://{accountName}.blob.core.windows.net";
    }
    
    /// <summary>
    /// Uploads files/stream to Azure.
    /// </summary>
    /// <param name="containerName">Directory/container where uploaded file/files wikll be stored</param>
    /// <param name="localFilePath">path of the file to be uploaded</param>
    /// <returns>awaitable Task</returns>
    public static async Task UploadFromStreamAsync(string containerName, string localFilePath)
    {
        if(string.IsNullOrEmpty(Uri))
        {
            Console.WriteLine("Missing Uri. please pass 'azure account name' using the method AzureBlobStorageProvider.GetAzurePath(string accountName) to set Uri");
        }
        BlobServiceClient blobServiceClient = new(
           new Uri(Uri),
           new DefaultAzureCredential());
        BlobContainerClient containerClient = await blobServiceClient.CreateBlobContainerAsync(containerName);
        string fileName = Path.GetFileName(localFilePath);
        BlobClient blobClient = containerClient.GetBlobClient(fileName);

        FileStream fileStream = File.OpenRead(fileName);
        await blobClient.UploadAsync(fileStream, true);
        fileStream.Close();
    }

}
