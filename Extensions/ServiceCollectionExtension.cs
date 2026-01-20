using System;
using Microsoft.Extensions.DependencyInjection;
using NSFileHandler.Interfaces;
using NSFileHandler.Services;

namespace NSFileHandler.Extensions;

public static class ServiceCollectionExtension
{
 public static IServiceCollection AddNSFileHandler(this IServiceCollection services)
    {
        services.AddScoped<IFileHandler, StreamingFileHandler>();
        services.AddScoped<IFileValidationService, FileValidationService>();
        services.AddScoped<FileMetadataService>();
        services.AddScoped<UploadProgressTracker>();

        return services;
    }
}
