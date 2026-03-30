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

namespace FileSystemApp.Windows
{
    /// <summary>
    /// Логика взаимодействия для CreateFileWindow.xaml
    /// </summary>
    public partial class CreateFileWindow : Window
    {
        public string Result;
        public CreateFileWindow()
        {
            InitializeComponent();
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void OkBtn_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTb.Text.Trim();
            string type = TipeTb.Text.Trim();
            string result;

            if (string.IsNullOrEmpty(name))
            {
                ErrorTb.Text = "Имя не может быть пустым!";
                return;
            }

            
            if (string.IsNullOrEmpty(type))
                type = "txt";

            
            result = $"{name}.{type}";

            
            Result = result;
            DialogResult = true;
            Close();
        }
    }
}
