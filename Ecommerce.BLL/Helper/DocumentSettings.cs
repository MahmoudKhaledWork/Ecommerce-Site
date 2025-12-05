using Microsoft.AspNetCore.Http;

namespace Ecommerce.BLL.Helper
{
    public static class DocumentSettings
    {
        public static async Task<string> UploadFileAsync(IFormFile file, string FolderName)
        {
            if (file == null || file.Length == 0) throw new ArgumentNullException("Inavlid File");

            string FolderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", FolderName);

            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);

            string FileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            string FilePath = Path.Combine(FolderPath, FileName);

            using var stream = new FileStream(FilePath, FileMode.Create);
            await file.CopyToAsync(stream);
            return FileName;
        }
        public static bool DeleteFile(string FileName, string FolderName)
        {
            if (string.IsNullOrEmpty(FileName)) return false;

            string FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Files", FolderName, FileName);
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
                return true;
            }
            return false;

        }
    }
}
