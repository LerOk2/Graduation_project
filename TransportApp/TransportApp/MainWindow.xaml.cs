using System.Windows;
using System.Windows.Controls;

namespace TransportApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }


        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.login == login && u.password == password);

            if (user != null)
            {
                ErrorMessage.Text = "";

                {
                    MessageBox.Show($"Добро пожаловать, {user.role}!", "Авторизация", MessageBoxButton.OK, MessageBoxImage.Information);

                    Window nextWindow = user.role switch
                    {
                        "Кладовщик" => new StorekeeperWindow(),
                        "Оператор" => new OperatorWindow(),
                        "Менеджер" => new ManagerWindow(),
                        "Логист" => new LogistWindow(),
                        "Бухгалтер" => new AccountantWindow(),
                        "Администратор" => new AdminWindow(),
                        _ => null
                    };

                    if (nextWindow != null)
                    {
                        nextWindow.Show();
                        this.Close();
                    }

                    /*"Кладовщик" => new StorekeeperWindow(),
                    "Оператор" => new OperatorWindow(),
                    "Менеджер" => new ManagerWindow(),
                    "Логист" => new LogistWindow(),
                    "Администратор" => new AdminWindow(),
                    _ => null*/
                };

        
                }

            else
            {
                ErrorMessage.Text = "Неверный логин или пароль!";
            }
        }

    }
}
