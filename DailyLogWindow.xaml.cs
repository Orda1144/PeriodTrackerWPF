using PeriodTrackerWPF.Data;
using PeriodTrackerWPF.Models;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls.Primitives;

namespace PeriodTrackerWPF
{
    public partial class DailyLogWindow : Window
    {
        private User _currentUser;
        private DatabaseConnection _db = new DatabaseConnection();

        private string _selectedMood = "";
        private List<string> _selectedSymptoms = new List<string>();

        public DailyLogWindow(User user)
        {
            InitializeComponent();

            _currentUser = user;
        }

        // Mood Selection
        private void Mood_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton clickedButton = sender as ToggleButton;

            _selectedMood = clickedButton.Content.ToString();

            // Allow only ONE mood selected
            GreatButton.IsChecked = false;
            GoodButton.IsChecked = false;
            OkayButton.IsChecked = false;
            LowButton.IsChecked = false;
            BadButton.IsChecked = false;

            clickedButton.IsChecked = true;
        }


        // Symptoms Selection
        private void Symptom_Click(object sender, RoutedEventArgs e)
        {
            ToggleButton clickedButton = sender as ToggleButton;

            string symptom = clickedButton.Content.ToString();

            if (clickedButton.IsChecked == true)
            {
                if (!_selectedSymptoms.Contains(symptom))
                {
                    _selectedSymptoms.Add(symptom);
                }
            }
            else
            {
                _selectedSymptoms.Remove(symptom);
            }
        }


        // Save
        private void SaveLog_Click(object sender, RoutedEventArgs e)
        {
            string notes = DailyLogTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(_selectedMood))
            {
                MessageBox.Show("Please select a mood.");
                return;
            }

            string symptoms = string.Join(", ", _selectedSymptoms);

            bool success = _db.SaveDailyLog(
                _currentUser.UserId,
                _selectedMood,
                symptoms,
                notes
            );

            if (success)
            {
                MessageBox.Show(
                    "Daily log saved successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to save daily log.");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}