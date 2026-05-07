using PeriodTrackerWPF.Data;
using PeriodTrackerWPF.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PeriodTrackerWPF
{
    /// <summary>
    /// Interaction logic for AccountSettingsWindow.xaml
    /// </summary>
    public partial class AccountSettingsWindow : Window
    {
        private User _currentUser;
        private DatabaseConnection _db = new DatabaseConnection();

        public AccountSettingsWindow(User user)
        {
            InitializeComponent();

            _currentUser = user;

            LoadUserData();
        }

        private void LoadUserData()
        {
            // top info
            UsernameText.Text = _currentUser.Username;
            EmailText.Text = _currentUser.Email;

            // avatar first letter
            if (!string.IsNullOrWhiteSpace(_currentUser.Username))
            {
                AvatarLetter.Text =
                    _currentUser.Username.Substring(0, 1).ToUpper();
            }

            // editable fields
            NameBox.Text = _currentUser.Username;
            CycleLengthBox.Text = _currentUser.CycleLength.ToString();
            PeriodLengthBox.Text = _currentUser.PeriodLength.ToString();
        }

        private void UpdateProfile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                _currentUser.Username = NameBox.Text;

                _currentUser.CycleLength =
                    int.Parse(CycleLengthBox.Text);

                _currentUser.PeriodLength =
                    int.Parse(PeriodLengthBox.Text);

                bool success = _db.UpdateUserSettings(_currentUser);

                if (success)
                {
                    MessageBox.Show("Profile updated!");
                }
                else
                {
                    MessageBox.Show("Update failed.");
                }
            }
            catch
            {
                MessageBox.Show("Please enter valid values.");
            }
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            string currentPassword = CurrentPasswordBox.Password;
            string newPassword = NewPasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Enter a new password.");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            bool success = _db.ChangePassword(
                _currentUser.UserId,
                currentPassword,
                newPassword
            );

            if (success)
            {
                MessageBox.Show("Password updated!");

                CurrentPasswordBox.Clear();
                NewPasswordBox.Clear();
                ConfirmPasswordBox.Clear();
            }
            else
            {
                MessageBox.Show("Current password incorrect.");
            }
        }

        private void SavePrivacy_Click(object sender, RoutedEventArgs e)
        {
            bool shareCycle =
                ShareCycleToggle.IsChecked == true;

            bool emailReminders =
                EmailReminderToggle.IsChecked == true;

            bool irregularCycle =
                IrregularCycleToggle.IsChecked == true;

            bool success = _db.UpdatePrivacySettings(
                _currentUser.UserId,
                shareCycle,
                emailReminders,
                irregularCycle
            );

            if (success)
            {
                MessageBox.Show("Privacy settings saved!");
            }
            else
            {
                MessageBox.Show("Could not save settings.");
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow main = new MainWindow();
            main.Show();

            this.Close();
        }

        private void DeleteAccount_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to delete your account?",
                "Delete Account",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                bool success =
                    _db.DeleteAccount(_currentUser.UserId);

                if (success)
                {
                    MessageBox.Show("Account deleted.");

                    MainWindow main = new MainWindow();
                    main.Show();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Could not delete account.");
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
