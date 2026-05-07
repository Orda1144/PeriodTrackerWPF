using PeriodTrackerWPF.Data;
using PeriodTrackerWPF.Models;
using System;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PeriodTrackerWPF
{
    public partial class DashboardWindow : Window
    {
        private DatabaseConnection _db = new DatabaseConnection();
        private User _currentUser;

        public DashboardWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;

            // set username
            WelcomeLabel.Text = $"Welcome back, {user.Username}!";

            // initial values from user
            if (user.LastPeriodStart.HasValue)
            {
                LastPeriodStartBox.Text = user.LastPeriodStart.Value.ToString("yyyy-MM-dd");
            }
            CycleLengthBox.Text = user.CycleLength.ToString();
            PeriodLengthBox.Text = user.PeriodLength.ToString();

            // show settings page first
            ShowSettingsPage();
        }

        private void CalculateCycleInfo()
        {
            try
            {
                // parse all inputs first
                if (!DateTime.TryParse(LastPeriodStartBox.Text, out DateTime lastPeriodStart))
                {
                    MessageBox.Show("Invalid date format. Use yyyy-MM-dd");
                    return;
                }

                if (!int.TryParse(CycleLengthBox.Text, out int cycleLength))
                {
                    MessageBox.Show("Invalid cycle length");
                    return;
                }

                if (!int.TryParse(PeriodLengthBox.Text, out int periodLength))
                {
                    MessageBox.Show("Invalid period length");
                    return;
                }

                // calculate days since last period
                DateTime today = DateTime.Today;
                TimeSpan difference = today - lastPeriodStart;
                int daysSinceLastPeriod = (int)difference.TotalDays;

                // calculate which day of the cycle we're on (1-indexed)
                int cycleDay = (daysSinceLastPeriod % cycleLength) + 1;

                // calculate days until next period
                int daysInCurrentCycle = cycleLength - daysSinceLastPeriod;
                int daysUntilNextPeriod = daysInCurrentCycle;

                // make sure it's positive
                if (daysUntilNextPeriod < 0)
                {
                    daysUntilNextPeriod = cycleLength - (Math.Abs(daysInCurrentCycle) % cycleLength);
                }

                // calculate phase based on the actual cycle day
                string phase = GetPhase(cycleDay, cycleLength, periodLength);

                // calculate progress percentage
                double progressPercent = ((double)cycleDay / cycleLength) * 100;

                // update all UI elements
                DaysUntilLabel.Text = daysUntilNextPeriod.ToString();
                DayOfCycleLabel.Text = cycleDay.ToString();
                CurrentPhaseLabel.Text = phase;
                CycleProgressBar.Value = progressPercent;
                ProgressPercentLabel.Text = $"{Math.Round(progressPercent)}%";

                // Update phase details
                UpdatePhaseDetails(phase);

                // Calculate pregnancy probability
                string pregnancyProb = CalculatePregnancyProbability(cycleDay);
                PregnancyProbabilityLabel.Text = pregnancyProb;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void UpdatePhaseDetails(string phase)
        {
            switch (phase)
            {
                case "Menstrual":
                    PhaseNameLabel.Text = "Menstrual";
                    PhaseSubtitleLabel.Text = "Inner Winter";
                    PhaseDescriptionLabel.Text = "During this phase, hormonally, your progesterone and estrogen levels are really low, so you may feel like you have less energy compared to other points in the month.\n\nThis is a time to rest, reflect and evaluate things.";
                    break;

                case "Follicular":
                    PhaseNameLabel.Text = "Follicular";
                    PhaseSubtitleLabel.Text = "Inner Spring";
                    PhaseDescriptionLabel.Text = "Your ovaries produce sacs called follicles, each containing an egg, one of which matures and is released when you ovulate. This triggers a gradual rise in estrogen, associated with elevated energy, and increased serotonin, which stabilizes mood.\n\nThis is a great time for working on new ideas and starting up new projects. Do some research and plan for my upcoming weeks.";
                    break;

                case "Ovulation":
                    PhaseNameLabel.Text = "Ovulation";
                    PhaseSubtitleLabel.Text = "Inner Summer";
                    PhaseDescriptionLabel.Text = "During this phase, your estrogen levels are high and when estrogen is high, your body conserves glycogen stores (carbohydrates) and burns more fat for fuel. This can help delay fatigue, letting you train longer and may also reduce muscle soreness so recovery feels easier.\n\nThis is said to be the best time to communicate, collaborate, attract, share or simply to be out there.";
                    break;

                case "Luteal":
                    PhaseNameLabel.Text = "Luteal";
                    PhaseSubtitleLabel.Text = "Inner Autumn";
                    PhaseDescriptionLabel.Text = "During the luteal phase, which is formed from a dominant follicle after ovulation, starts producing progesterone. Its level increases gradually during the phase and here you start experiencing the PMS symptoms.\n\nIt may cause bloating, irritability, mood swings, fatigue, brain fog and cravings due to rising progesterone levels. This phase is ideal for stress relief and calming activities.";
                    break;
            }
        }

        private string CalculatePregnancyProbability(int cycleDay)
        {
            // fertile window is days 10-17 (ovulation window)
            if (cycleDay >= 10 && cycleDay <= 17)
                return "High";
            else if (cycleDay >= 8 && cycleDay <= 19)
                return "Moderate";
            else
                return "Low";
        }

        private string GetPhase(int cycleDay, int cycleLength, int periodLength)
        {
            // Typical luteal phase length (fairly constant in most people)
            const int lutealLength = 14;

            // Calculate ovulation day based on cycle length
            int ovulationDay = cycleLength - lutealLength;

            // Safety checks
            if (cycleDay < 1 || cycleDay > cycleLength)
                return "Unknown";

            // Phase 1: Menstrual
            if (cycleDay <= periodLength)
                return "Menstrual";

            // Phase 2: Follicular (after period, before ovulation)
            if (cycleDay > periodLength && cycleDay < ovulationDay)
                return "Follicular";

            // Phase 3: Ovulation (ovulation day + 1)
            if (cycleDay >= ovulationDay && cycleDay <= ovulationDay + 1)
                return "Ovulation";

            // Phase 4: Luteal (after ovulation until next period)
            return "Luteal";
        }

        private void ShowSettingsPage()
        {
            SettingsPage.Visibility = Visibility.Visible;
            OverviewPage.Visibility = Visibility.Hidden;
        }

        private void ShowOverviewPage()
        {
            SettingsPage.Visibility = Visibility.Hidden;
            OverviewPage.Visibility = Visibility.Visible;
            CalculateCycleInfo();
        }

        private void SaveSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // parse and validate inputs
                if (!DateTime.TryParse(LastPeriodStartBox.Text, out DateTime lastPeriodStart))
                {
                    MessageBox.Show("Invalid date format. Use yyyy-MM-dd");
                    return;
                }

                if (!int.TryParse(CycleLengthBox.Text, out int cycleLength) || cycleLength <= 0)
                {
                    MessageBox.Show("Cycle length must be a positive number");
                    return;
                }

                if (!int.TryParse(PeriodLengthBox.Text, out int periodLength) || periodLength <= 0)
                {
                    MessageBox.Show("Period length must be a positive number");
                    return;
                }

                // update
                _currentUser.LastPeriodStart = lastPeriodStart;
                _currentUser.CycleLength = cycleLength;
                _currentUser.PeriodLength = periodLength;

                // save to database
                bool success = _db.UpdateUserSettings(_currentUser);

               /* if (!success)
                {
                    MessageBox.Show("Failed to save settings. Please try again.");
                    return;
                }*/

                // show overview
                ShowOverviewPage();


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void UpdateSettingsButton_Click(object sender, RoutedEventArgs e)
        {
            ShowSettingsPage();
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            // Profile button - add functionality later (Orda)
        }

        private DateTime _currentDisplayMonth = DateTime.Today;

        private void OpenCalendar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ModalOverlay.Visibility = Visibility.Visible;
                CalendarModal.Visibility = Visibility.Visible;
                _currentDisplayMonth = DateTime.Today;
                BuildCalendar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void BuildCalendar()
        {
            CalendarModalContent.Children.Clear();

            if (!DateTime.TryParse(LastPeriodStartBox.Text, out DateTime lastPeriodStart))
                return;

            if (!int.TryParse(CycleLengthBox.Text, out int cycleLength))
                return;

            if (!int.TryParse(PeriodLengthBox.Text, out int periodLength))
                return;

            DateTime today = DateTime.Today;
            DateTime firstDayOfMonth = new DateTime(_currentDisplayMonth.Year, _currentDisplayMonth.Month, 1);

            // month header with navigation
            var monthHeader = new StackPanel { Margin = new Thickness(0, 0, 0, 20) };
            var monthGrid = new Grid { Margin = new Thickness(0, 0, 0, 0) };
            monthGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            monthGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            monthGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // back button
            var backButton = new Button
            {
                Content = "<",
                Width = 45,
                Height = 45,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Margin = new Thickness(0, 0, 10, 0),
                Cursor = Cursors.Hand
            };

            // determine if we can go back (only if not at current month)
            bool canGoBack = _currentDisplayMonth.Year > today.Year ||
                           (_currentDisplayMonth.Year == today.Year && _currentDisplayMonth.Month > today.Month);

            if (canGoBack)
            {
                backButton.Background = new SolidColorBrush(Color.FromArgb(255, 233, 30, 99));
                backButton.Foreground = new SolidColorBrush(Colors.White);
                backButton.Click += (s, e) =>
                {
                    _currentDisplayMonth = _currentDisplayMonth.AddMonths(-1);
                    BuildCalendar();
                };
            }
            else
            {
                backButton.Background = new SolidColorBrush(Color.FromArgb(255, 203, 206, 212)); // Gray
                backButton.Foreground = new SolidColorBrush(Color.FromArgb(255, 155, 155, 155));
                backButton.IsEnabled = false;
            }

            Grid.SetColumn(backButton, 0);
            monthGrid.Children.Add(backButton);

            // month label
            var monthLabel = new TextBlock
            {
                Text = _currentDisplayMonth.ToString("MMMM yyyy"),
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                TextAlignment = TextAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(monthLabel, 1);
            monthGrid.Children.Add(monthLabel);

            // forward button
            var nextButton = new Button
            {
                Content = ">",
                Width = 45,
                Height = 45,
                FontSize = 20,
                FontWeight = FontWeights.Bold,
                Background = new SolidColorBrush(Color.FromArgb(255, 233, 30, 99)), // Pink
                Foreground = new SolidColorBrush(Colors.White),
                Margin = new Thickness(10, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            nextButton.Click += (s, e) =>
            {
                _currentDisplayMonth = _currentDisplayMonth.AddMonths(1);
                BuildCalendar();
            };
            Grid.SetColumn(nextButton, 2);
            monthGrid.Children.Add(nextButton);

            monthHeader.Children.Add(monthGrid);

            // days of week header
            var daysOfWeek = new[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
            var daysHeaderGrid = new Grid { Margin = new Thickness(0, 15, 0, 10) };
            for (int i = 0; i < 7; i++)
            {
                daysHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                var dayLabel = new TextBlock
                {
                    Text = daysOfWeek[i],
                    FontSize = 12,
                    FontWeight = FontWeights.Bold,
                    Foreground = new SolidColorBrush(Color.FromArgb(255, 100, 100, 100)),
                    TextAlignment = TextAlignment.Center
                };
                Grid.SetColumn(dayLabel, i);
                daysHeaderGrid.Children.Add(dayLabel);
            }
            monthHeader.Children.Add(daysHeaderGrid);

            CalendarModalContent.Children.Add(monthHeader);

            // calendar grid
            var calendarGrid = new Grid();
            for (int i = 0; i < 7; i++)
            {
                calendarGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            }

            int firstDayOfWeek = (int)firstDayOfMonth.DayOfWeek;
            int daysInMonth = DateTime.DaysInMonth(_currentDisplayMonth.Year, _currentDisplayMonth.Month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                int column = (firstDayOfWeek + day - 1) % 7;
                int row = (firstDayOfWeek + day - 1) / 7;

                if (calendarGrid.RowDefinitions.Count <= row)
                {
                    calendarGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(60) });
                }

                DateTime cellDate = new DateTime(_currentDisplayMonth.Year, _currentDisplayMonth.Month, day);
                TimeSpan diff = cellDate - lastPeriodStart;
                int cycleDay = (int)(diff.TotalDays % cycleLength) + 1;

                var dayBorder = new Border
                {
                    Background = new SolidColorBrush(Colors.White),
                    BorderBrush = new SolidColorBrush(Color.FromArgb(255, 200, 200, 200)),
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(4),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(0)
                };

                // color based on phase
                if (cycleDay >= 1 && cycleDay <= periodLength)
                {
                    // Period - RED
                    dayBorder.Background = new SolidColorBrush(Color.FromArgb(255, 233, 30, 99));
                    dayBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(255, 233, 30, 99));
                    dayBorder.BorderThickness = new Thickness(2);
                }
                else if (cycleDay >= 14 && cycleDay <= 15)
                {
                    // Ovulation - YELLOW
                    dayBorder.Background = new SolidColorBrush(Color.FromArgb(255, 255, 193, 7));
                    dayBorder.BorderBrush = new SolidColorBrush(Color.FromArgb(255, 255, 193, 7));
                    dayBorder.BorderThickness = new Thickness(2);
                }

                // Today - BLACK outline
                if (cellDate == today)
                {
                    dayBorder.BorderBrush = new SolidColorBrush(Colors.Black);
                    dayBorder.BorderThickness = new Thickness(3);
                }

                var dayLabel = new TextBlock
                {
                    Text = day.ToString(),
                    FontSize = 14,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = (cycleDay >= 1 && cycleDay <= periodLength) || (cycleDay >= 14 && cycleDay <= 15)
                        ? new SolidColorBrush(Colors.White)
                        : new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                    TextAlignment = TextAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                dayBorder.Child = dayLabel;
                Grid.SetColumn(dayBorder, column);
                Grid.SetRow(dayBorder, row);
                calendarGrid.Children.Add(dayBorder);
            }

            CalendarModalContent.Children.Add(calendarGrid);
        }

        private void OpenFunFact_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ModalOverlay.Visibility = Visibility.Visible;
                FunFactModal.Visibility = Visibility.Visible;
                LoadAnotherFact_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void LoadAnotherFact_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fact = _db.GetRandomFunFact();
                ModalFunFactLabel.Text = fact ?? "Menstrual cycles can be affected by stress, travel, and lifestyle changes.";
            }
            catch
            {
                ModalFunFactLabel.Text = "Error loading fact";
            }
        }

        private void OpenRecommendations_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ModalOverlay.Visibility = Visibility.Visible;
                RecommendationsModal.Visibility = Visibility.Visible;
                string phase = CurrentPhaseLabel.Text;
                RecommendationsModalTitle.Text = $"Recommendations for {phase}";
                BuildRecommendations(phase);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void BuildRecommendations(string phase)
        {
            RecommendationsModalContent.Children.Clear();

            // Get phase ID from phase name
            int phaseId = phase switch
            {
                "Menstrual" => 1,
                "Follicular" => 2,
                "Ovulation" => 3,
                "Luteal" => 4,
                _ => 0
            };

            if (phaseId == 0) return;

            // food 
            var foodsSection = new StackPanel { Margin = new Thickness(0, 0, 0, 25) };
            var foodsTitle = new TextBlock
            {
                Text = "Foods to Enjoy",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 12)
            };
            foodsSection.Children.Add(foodsTitle);

            var foods = _db.GetFoodRecommendations(phaseId);
            if (foods != null && foods.Count > 0)
            {
                foreach (var (name, recipe) in foods)
                {
                    var foodPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };

                    // bullet point
                    var bullet = new TextBlock
                    {
                        Text = "• ",
                        FontSize = 12,
                        Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                        Margin = new Thickness(0, 0, 8, 0)
                    };
                    foodPanel.Children.Add(bullet);

                    // food name
                    var foodName = new TextBlock
                    {
                        Text = name,
                        FontSize = 12,
                        Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80))
                    };
                    foodPanel.Children.Add(foodName);

                    // recipe link
                    if (!string.IsNullOrEmpty(recipe))
                    {
                        var recipeLink = new TextBlock
                        {
                            Text = " (recipe)",
                            FontSize = 12,
                            Foreground = new SolidColorBrush(Color.FromArgb(255, 233, 30, 99)),
                            TextDecorations = TextDecorations.Underline,
                            Cursor = Cursors.Hand,
                            Margin = new Thickness(0, 0, 0, 0)
                        };
                        recipeLink.MouseDown += (s, e) =>
                        {
                            try
                            {
                                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                                {
                                    FileName = recipe,
                                    UseShellExecute = true
                                });
                            }
                            catch { }
                        };
                        foodPanel.Children.Add(recipeLink);
                    }

                    foodsSection.Children.Add(foodPanel);
                }
            }

            RecommendationsModalContent.Children.Add(foodsSection);

            // activities
            var activitiesSection = new StackPanel { Margin = new Thickness(0, 0, 0, 25) };
            var activitiesTitle = new TextBlock
            {
                Text = "Activities",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 12)
            };
            activitiesSection.Children.Add(activitiesTitle);

            var activities = _db.GetActivityRecommendations(phaseId);
            if (activities != null && activities.Count > 0)
            {
                foreach (var activity in activities)
                {
                    var activityPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };

                    // bullet point
                    var bullet = new TextBlock
                    {
                        Text = "• ",
                        FontSize = 12,
                        Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                        Margin = new Thickness(0, 0, 8, 0)
                    };
                    activityPanel.Children.Add(bullet);

                    // activity name
                    var activityLabel = new TextBlock
                    {
                        Text = activity,
                        FontSize = 12,
                        Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80))
                    };

                    activityPanel.Children.Add(activityLabel);
                    activitiesSection.Children.Add(activityPanel);
                }
            }

            RecommendationsModalContent.Children.Add(activitiesSection);

            // self care tips
            var selfCareSection = new StackPanel { Margin = new Thickness(0, 0, 0, 0) };
            var selfCareTitle = new TextBlock
            {
                Text = "Self Care Tips",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                Margin = new Thickness(0, 0, 0, 12)
            };
            selfCareSection.Children.Add(selfCareTitle);

            // get self care tips based on phase
            var selfCareTips = GetSelfCareTips(phase);
            foreach (var tip in selfCareTips)
            {
                var tipPanel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 8) };

                // bullet point
                var bullet = new TextBlock
                {
                    Text = "• ",
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80)),
                    Margin = new Thickness(0, 0, 8, 0)
                };
                tipPanel.Children.Add(bullet);

                // tip text
                var tipLabel = new TextBlock
                {
                    Text = tip,
                    FontSize = 12,
                    Foreground = new SolidColorBrush(Color.FromArgb(255, 44, 62, 80))
                };

                tipPanel.Children.Add(tipLabel);
                selfCareSection.Children.Add(tipPanel);
            }

            RecommendationsModalContent.Children.Add(selfCareSection);
        }

        private List<string> GetSelfCareTips(string phase)
        {
            return phase switch
            {
                "Menstrual" => new List<string>
                {
                    "Allow yourself to rest",
                    "Keep a consistent bedtime",
                    "Don't skip meals",
                    "Don't ignore pain",
                    "Cut back on caffeine",
                    "Avoid intense exercise",
                    "Replace self-criticism with self-compassion",
                    "Herbal teas and heating pads are your friends"
                },
                "Follicular" => new List<string>
                {
                    "Take on a new challenge",
                    "Batch cooking and planning projects",
                    "Starting big projects that require brain power",
                    "Embrace your energy and optimism",
                    "Try new activities and hobbies",
                    "Connect with friends and social circles"
                },
                "Ovulation" => new List<string>
                {
                    "Socializing and networking",
                    "Connect with friends",
                    "Work on collaborative projects",
                    "Channel creativity (e.g. painting, writing, brainstorming)",
                    "Share your ideas and shine",
                    "Take on leadership roles"
                },
                "Luteal" => new List<string>
                {
                    "Practice mindfulness",
                    "Meditation and journaling",
                    "Deep breathing exercises",
                    "Gentle movement",
                    "Prioritise sleep and hydration",
                    "Start the day with short meditations for a positive mindset",
                    "Get small dopamine hits throughout the day (music, films you love, checking off tasks)"
                },
                _ => new List<string>()
            };
        }
        
            private void CloseModal_Click(object sender, RoutedEventArgs e)
        {
            ModalOverlay.Visibility = Visibility.Hidden;
            CalendarModal.Visibility = Visibility.Hidden;
            FunFactModal.Visibility = Visibility.Hidden;
            RecommendationsModal.Visibility = Visibility.Hidden;
            FriendsModal.Visibility = Visibility.Hidden;
            DailyLogModal.Visibility = Visibility.Hidden;
        }


        private void OpenFriends_Click(object sender, RoutedEventArgs e)
        {
            var window = new FriendsWindow(_currentUser);
            window.ShowDialog();
        }

        private void OpenDailyLog_Click(object sender, RoutedEventArgs e)
        {
            DailyLogWindow window = new DailyLogWindow(_currentUser);
            window.ShowDialog();
        }

        private void OpenAccountSettings_Click(object sender, RoutedEventArgs e)
        {
            AccountSettingsWindow settings =
                new AccountSettingsWindow(_currentUser);

            settings.ShowDialog();
        }
    }
}