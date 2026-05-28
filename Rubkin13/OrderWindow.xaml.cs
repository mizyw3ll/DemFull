using Rubkin13.Database;
using Rubkin13.Static;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Rubkin13
{
    /// <summary>
    /// Логика взаимодействия для OrderWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private Rubkin13Entities _db = new Rubkin13Entities();

        public OrderWindow()
        {
            InitializeComponent();
            LoadUI();
            LoadOrders();
        }

        private void LoadUI()
        {
            var role = CurrentSession.CurrentUser?.RoleId;

            CreateButton.Visibility = role == 1 ? Visibility.Visible : Visibility.Collapsed;

            var user = CurrentSession.CurrentUser;
            FullNameText.Text = user.FullName;
        }

        private void LoadOrders()
        {
            _db = new Rubkin13Entities();
            OrderList.ItemsSource = _db.Order.ToList();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            new ProductWindow().Show();
            Close();
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            if (new CrudOrderWindow().ShowDialog() == true)
                LoadOrders();
        }

        private void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            new OrderWindow().Show();
            Close();
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (CurrentSession.CurrentUser?.RoleId != 1)
                return;

            if (new CrudOrderWindow((int)((Border)sender).Tag).ShowDialog() == true)
            {
                LoadOrders();
            }

        }
    }
}
