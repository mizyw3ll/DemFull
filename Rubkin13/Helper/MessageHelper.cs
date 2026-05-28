using System.Windows;

namespace Rubkin13.Helper
{
    public class MessageHelper
    {
        public static void ShowInfo(string message) =>
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);

        public static void ShowError(string message) =>
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

        public static bool Confirm(string message) =>
            MessageBox.Show(message, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
