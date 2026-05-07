using BCrypt.Net;
using Org.BouncyCastle.Crypto.Generators;
using PeriodTrackerWPF.Data;
using PeriodTrackerWPF.Models;
using System.Windows;
using System.Windows.Controls;

namespace PeriodTrackerWPF
{
    public partial class MainWindow : Window
    {
        private DatabaseConnection _db = new DatabaseConnection();

        public MainWindow()
        {
            InitializeComponent();
        }
        private void GetStartedButton_Click(object sender, RoutedEventArgs e)
        {
            WelcomePanel.Visibility = Visibility.Hidden;
            LoginBorder.Visibility = Visibility.Visible;

            if (_db.TestConnection())
            {
                LoginMessageText.Text = "✓ Database connected";
                LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80));
            }
            else
            {
                LoginMessageText.Text = "✗ Database connection failed";
                LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
            }
        }
        private void CloseLoginButton_Click(object sender, RoutedEventArgs e)
        {
            LoginBorder.Visibility = Visibility.Hidden;
            WelcomePanel.Visibility = Visibility.Visible;
            LoginMessageText.Text = "";
        }
        private void CloseSignUpButton_Click(object sender, RoutedEventArgs e)
        {
            SignUpBorder.Visibility = Visibility.Hidden;
            LoginBorder.Visibility = Visibility.Visible;
            SignUpMessageText.Text = "";
        }
        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
            string password = PasswordBox.Password;

            // no empty fields
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                LoginMessageText.Text = "Please enter email and password";
                LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                return;
            }

            if (!email.Contains("@")) // has to have an @ in the email
            {
                LoginMessageText.Text = "Please enter a valid email";
                LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                return;
            }
            try
            {
                LoginMessageText.Text = "Logging in...";
                LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(233, 30, 99));

                // find user by email
                User user = _db.GetUserByEmail(email);

                // check if user exists and password is correct
                if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    // check if email is verified
                    if (!user.IsEmailConfirmed)
                    {
                        LoginMessageText.Text = "Please verify your email first";
                        LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                            System.Windows.Media.Color.FromRgb(244, 67, 54));
                        return;
                    }

                    // open dashboard
                    DashboardWindow dashboard = new DashboardWindow(user);
                    dashboard.Show();

                    // close login window
                    this.Close();
                }
                else
                {
                    LoginMessageText.Text = "Invalid email or password";
                    LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(244, 67, 54));
                }
            }
            catch (Exception ex)
            {
                LoginMessageText.Text = $"Error: {ex.Message}";
                LoginMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
            }
        }

        private void SignUpLink_Click(object sender, RoutedEventArgs e)
        {
            // clear login fields
            EmailBox.Clear();
            PasswordBox.Clear();
            LoginMessageText.Text = "";

            // switch to signup
            LoginBorder.Visibility = Visibility.Hidden;
            SignUpBorder.Visibility = Visibility.Visible;
        }

        private void LogInLink_Click(object sender, RoutedEventArgs e)
        {
            // clear signup fields
            UsernameBox.Clear();
            SignUpEmailBox.Clear();
            SignUpPasswordBox.Clear();
            SignUpMessageText.Text = "";

            // switch to login
            SignUpBorder.Visibility = Visibility.Hidden;
            LoginBorder.Visibility = Visibility.Visible;
        }

        private void CreateAccountButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text.Trim();
            string email = SignUpEmailBox.Text.Trim();
            string password = SignUpPasswordBox.Password;

            // no empty fields
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                SignUpMessageText.Text = "Please fill in all fields";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                return;
            }

            if (username.Length < 5)
            {
                SignUpMessageText.Text = "Username must be at least 5 characters";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                return;
            }

            if (!email.Contains("@"))
            {
                SignUpMessageText.Text = "Please enter a valid email";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                return;
            }

            if (password.Length < 6)
            {
                SignUpMessageText.Text = "Password must be at least 6 characters";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
                return;
            }

            try
            {
                SignUpMessageText.Text = "Creating account...";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(233, 30, 99));

                // hash the password
                string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                // create new user
                User newUser = new User
                {
                    UserId = System.Guid.NewGuid().ToString(),
                    Username = username,
                    Email = email,
                    PasswordHash = hashedPassword,
                    CycleLength = 28,
                    PeriodLength = 5,
                    CreatedAt = System.DateTime.Now,
                    IsEmailConfirmed = true  // For now, mark as verified
                };

                // Save to database
                bool success = _db.CreateUser(newUser);

                if (!success)
                {
                    SignUpMessageText.Text = "Email already exists";
                    SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(244, 67, 54));
                    return;
                }

                // show success and switch to login
                SignUpMessageText.Text = "Account created! Please log in.";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(76, 175, 80));

                // clear fields
                UsernameBox.Clear();
                SignUpEmailBox.Clear();
                SignUpPasswordBox.Clear();

                // switch to login after 1.5 seconds
                System.Threading.Tasks.Task.Delay(1500).ContinueWith(_ =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        SignUpBorder.Visibility = Visibility.Hidden;
                        LoginBorder.Visibility = Visibility.Visible;
                        SignUpMessageText.Text = "";
                        EmailBox.Text = email; // Pre fill email
                        PasswordBox.Focus();
                    });
                });
            }
            catch (Exception ex)
            {
                SignUpMessageText.Text = $"Error: {ex.Message}";
                SignUpMessageText.Foreground = new System.Windows.Media.SolidColorBrush(
                    System.Windows.Media.Color.FromRgb(244, 67, 54));
            }
        }
    }
}