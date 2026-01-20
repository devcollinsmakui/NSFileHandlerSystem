using System;

namespace NSFileHandler.Models;
/// <summary>
/// Handles file information: name, size, location, full path, creation time, modified time, last accessed time, file extension.
/// </summary>
public class FileMetadata
{
    /// <summary>
    /// gets or sets name of the file
    /// </summary>
    public string? FileName {get;set;}
    /// <summary>
    /// gets or sets the size of the file in bytes
    /// </summary>
    public long Size {get; set;}
    /// <summary>
    /// gets or sets parent directory path
    /// </summary>
    public string? Location {get;set;}
    /// <summary>
    /// get or sets full path for the file. directory path plus file name.
    /// </summary>
    public required string FullPath {get;set;}
    /// <summary>
    /// gets or sets the time when the file was created.
    /// </summary>
    public DateTime CreationTime {get; set;}
    /// <summary>
    /// gets or sets the time when file was last modified
    /// </summary>
    public DateTime ModifiedTime {get;set;}
    /// <summary>
    /// gets or sets the time when the file was last accessed
    /// </summary>
    public DateTime LastAccessedTime {get; set;}
    /// <summary>
    /// gets or sets the file extension e.g ".pdf",".docx"
    /// </summary>
    public string? FileExtension {get;set;}
}
