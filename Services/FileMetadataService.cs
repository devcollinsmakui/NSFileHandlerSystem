using System;
using NSFileHandler.Models;

namespace NSFileHandler.Services;
/// <summary>
/// Handles file metadata
/// </summary>
public class FileMetadataService 
{
    /// <summary>
    /// Takes the exact file path to fetch its metadata.
    /// </summary>
    /// <param name="filePath">file path</param>
    /// <returns> file information: name, size, location, full path, creation time, modified time, last accessed time, file extension</returns>
    public static FileMetadata GetFileMetadata(string filePath)
    {
        FileInfo fileInfo = new FileInfo(filePath);
       
        FileMetadata fileMetadata = new FileMetadata()
        {
            FileName = fileInfo.Name,
            Size = fileInfo.Length,
            Location = fileInfo.DirectoryName,
            FullPath = fileInfo.FullName,
            CreationTime = fileInfo.CreationTime,
            ModifiedTime = fileInfo.LastWriteTime,
            LastAccessedTime = fileInfo.LastAccessTime,
            FileExtension = fileInfo.Extension.ToString()
        };
        return fileMetadata;
    }
    
}
