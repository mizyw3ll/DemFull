using Rubkin13.Database;
using Rubkin13.Helper;
using Rubkin13.Static;
using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Rubkin13
{

    public partial class CrudOrderWindow : Window
    {
        private Rubkin13Entities _db = new Rubkin13Entities();
        private Order _order;

        public CrudOrderWindow(int? orderId = null)
        {
            InitializeComponent();
            LoadComboBox();
            if (orderId.HasValue)
            {
                Title = "Редактирование заказа";
                TitleText.Text = "Редактирование заказа";
                LoadOrder(orderId.Value);
            }
            else
            {
                Title = "Доблавние заказа";
                TitleText.Text = "Доблавние заказа";
            }

        }
        private void SetupComboBox(ComboBox comboBox, IEnumerable values, string display)
        {
            comboBox.ItemsSource = values;
            comboBox.SelectedValuePath = "Id";
            comboBox.DisplayMemberPath = display;
            comboBox.SelectedIndex = 0;
        }

        private void LoadComboBox()
        {
            SetupComboBox(UserComboBox, _db.User.ToList(), "FullName");
            SetupComboBox(PickupPointComboBox, _db.PickupPoint.ToList(), "Address");
            SetupComboBox(StatusComboBox, _db.Status.ToList(), "Name");
        }

        private void LoadOrder(int id)
        {
            _order = _db.Order.Find(id);

            if (_order == null)
            {
                Close();
                return;
            }

            IdText.Visibility = Visibility.Visible;
            IdTextBox.Visibility = Visibility.Visible;
            DeleteButton.Visibility = Visibility.Visible;

            IdTextBox.Text = _order.Id.ToString();
            ArticleTextBox.Text = _order.Article.ToString();
            GetCodeTextBox.Text = _order.GetCode.ToString();
            UserComboBox.SelectedValue = _order.UserId;
            PickupPointComboBox.SelectedValue = _order.PickupPointId;
            StatusComboBox.SelectedValue = _order.StatusId;
            OrderDatePicker.SelectedDate = _order.OrderDate;
            DeliveryDatePicker.SelectedDate = _order.Delivery;
        }

        private bool Validate()
        {
            var error = new StringBuilder();

            if (string.IsNullOrWhiteSpace(ArticleTextBox.Text))
                error.AppendLine("Артикул не заполнен!");

            if (string.IsNullOrWhiteSpace(GetCodeTextBox.Text))
                error.AppendLine("Наименование не заполнено!");

            if (DeliveryDatePicker.SelectedDate == null)
                error.AppendLine("Описание не заполнено!");



            if (OrderDatePicker.SelectedDate == null)
                error.AppendLine("Дата заказа не заполнена или заполнена неправильно!");

            if (DeliveryDatePicker.SelectedDate == null)
                error.AppendLine("Дата доставки не заполнена или заполнена неправильно!");

            if (DeliveryDatePicker.SelectedDate < OrderDatePicker.SelectedDate)
                error.AppendLine("Дата доставки не может быть меньше даты заказа!");

            if (error.Length > 0)
            {
                MessageHelper.ShowError(error.ToString());
                return false;
            }
            return true;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageHelper.Confirm("Вы действительно хотите удалить заказ?"))
            {
                _db.Order.Remove(_order);
                _db.SaveChanges();
                MessageHelper.ShowInfo("Успешное удаление заказа!");
                DialogResult = true;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Validate())
                return;

            bool isNew = _order == null;

            if (isNew)
                _order = new Order();


            _order.Article = ArticleTextBox.Text;
            _order.GetCode = GetCodeTextBox.Text;
            _order.UserId = (int)UserComboBox.SelectedValue;
            _order.PickupPointId = (int)PickupPointComboBox.SelectedValue;
            _order.StatusId = (int)StatusComboBox.SelectedValue;
            _order.OrderDate = OrderDatePicker.SelectedDate ?? DateTime.Now;
            _order.Delivery = DeliveryDatePicker.SelectedDate ?? DateTime.Now;

            if (isNew)
                _db.Order.Add(_order);

            _db.SaveChanges();

            MessageHelper.ShowInfo(isNew
                ? "Успешное добавление заказа!"
                : "Успешное редактирование заказа!");
            DialogResult = true;
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
