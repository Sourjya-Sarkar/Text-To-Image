using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Com.Application.Common.Interfaces;
using Com.Application.Common.Settings;

namespace Com.Infrastructure.FilesStorage;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _rootFolderPath;
    private readonly IOptions<LocalFileStorageSettings> _options; 
    private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

    public LocalFileStorageService(IOptions<LocalFileStorageSettings> options)
    {
        _rootFolderPath = Path.Combine("wwwroot", "uploads");
        Directory.CreateDirectory(_rootFolderPath);
        _options = options;
    }

    public async Task<List<string>> SaveFilesAsync(IEnumerable<IFormFile> files, string folder, CancellationToken cancellationToken = default)
    {
        var folderPath = CreateFolderPath(folder);
        var saveTasks = files.Select(file => SaveFileAsync(file, folderPath, file.Name, cancellationToken));

        return (await Task.WhenAll(saveTasks)).ToList();
    }

    public async Task<List<FileStream>> GetFilesAsync(string folder, IEnumerable<string> fileNames, CancellationToken cancellationToken = default)
    {
        var folderPath = CreateFolderPath(folder);
        var retrievalTasks = fileNames.Select(fileName => GetFileStreamAsync(folderPath, fileName, cancellationToken));

        return (await Task.WhenAll(retrievalTasks)).ToList();
    }

    public async Task<FileStream> GetFileAsync(string folder, string systemName, CancellationToken cancellationToken = default)
    {
        var folderPath = CreateFolderPath(folder);
        return await GetFileStreamAsync(folderPath, systemName, cancellationToken);
    }

    public async Task DeleteFileAsync(string folder, string systemName, CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_rootFolderPath, folder, systemName);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {systemName}");
        }

        await Task.Run(() => File.Delete(filePath), cancellationToken);
    }

    public async Task DeleteFilesAsync(string folder, IEnumerable<string> fileNames, CancellationToken cancellationToken = default)
    {
        var deleteTasks = fileNames.Select(fileName => DeleteFileAsync(folder, fileName, cancellationToken));
        await Task.WhenAll(deleteTasks);
    }

    public async Task DeleteFolderAsync(string folder, CancellationToken cancellationToken = default)
    {
        var folderPath = Path.Combine(_rootFolderPath, folder);
        if (!Directory.Exists(folderPath))
        {
            throw new DirectoryNotFoundException($"Folder not found: {folder}");
        }

        await Task.Run(() => Directory.Delete(folderPath, true), cancellationToken);
    }

    private async Task<FileStream> GetFileStreamAsync(string folderPath, string systemName, CancellationToken cancellationToken)
    {
        var filePath = Path.Combine(folderPath, systemName);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"File not found: {systemName}");
        }

        return await Task.Run(() => new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4096, true), cancellationToken);
    }

    private string CreateFolderPath(string folder)
    {
        var folderPath = Path.Combine(_rootFolderPath, folder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
        return folderPath;
    }

    public async Task<string> SaveFileAsync(IFormFile file, string folder, string fileName, CancellationToken cancellationToken)
    {
        var folderPath = CreateFolderPath(folder);
        var filePath = Path.Combine(folderPath, fileName);

        await _semaphore.WaitAsync(cancellationToken); // Wait for the semaphore

        try
        {
            using (var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, true))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }
        }
        finally
        {
            _semaphore.Release(); // Release the semaphore
        }

        return fileName;
    }
}
