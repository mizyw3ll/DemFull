using Rubkin13.Database;
using Rubkin13.Helper;
using Rubkin13.Static;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Rubkin13
{
    public partial class MainWindow : Window
    {
        private Rubkin13Entities _db = new Rubkin13Entities();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GhostButton_MouseDown(object sender, MouseButtonEventArgs e)
        {
            new ProductWindow().Show();
            Close();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginTextBox.Text;
            var password = PasswordBox.Password;

            var user = _db.User.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user == null)
            {
                MessageHelper.ShowError("Пользователь не найден!");
                return;
            }
            CurrentSession.CurrentUser = user;
            new ProductWindow().Show();
            Close();

        }
    }
}
