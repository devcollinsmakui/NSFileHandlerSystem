using System;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Http;

namespace NSFileHandler.StorageProviders;

public class LocalStorageProvider
{
    public void DeleteFile(string fileName)
    {
        if (fileName != null)
        {
            var filePath = Path.Combine("Uploads", fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    public static async Task UploadToLocal(IFormFile file)
    {
        if (!Directory.Exists("Uploads"))
        {
            Directory.CreateDirectory("Uploads");
        }
        var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), "Uploads");

        var fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName!.Trim('"');

        var fullPath = Path.Combine(pathToSave, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

    }

   //Upload by stream
    public static async Task UploadStreamToLocalAsync(string container, string localFilePath, string fileName)
    {
        if (!Directory.Exists(container))
        {
            Directory.CreateDirectory(container);
        }
        var filePath = Path.Combine(container, fileName);
        await using var stream = new FileStream(filePath, FileMode.Create);
        using (var temporaryStream = new FileStream(localFilePath, FileMode.Open))
        {
            await temporaryStream.CopyToAsync(stream);
        }
    }

}
