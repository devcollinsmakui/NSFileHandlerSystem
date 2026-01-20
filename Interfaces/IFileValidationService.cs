using System;
using Microsoft.AspNetCore.Http;
using NSFileHandler.Models;

namespace NSFileHandler.Interfaces;
/// <summary>
/// Validates files before processing
/// </summary>
public interface IFileValidationService
{
    /// <summary>
    /// Validates files based on size and file type
    /// </summary>
    /// <param name="boundary">takes boundary value</param>
    /// <param name="stream">File stream to be validated</param>
    /// <param name="options">Validation options () </param>
    /// <returns>true or false</returns>
    Task<bool> ValidateFileAsync(string boundary, Stream stream, ValidationOptions options);
}
