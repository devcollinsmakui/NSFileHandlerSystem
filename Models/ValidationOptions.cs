using System;

namespace NSFileHandler.Models;
/// <summary>
/// Validation Options class. Handles file validation options
/// </summary>
public class ValidationOptions
{
    /// <summary>
    /// Takes a list of allowed file extensions. e.g. [".pdf", ".docx", ".png", ".jpeg"].
    /// </summary>
    public List<string>? AllowedExtensions {get; set;}
    /// <summary>
    /// Maximum size allowed.
    /// </summary>
    public long? MaxSize {get;set;}

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="allowedExtensions">Takes a list of allowed file extensions. e.g. [".pdf", ".docx", ".png", ".jpeg"].</param>
    /// <param name="maxSize">Maximum size allowed.</param>
    public ValidationOptions(List<string>? allowedExtensions, long? maxSize)
    {
        AllowedExtensions = allowedExtensions;
        MaxSize = maxSize;
    }
}
