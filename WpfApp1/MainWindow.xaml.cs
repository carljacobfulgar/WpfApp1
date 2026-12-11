using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace StudentProfileApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void UpdateLoginButtonState()
        {
            btnLogin.IsEnabled = !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                                 !string.IsNullOrEmpty(pwdPassword.Password);
        }

        private void txtUsername_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateLoginButtonState();
        }

        private void pwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            UpdateLoginButtonState();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = pwdPassword.Password;

            if (username == "student" && password == "wpf2026")
            {
                var profile = new ProfileWindow(username);
                profile.Show();
                Close();
            }
            else
            {
                tbLoginStatus.Text = "Invalid username or password.";
                tbLoginStatus.Foreground = Brushes.Red;
                pwdPassword.Clear();
                pwdPassword.Focus();
            }
        }
    }
}