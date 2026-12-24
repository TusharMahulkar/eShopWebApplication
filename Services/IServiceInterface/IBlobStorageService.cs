namespace eShopWebApplication.Services.IServiceInterface
{
    public interface IBlobStorageService
    {
        Task<string> UploadFileAsync(IFormFile file);
        Task<(Stream Content, string ContentType)> DownloadFileAsync(string fileName);
    }
}
