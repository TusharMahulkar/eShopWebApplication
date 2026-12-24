using Azure;
using eShopWebApplication.Services.IServiceInterface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eShopWebApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileController : ControllerBase
    {
        private readonly IBlobStorageService _blobStorageService;

        public FileController(IBlobStorageService blobStorageService)
        {
            _blobStorageService = blobStorageService;
        }


        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFile(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("Please select a valid file.");
            }

            string fileName = await _blobStorageService.UploadFileAsync(file);

            return Ok(new
            {
                Message = "File uploaded successfully.",
                FileName = fileName
            });
        }


        [HttpGet("download/{fileName}")]
        public async Task<IActionResult> DownloadFile(string fileName)
        {
            try
            {
                var result = await _blobStorageService.DownloadFileAsync(fileName);
                return File(result.Content, result.ContentType ?? "application/octet-stream", fileName);
            }
            catch (RequestFailedException ex)
                when (ex.Status == 404)
            {
                return NotFound("File not found.");
            }
        }
    }
}
