using LibraryApplication.Interfaces.IServices;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

public class LocalFileStorage : IFileStorage
{
    private readonly string _root;
    public LocalFileStorage(IHostEnvironment env) =>
    _root = Path.Combine(env.ContentRootPath, "wwwroot", "uploads", "avatars");

    public async Task<string> SaveAsync(Stream content, string extension, CancellationToken ct = default)
    {
        Directory.CreateDirectory(_root);
        var name = $"{Guid.NewGuid():N}{extension}";         
        await using var fs = File.Create(Path.Combine(_root, name));
        await content.CopyToAsync(fs, ct);
        return $"/uploads/avatars/{name}";
    }

    public void Delete(string url)
    {
        var path = Path.Combine(_root, Path.GetFileName(url));  
        if (File.Exists(path)) File.Delete(path);
    }
}