using Microsoft.Win32;
using Rubkin13.Database;
using Rubkin13.Helper;
using System.Collections;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Rubkin13
{
    public partial class CrudProductWindow : Window
    {
        private Rubkin13Entities _db = new Rubkin13Entities();
        private Product _product;
        private string _selectPhotoPath;

        public CrudProductWindow(int? productId = null)
        {
            InitializeComponent();
            LoadComboBox();
            if (productId.HasValue)
            {
                Title = "Редактирование товара";
                TitleText.Text = "Редактирование товара";
                LoadProduct(productId.Value);
            }
            else
            {
                Title = "Доблавние товара";
                TitleText.Text = "Доблавние товара";
                LoadProductPhoto(ImageHelper.GetPhotoPath(null));
            }

        }
        private void SetupComboBox(ComboBox comboBox, IEnumerable values)
        {
            comboBox.ItemsSource = values;
            comboBox.SelectedValuePath = "Id";
            comboBox.DisplayMemberPath = "Name";
            comboBox.SelectedIndex = 0;
        }

        private void LoadComboBox()
        {
            SetupComboBox(UnitComboBox, _db.Unit.ToList());
            SetupComboBox(SupplierComboBox, _db.Supplier.ToList());
            SetupComboBox(ProdcuerComboBox, _db.Producer.ToList());
            SetupComboBox(CategoryComboBox, _db.Category.ToList());
        }

        private void LoadProductPhoto(string path)
        {
            var bitmap = ImageHelper.LoadPhoto(path);
            if (bitmap != null)
                PhotoImg.Source = bitmap;
        }

        private void LoadProduct(int id)
        {
            _product = _db.Product.Find(id);

            if (_product == null)
            {
                Close();
                return;
            }

            IdText.Visibility = Visibility.Visible;
            IdTextBox.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            IdTextBox.Text = _product.Id.ToString();
            ArticleTextBox.Text = _product.Article.ToString();
            NameTextBox.Text = _product.Name.ToString();
            DescriptionTextBox.Text = _product.Description.ToString();
            PriceTextBox.Text = _product.Price.ToString("F2");
            DiscountTextBox.Text = _product.Discount.ToString();
            AmountInStockTextBox.Text = _product.AmountInStock.ToString();
            UnitComboBox.SelectedValue = _product.UnitId;
            SupplierComboBox.SelectedValue = _product.SupplierId;
            ProdcuerComboBox.SelectedValue = _product.ProducerId;
            CategoryComboBox.SelectedValue = _product.CategoryId;

            LoadProductPhoto(ImageHelper.GetPhotoPath(_product.Photo));
        }

        private bool Validate()
        {
            var error = new StringBuilder();

            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
                error.AppendLine("Артикул не заполнен!");

            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
                error.AppendLine("Наименование не заполнено!");

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
                error.AppendLine("Описание не заполнено!");

            if (!decimal.TryParse(DiscountTextBox.Text, out var d) || d < 0 || d > 100)
                error.AppendLine("Скидка не заполнена или заполнена неправильно! (от 0 до 100)");

            if (!decimal.TryParse(PriceTextBox.Text, out var p) || p < 0)
                error.AppendLine("Цена не заполнена или заполнена неправильно! (не меньше 0)");

            if (!int.TryParse(AmountInStockTextBox.Text, out var a) || a < 0)
                error.AppendLine("Скидка не заполнена или заполнена неправильно! (не меньше 0)");

            if (error.Length > 0)
            {
                MessageHelper.ShowError(error.ToString());
                return false;
            }
            return true;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageHelper.Confirm("Вы действительно хотите удалить товар?"))
            {
                var hasProductInOrder = _db.OrderItem.Any(pio => pio.ProductId == _product.Id);
                if (hasProductInOrder)
                {
                    MessageHelper.ShowError("Продукт нельзя удалить, т.к. он находится в заказах!");
                    return;
                }

                if (_product != null && !string.IsNullOrEmpty(_product.Photo))
                    ImageHelper.DeletePhoto(_product.Photo);

                _db.Product.Remove(_product);
                _db.SaveChanges();
                MessageHelper.ShowInfo("Успешное удаление товара!");
                DialogResult = true;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate())
                return;

            bool isNew = _product == null;

            if (isNew)
                _product = new Product();

            _product.Article = ArticleTextBox.Text;
            _product.Name = NameTextBox.Text;
            _product.Description = DescriptionTextBox.Text;
            _product.Price = decimal.Parse(PriceTextBox.Text);
            _product.Discount = decimal.Parse(DiscountTextBox.Text);
            _product.AmountInStock = int.Parse(AmountInStockTextBox.Text);
            _product.UnitId = (int)UnitComboBox.SelectedValue;
            _product.SupplierId = (int)SupplierComboBox.SelectedValue;
            _product.ProducerId = (int)ProdcuerComboBox.SelectedValue;
            _product.CategoryId = (int)CategoryComboBox.SelectedValue;


            if (!string.IsNullOrEmpty(_selectPhotoPath))
            {
                string fileName = ImageHelper.SavePhoto(_selectPhotoPath);
                if (string.IsNullOrEmpty(fileName))
                    return;

                if (!isNew)
                    ImageHelper.DeletePhoto(_product.Photo);

                _product.Photo = fileName;
            }


            if (isNew)
                _db.Product.Add(_product);

            _db.SaveChanges();

            MessageHelper.ShowInfo(isNew
                ? "Успешное добавление товара!"
                : "Успешное редактирование товара!");
            DialogResult = true;
        }

        private void AddPhoto_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "Выбор фотографии",
                Filter = $"(*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg"
            };
            if (openFileDialog.ShowDialog() == true)
            {
                _selectPhotoPath = openFileDialog.FileName;
                LoadProductPhoto(_selectPhotoPath);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
