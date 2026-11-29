using Azure.Storage.Blobs;

namespace ProductApi.Service
{
    public class BlobService
    {
        private readonly IConfiguration _configuration;
        private readonly BlobServiceClient _blobServiceClient;

        public BlobService(BlobServiceClient blobServiceClient, IConfiguration configuration)
        {
            _blobServiceClient = blobServiceClient;
            _configuration = configuration;
        }

        public async Task<string>UploadFile(IFormFile file)
        {
            var containerName = _configuration["AzureBlob:ContainerName"];
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName); 
            var fileName = Guid.NewGuid().ToString()+Path.GetExtension(file.FileName);
            var blobClient=containerClient.GetBlobClient(fileName);
            using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream);
            return fileName;
        }

        public async Task<Stream>DownloadFile(string blobName)
        {
            var containerName = _configuration["AzureBlob:ContainerName"];
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            var response = await blobClient.DownloadStreamingAsync();
            return response.Value.Content;
        }
        public async Task DeleteFile(String blobName)
        {
            var containerName = _configuration["AzureBlob:ContainerName"];
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.DeleteIfExistsAsync();
        }
    }
}
