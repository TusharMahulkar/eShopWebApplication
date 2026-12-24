using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using eShopWebApplication.Services.IServiceInterface;

namespace eShopWebApplication.Services
{
    
    public class BlobStorageService : IBlobStorageService
    {
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(BlobContainerClient containerClient)
        {
            _containerClient = containerClient;
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            string fileName = $"{Guid.NewGuid()}_" + Path.GetFileName(file.FileName);
           
            BlobClient blobClient =   _containerClient.GetBlobClient(fileName);

            using Stream stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, new BlobUploadOptions
                {
                    HttpHeaders = new BlobHttpHeaders
                    {
                        ContentType = file.ContentType
                    }
                });

            return fileName;
        }

        public async Task<(Stream Content, string ContentType)> DownloadFileAsync(string fileName)
        {
            BlobClient blobClient = _containerClient.GetBlobClient(fileName);
            BlobDownloadStreamingResult response = await blobClient.DownloadStreamingAsync();

            return (response.Content, response.Details.ContentType);
        }

    }
}
