using PeriodTrackerWPF.Data;
using PeriodTrackerWPF.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    /// Interaction logic for FriendsWindow.xaml
    /// </summary>
    public partial class FriendsWindow : Window
    {
        // Use ObservableCollection → auto UI update
        private ObservableCollection<string> _friends = new ObservableCollection<string>();

        private DatabaseConnection _db = new DatabaseConnection();
        private User _currentUser;
        public FriendsWindow(User user)
        {
            InitializeComponent();

            _currentUser = user;

            // Bind list to UI
            FriendsList.ItemsSource = _friends;
            LoadFriends();
        }

        private void AddFriend_Click(object sender, RoutedEventArgs e)
        {
            string email = FriendEmailBox.Text;

            if (string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Enter an email");
                return;
            }

            bool success = _db.AddFriendByEmail(_currentUser.UserId, email);

            if (!success)
            {
                MessageBox.Show("User not found");
                return;
            }

            LoadFriends(); // refresh list
            FriendEmailBox.Clear();
        }

        private void LoadFriends()
        {
            var friends = _db.GetFriends(_currentUser.UserId);

            _friends.Clear();

            foreach (var friend in friends)
            {
                _friends.Add(friend);
            }
        }
    }
}
