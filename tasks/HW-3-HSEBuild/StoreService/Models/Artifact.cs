namespace StoreService.Models;

public class Artifact
{
    public string Id { get; set; }
    public string FileName { get; set; }
    public long SizeBytes { get; set; }
    public string StoragePath { get; set; }

    public Artifact(
        string id,
        string fileName,
        long sizeBytes,
        string storagePath)
    {
        Id = id;
        FileName = fileName;
        SizeBytes = sizeBytes;
        StoragePath = storagePath;
    }
}
