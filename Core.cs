using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{
    /// <summary>
    /// Класс взаимодействия с БД и хранения дополнительных переменных (текущий пользователь, флаги)
    /// </summary>
    internal class Core
    {
        public static HardwareShopEntities Context = new HardwareShopEntities();
        public static Users CurrentUser = null;

        // Роль текущего пользователя, "Гость" если не авторизован
        public static string RoleName => CurrentUser?.Roles?.Name ?? "Гость";
        public static bool IsAdmin => RoleName == "Администратор";
        public static bool IsManager => RoleName == "Менеджер";

        // Флаги для доступных действий
        public static bool CanSearch => IsAdmin || IsManager;
        public static bool CanOrders => IsAdmin || IsManager;
    }
}