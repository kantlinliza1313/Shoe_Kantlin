using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace Shoe_Kantlin.Converters
{
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                string fileName = value as string;
                if (string.IsNullOrEmpty(fileName))
                    return new BitmapImage(new Uri("/Shoe_Kantlin;component/Resource/no-image.png", UriKind.Relative));

                // Путь к папке с изображениями
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resource", fileName);

                if (File.Exists(fullPath))
                    return new BitmapImage(new Uri(fullPath, UriKind.Absolute));

                // Пробуем как ресурс
                return new BitmapImage(new Uri($"/Shoe_Kantlin;component/Resource/{fileName}", UriKind.Relative));
            }
            catch
            {
                return new BitmapImage(new Uri("/Shoe_Kantlin;component/Resource/no-image.png", UriKind.Relative));
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}