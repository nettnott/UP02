using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{
    public partial class Products
    {
        public string FullImagePath
        {
            get
            {
                // Путь к папке Images рядом с .exe файлом
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                string resourcesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                string defaultImage = Path.Combine(resourcesFolder, "picture.png");

                // Если в БД пусто, возвращаем заглушку (Photo — имя столбца в БД)
                if (string.IsNullOrWhiteSpace(Image))
                {
                    return defaultImage;
                }

                string fullPath = Path.Combine(imagesFolder, Image);

                // Если файл есть на диске — возвращаем его, иначе — заглушку
                return File.Exists(fullPath) ? fullPath : defaultImage;
            }
        }
    }
}