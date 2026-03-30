using FileSystemApp.AppData;
using FileSystemApp.Windows;
using System.Diagnostics;
using System.IO;
using System.IO.Enumeration;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;


namespace FileSystemApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _currentPath;
        private string _clipboardPath;

        public MainWindow()
        {
            InitializeComponent();
            _currentPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);


            LoadDirectories(_currentPath);
        }

        #region Панель Инструментов

        private void UpBtn_Click(object sender, RoutedEventArgs e)
        {
            var parentDirectory = Directory.GetParent(_currentPath);
            if (parentDirectory != null)
            {
                LoadDirectories(parentDirectory.FullName);
            }
            else
            {
                LoadDirectories(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            LoadDirectories(_currentPath);
        }

        private void NewFolderBtn_Click(object sender, RoutedEventArgs e)
        {
            CreateFolderWindow dialog = new CreateFolderWindow();
            if (dialog.ShowDialog() == true)
            {
                string newPath = Path.Combine(_currentPath, dialog.Result);
                Directory.CreateDirectory(newPath);
                LoadDirectories(_currentPath);
            }
        }


        private void NewFileBtn_Click(object sender, RoutedEventArgs e)
        {
            CreateFileWindow dialog = new CreateFileWindow();
            if (dialog.ShowDialog() == true)
            {
                string newPath = Path.Combine(_currentPath, dialog.Result);
                File.Create(newPath).Close();
                LoadDirectories(_currentPath);
            }
        }

        private void CopyBtn_Click(object sender, RoutedEventArgs e)
        {
            if (FilesLb.SelectedItem is FielEntry fileEntry)
            {
                _clipboardPath = fileEntry.FullPath;
                MessageBox.Show($"Скопированно: {_clipboardPath}");
            }
        }

        private void PasteBtn_Click(object sender, RoutedEventArgs e)
        {
            //НЕ РАБОТАЕТ
            #region не работает
            if (string.IsNullOrWhiteSpace(_clipboardPath))
            {
                MessageBox.Show("Буфер обмена пуст");
                return;
            }

            try
            {
                string fileName = Path.GetFileName(_clipboardPath);
                string destinationPath = Path.Combine(_clipboardPath, fileName);

                if (Directory.Exists(destinationPath))
                {
                    if (Directory.Exists(destinationPath))
                    {
                        destinationPath = Path.Combine(destinationPath, "Копия_" + fileName);
                    }
                }
                else
                {
                    if (File.Exists(destinationPath))
                    {
                        destinationPath = Path.Combine(destinationPath, "Копия_" + fileName);
                        File.Copy(_clipboardPath, destinationPath);
                    }
                }

                LoadDirectories(_currentPath);
            }
            catch
            {

            }
            #endregion 
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (FilesLb.SelectedItem is FielEntry fileEntry)
            {
                MessageBoxResult result = MessageBox.Show("Вы действительно хотитие удалить выбранный элемент?",
                    "Вопрос", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        if (fileEntry.IsDirectory)
                        {

                            Directory.Delete(fileEntry.FullPath, true);
                        }
                        else
                        {
                            File.Delete(fileEntry.FullPath);
                        }

                        LoadDirectories(_currentPath);
                    }
                    catch (Exception exception)
                    {
                        MessageBox.Show(exception.Message, "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);

                    }
                }

            }

        }
        #endregion

        private void SearchBtn_Click(object sender, RoutedEventArgs e)
        {
            //метод Exists проверяет существует ли директива по указанному пути

            if (Directory.Exists(SearchTb.Text))
            {
                LoadDirectories(SearchTb.Text);
            }
            else
            {
                MessageBox.Show("Путь не существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDirectories(String path)
        {
            try
            {
                _currentPath = path;
                SearchTb.Text = _currentPath;
                FilesLb.Items.Clear();
                //Получаем список папок
                var directories = Directory.GetDirectories(path);
                foreach (var directory in directories)
                {
                    var directoryInfo = new DirectoryInfo(directory);

                    FilesLb.Items.Add(new FielEntry
                    {
                        Name = directoryInfo.Name,
                        FullPath = directoryInfo.FullName,
                        IsDirectory = true,
                        LastModified = directoryInfo.LastWriteTime
                    });
                }

                //Получение списка файла
                var files = Directory.GetFiles(path);
                foreach (var file in files)
                {
                    var fileInfo = new FileInfo(file);

                    FilesLb.Items.Add(new FielEntry
                    {
                        Name = fileInfo.Name,
                        FullPath = fileInfo.FullName,
                        IsDirectory = false,
                        LastModified = fileInfo.LastWriteTime,
                        Size = fileInfo.Length
                    });
                }
                ObjectsCountTbl.Text = $"📚Количество элементов: {FilesLb.Items.Count}";
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Нет доступа к этой папке!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void UpdateStatus(string statusMessage)
        {
            StatusTbl.Text = statusMessage;
        }

        private void FilesLb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FilesLb.SelectedItem is FielEntry fielEntry)
            {
                UpdateStatus($"📌 Выбрано: {fielEntry.Name}");
            }
        }

        private void FilesLb_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FilesLb.SelectedItem is FielEntry fielEntry)
            {
                if (fielEntry.IsDirectory)
                {
                    LoadDirectories(fielEntry.FullPath);
                }
                else
                {
                    try
                    {
                        ProcessStartInfo psi = new ProcessStartInfo()
                        {
                            FileName = fielEntry.FullPath,
                            UseShellExecute = true,
                        };

                        Process.Start(psi);   
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось открыть файл", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}