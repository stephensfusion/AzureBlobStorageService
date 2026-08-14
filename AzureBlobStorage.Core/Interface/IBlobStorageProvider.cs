using Azure.Storage.Blobs;
using AzureBlobStorage.Core.Model;

namespace AzureBlobStorage.Core.Interface;

public interface IBlobStorageProvider
{

    public async Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<Stream> DownloadAsync(string path, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public bool ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<Filemetadata> GetMetadataAsync(string path, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task UpdateMetadataAsync(string path, Filemetadata metadata, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task UploadAsync(string path, Stream content, Filemetadata metadata, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }
}
