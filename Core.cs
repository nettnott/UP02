using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UP02
{
    internal class Core
    {
        public static bicyclesEntities Context = new bicyclesEntities();
        public static Users CurrentUser = null;

        // Роль текущего пользователя, "Гость" если не авторизован
        public static string RoleName => CurrentUser?.Roles?.Name ?? "Гость";
        public static bool IsAdmin => RoleName == "Администратор";
        public static bool IsManager => RoleName == "Менеджер";
        // Поиск/сортировка/фильтр и заказы — менеджеру и админу (по ТЗ)
        public static bool CanSearch => IsAdmin || IsManager;
        public static bool CanOrders => IsAdmin || IsManager;
    }

}
