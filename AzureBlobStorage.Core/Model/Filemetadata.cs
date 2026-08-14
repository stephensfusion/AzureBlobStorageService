namespace AzureBlobStorage.Core.Model;

public class Filemetadata
{
      public string FileName { get; init; } = string.Empty;
  public string FileType { get; init; } = string.Empty;
  public long FileSize { get; init; }
  public DateTime DateCreated { get; init; } = DateTime.UtcNow;
}
