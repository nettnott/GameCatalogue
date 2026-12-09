using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameCatalogue_KP
{
    /// <summary>
    /// Создание статических списков с данными из БД для доступа из любого места приложения
    /// Создание глобальной переменной текущего пользователя, по дефолту она null
    /// </summary>
    internal class Lists
    {
        // Существующие
        public static List<Games> gamesDBL = Core.Context.Games.ToList();
        public static List<Users> usersDBL = Core.Context.Users.ToList();
        public static Users currentUser = null;

        // Новые
        public static List<Reviews> reviewsDBL = Core.Context.Reviews.ToList();
        public static List<Collections> collectionsDBL = Core.Context.Collections.ToList();
        public static List<Complaints> complaintsDBL = Core.Context.Complaints.ToList();
        public static List<Publishers> publishersDBL = Core.Context.Publishers.ToList();
    }
}
