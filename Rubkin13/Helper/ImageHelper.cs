using System;
using System.IO;
using System.Windows.Media.Imaging;

namespace Rubkin13.Helper
{
    public class ImageHelper
    {
        private static string _dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory);
        private static string _default = Path.Combine(_dir, "Res", "picture.png");

        public static void DeletePhoto(string name)
        {
            try
            {
                string path = Path.Combine(_dir, name);
                if (File.Exists(path) && !string.IsNullOrEmpty(name))
                    File.Delete(path);

            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка удаления фото: " + ex.Message);
                return;
            }
        }

        public static string GetPhotoPath(string name) =>
            string.IsNullOrEmpty(name) || !File.Exists(Path.Combine(_dir, name))
            ? _default
            : Path.Combine(_dir, name);


        public static string SavePhoto(string path)
        {
            try
            {
                var img = new BitmapImage(new Uri(path));

                if (img.PixelHeight > 200 || img.PixelWidth > 300)
                {
                    MessageHelper.ShowError("Фото превышает допустимые значения (300 на 200)!");
                    return null;
                }

                string name = Path.Combine("Res", $"p_{Guid.NewGuid()}.png");
                File.Copy(path, Path.Combine(_dir, name));
                return name;

            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка сохранения фото: " + ex.Message);
                return null;
            }
        }

        public static BitmapImage LoadPhoto(string path)
        {
            var img = new BitmapImage();
            img.BeginInit();
            img.CacheOption = BitmapCacheOption.OnLoad;
            img.UriSource = new Uri(path, UriKind.Absolute);
            img.EndInit();
            return img;
        }
    }
}
