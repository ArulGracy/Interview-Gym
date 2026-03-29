using Microsoft.AspNetCore.Http;

namespace ProIdentity.Infrastructure.Services
{
    public class FileStorageService
    {
        public async Task<string> SaveFileAsync(IFormFile file)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "uploads");

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var filePath = Path.Combine(folder, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return filePath;
        }
    }
}
