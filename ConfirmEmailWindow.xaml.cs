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
    /// Interaction logic for ConfirmEmailWindow.xaml
    /// </summary>
    public partial class ConfirmEmailWindow : Window
    {
        public ConfirmEmailWindow()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            string code =
                Code1.Text +
                Code2.Text +
                Code3.Text +
                Code4.Text +
                Code5.Text;

            if (code.Length < 5)
            {
                MessageBox.Show("Enter full code.");
                return;
            }

            MessageBox.Show("Email confirmed!");
            this.Close();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
