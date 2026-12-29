using System;
using System.IO;
using System.Threading.Tasks;
using Xamarin.Essentials;

namespace SDE.CiudadAbierta
{
    public static class LocalProfile
    {
        public static string Name => Preferences.Get("profile_name", "Ciudadano");
        public static string Sector => Preferences.Get("profile_sector", "Santo Domingo Este");
        public static string Photo => Preferences.Get("profile_photo", "");
        public static string FirstName => Name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)[0];
        public static void Save(string name, string sector, string photo)
        {
            Preferences.Set("profile_name", name.Trim());
            Preferences.Set("profile_sector", sector.Trim());
            Preferences.Set("profile_photo", photo ?? "");
        }
    }

    public static class LocalPhotos
    {
        static string Folder => Path.Combine(FileSystem.AppDataDirectory, "photos");
        public static async Task<string> PickAsync()
        {
            var selected = await FilePicker.PickAsync(new PickOptions {
                PickerTitle = "Selecciona una fotografía", FileTypes = FilePickerFileType.Images });
            if (selected == null) return null;
            var extension = Path.GetExtension(selected.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
                throw new InvalidOperationException("Selecciona una imagen JPG, PNG o WEBP.");
            Directory.CreateDirectory(Folder);
            var target = Path.Combine(Folder, Guid.NewGuid().ToString("N") + extension);
            try
            {
                using (var input = await selected.OpenReadAsync())
                using (var output = File.Create(target))
                {
                    var buffer = new byte[81920];
                    int count; long total = 0;
                    while ((count = await input.ReadAsync(buffer, 0, buffer.Length)) > 0)
                    {
                        total += count;
                        if (total > 6 * 1024 * 1024)
                            throw new InvalidOperationException("Cada imagen puede tener un máximo de 6 MB.");
                        await output.WriteAsync(buffer, 0, count);
                    }
                    if (total == 0) throw new InvalidOperationException("La imagen está vacía.");
                }
                return target;
            }
            catch { Delete(target); throw; }
        }
        public static void Delete(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            var full = Path.GetFullPath(path);
            var folder = Path.GetFullPath(Folder) + Path.DirectorySeparatorChar;
            if (full.StartsWith(folder, StringComparison.OrdinalIgnoreCase) && File.Exists(full))
                File.Delete(full);
        }
    }
}
