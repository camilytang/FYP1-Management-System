using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;

public class FileStorageService
{
  private readonly string _fileStoragePath;

  public FileStorageService(IConfiguration configuration, IWebHostEnvironment env)
  {
    // Get the file storage path based on the environment
    if (env.IsDevelopment())
    {
      // Local development path
      _fileStoragePath = Path.Combine(Directory.GetCurrentDirectory(), configuration.GetValue<string>("FileStorage:DevelopmentPath"));
    }
    else
    {
      // Production path
      _fileStoragePath = configuration.GetValue<string>("FileStorage:ProductionPath");
    }
  }

  public string SaveFile(IFormFile file, string userFolder)
  {
    string userFolderPath = Path.Combine(_fileStoragePath, userFolder);

    // Ensure the directory exists, create it if not
    if (!Directory.Exists(userFolderPath))
    {
      Directory.CreateDirectory(userFolderPath);
    }

    string filePath = Path.Combine(userFolderPath, file.FileName);

    // Handle file name collision (versioning)
    int version = 1;
    while (System.IO.File.Exists(filePath))
    {
      string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
      string fileExtension = Path.GetExtension(file.FileName);
      filePath = Path.Combine(userFolderPath, $"{fileNameWithoutExtension}_v{version++}{fileExtension}");
    }

    // Save the file
    using (var stream = new FileStream(filePath, FileMode.Create))
    {
      file.CopyTo(stream);
    }

    return filePath;  // Return the file path for database update
  }
}
