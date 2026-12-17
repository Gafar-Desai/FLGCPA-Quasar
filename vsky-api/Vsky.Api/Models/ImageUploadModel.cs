using Microsoft.AspNetCore.Http;

namespace Vsky.Api.Models
{
    public class ImageUploadModel
    {
        public string CompanyId { get; set; }

        public IFormFile File { get; set; }
    }
}
