using ProIdentity.Shared.Constants;

namespace ProIdentity.Shared.Helpers
{
    public static class FileHelper
    {
        public static string GenerateFilePath(string fileName)
        {
            var folder = Path.Combine(Directory.GetCurrentDirectory(), AppConstants.UploadFolder);

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            return Path.Combine(folder, fileName);
        }
    }
}
