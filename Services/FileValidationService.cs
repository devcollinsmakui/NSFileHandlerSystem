using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.WebUtilities;
using NSFileHandler.Interfaces;
using NSFileHandler.Models;

namespace NSFileHandler.Services;

public class FileValidationService: IFileValidationService
{
    public async Task<bool> ValidateFileAsync(string boundary, Stream stream, ValidationOptions options)
    {
        var reader = new MultipartReader(boundary, stream);

        var section = await reader.ReadNextSectionAsync();

        while (section != null)
        {
            var fileSection = section.AsFileSection();
            if (fileSection != null)
            {
                if (IsFileExtensionAllowed(fileSection.FileName, options.AllowedExtensions) && IsFIleWithinLimit(stream, options.MaxSize))
                {
                    return true;
                }
            }
            section = await reader.ReadNextSectionAsync();
        }
        return false;
    }

    //By extension
    public static bool IsFileExtensionAllowed(string filePath, List<string>? allowedExtensions)
    {
        var extension = Path.GetExtension(filePath);
        bool isAllowed = (allowedExtensions == null || allowedExtensions.Contains(extension)) ? true : false;
        return isAllowed;
    }

    //By maximum size
    public static bool IsFIleWithinLimit(Stream stream, long? limitSize)
    {
        if (stream.Length > limitSize && limitSize != null)
        {
            return false;
        }
        return true;
    }

}
