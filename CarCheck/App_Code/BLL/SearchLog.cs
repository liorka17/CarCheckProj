using DAL;
using System;
using System.Collections.Generic;

namespace BLL // שכבת הלוגיקה העסקית בפרויקט
{
    public class SearchLog // מייצג יומן חיפושים של משתמשים
    {
        public int Id { get; set; } // מזהה ייחודי של החיפוש
        public int UserId { get; set; } // מזהה המשתמש שביצע את החיפוש
        public string MisparRechev { get; set; } // מספר הרישוי שחיפשו
        public int CarId { get; set; } // מזהה הרכב שחיפשו עליו
        public DateTime CreatedAt { get; set; } // מועד יצירת החיפוש

        public static SearchLog GetById(int id) // מחזיר חיפוש לפי מזהה
        {
            return SearchDAL.GetById(id); // שולף מה־DAL את הרשומה לפי מזהה
        }

        public static List<SearchLog> GetByUser(int userId) // מחזיר את כל החיפושים של משתמש
        {
            return SearchDAL.GetByUser(userId); // מחזיר רשימת חיפושים של המשתמש מה־DAL
        }

        public static List<SearchLog> GetByUserRange(int userId, DateTime from, DateTime to) // מחזיר חיפושים בטווח תאריכים למשתמש מסוים
        {
            return SearchDAL.GetByUserRange(userId, from, to); // שולף מה־DAL לפי טווח תאריכים
        }

        public static List<SearchLog> GetAll() // מחזיר את כל החיפושים שבוצעו
        {
            return SearchDAL.GetAll(); // שולף את כל החיפושים מה־DAL
        }

        public static List<SearchLog> GetAllRange(DateTime from, DateTime to) // מחזיר חיפושים בטווח תאריכים לכל המשתמשים
        {
            return SearchDAL.GetAllRange(from, to); // מבצע שאילתה לפי טווח תאריכים
        }

        public int Save() // שומר את החיפוש הנוכחי למסד הנתונים
        {
            return SearchDAL.Save(this); // שולח את האובייקט הנוכחי לשמירה ב־DAL
        }

        public static int DeleteById(int id) // מוחק חיפוש לפי מזהה
        {
            return SearchDAL.DeleteById(id); // מבצע מחיקה במסד דרך ה־DAL
        }

        public static int SaveSearch(int userId, string plate, int carId) // פעולה סטטית לשמירת חיפוש חדש לפי פרטי משתמש ורכב
        {
            return SearchDAL.SaveSearch(userId, plate, carId); // שומר את הנתונים במסד דרך ה־DAL
        }
    }
}
