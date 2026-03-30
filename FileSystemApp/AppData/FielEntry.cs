using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileSystemApp.AppData
{
    public class FielEntry
    {
        /// <summary>
        /// Получает или задает название папки или файла.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Свойство получает или задает путь к папке или файлу.
        /// </summary>
        public string FullPath { get; set; }
        /// <summary>
        /// Получаем или задаем  состояние для определения типа элемента true - папка, false - файл.
        /// </summary>
        public bool IsDirectory { get; set; }
        /// <summary>
        /// Получаем или задаем размер файла.
        /// </summary>
        public long Size { get; set; }
        /// <summary>
        /// Получает или задает дату и время последней модификации папки или файла
        /// </summary>
        public DateTime LastModified { get; set; }

        // Данная Запись равна записи свойства SizeText и DateTimeText
        /// <summary>
        /// Получаем значение для иконки элемента.
        /// </summary>
        public string Icon => IsDirectory ? "📂" : "📁";

        /// <summary>
        /// Получает значение для размеров папки или файла
        /// </summary>
        public string SizeText
        {
            get
            {
                return IsDirectory ? "<Папка>" : $"{Size:N0} Б";
            }
        }

        /// <summary>
        /// Получает дату и время в формате строк.
        /// </summary>
        public string DateTimeText
        {
            get
            {
                return LastModified.ToString("dd.MM.yyyy");
            }
        }
    }
}
