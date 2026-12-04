using StoreService.Models;

namespace StoreService.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _storagePath;
        public FileStorageService(IWebHostEnvironment environment)
        {
            _storagePath = Path.Combine(environment.ContentRootPath, "Storage");
            Directory.CreateDirectory(_storagePath);
        }
        public async Task<Artifact> SaveAsync(IFormFile file, CancellationToken cancellationToken)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is empty.");
            }
            const long maxFileSize = 1024 * 1024 * 67;
            if (file.Length > maxFileSize)
            {
                throw new ArgumentException("File is too large");
            }
            string id = Guid.NewGuid().ToString();
            string originalFileName = Path.GetFileName(file.FileName);
            string extention = Path.GetExtension(originalFileName);
            string storedFileName = id + extention;
            string fullPath = Path.Combine(_storagePath, storedFileName);
            await using (var stream = new FileStream(fullPath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }
            return new Artifact(
                id,
                originalFileName,
                file.Length,
                fullPath
                );
        }
        public Artifact? Get(string id)
        {
            if (!Guid.TryParse(id, out _))
            {
                return null;
            }
            string? filePath = Directory.EnumerateFiles(_storagePath)
                .FirstOrDefault(path => Path.GetFileNameWithoutExtension(path).Equals(id, StringComparison.OrdinalIgnoreCase));
            if (filePath == null)
            {
                return null;
            }
            var fileInfo = new FileInfo(filePath);
            return new Artifact(
                id,
                Path.GetFileName(filePath),
                fileInfo.Length,
                filePath
            );
        }

    }
}