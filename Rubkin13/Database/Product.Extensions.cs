using Rubkin13.Helper;
using System.Windows;
using System.Windows.Media;

namespace Rubkin13.Database
{
    public partial class Product
    {
        private Brush _discount = new BrushConverter().ConvertFromString("#2E8B57") as Brush;
        private Brush _default = new BrushConverter().ConvertFromString("#7FFF00") as Brush;

        public decimal NewPrice => Price - Price * Discount / 100;
        public Visibility OldPriceVisibility => Discount > 0 ? Visibility.Visible : Visibility.Collapsed;

        public ImageSource PhotoImage => ImageHelper.LoadPhoto(ImageHelper.GetPhotoPath(Photo));

        public Brush RowBg =>
            AmountInStock <= 0
            ? Brushes.LightBlue
            : Discount > 15
                ? _discount
                : Discount > 0
                    ? _default
                    : Brushes.White;

    }
}
