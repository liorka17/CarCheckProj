using System;
using System.Collections.Generic;

namespace BLL // שכבת הלוגיקה העסקית
{
    public class SearchManager // אחראי על חיפוש רכבים ורישום ביומן חיפושים
    {
        private static string OnlyDigits(string s) // פונקציה שמחזירה רק את הספרות מתוך מחרוזת
        {
            if (s == null) return ""; // אם המחרוזת ריקה מחזיר מחרוזת ריקה
            s = s.Trim(); // מסיר רווחים מההתחלה ומהסוף
            string r = ""; // יכיל את התוצאה הסופית
            for (int i = 0; i < s.Length; i++) // עובר על כל תו במחרוזת
            {
                char ch = s[i]; // לוקח את התו הנוכחי
                if (ch >= '0' && ch <= '9') r += ch; // אם התו הוא ספרה מוסיף אותו לתוצאה
            }
            return r; // מחזיר את המחרוזת שמכילה רק ספרות
        }

        public static Car SearchCarAndLog(int userId, string plate, string clientIp, string userAgent) // מחפש רכב לפי מספר ומוסיף את החיפוש ליומן
        {
            if (plate == null) plate = ""; // אם לא הוזן מספר רכב, משתמש במחרוזת ריקה
            string lic = OnlyDigits(plate); // מנקה את המספר רק לספרות

            if (lic == "") // אם אין ספרות כלל
            {
                SearchLog.SaveSearch(userId, "", -1); // שומר ביומן חיפוש ריק
                return null; // מחזיר שאין תוצאה
            }

            Car car = CarManager.GetByLicense(lic); // מחפש את הרכב לפי מספר רישוי
            int carId = (car != null ? car.Id : -1); // אם נמצא רכב שומר את מזהה הרכב אחרת שומר -1

            SearchLog.SaveSearch(userId, lic, carId); // שומר את החיפוש במסד

            return car; // מחזיר את הרכב שנמצא או null
        }

        public static SearchLog GetLogById(int id) { return SearchLog.GetById(id); } // מחזיר חיפוש לפי מזהה

        public static List<SearchLog> GetUserLogs(int userId) { return SearchLog.GetByUser(userId); } // מחזיר את כל החיפושים של משתמש

        public static List<SearchLog> GetUserLogsRange(int userId, DateTime from, DateTime to) // מחזיר חיפושים של משתמש לפי טווח תאריכים
        { return SearchLog.GetByUserRange(userId, from, to); }

        public static List<SearchLog> GetAllLogs() { return SearchLog.GetAll(); } // מחזיר את כל החיפושים מכל המשתמשים

        public static List<SearchLog> GetAllLogsRange(DateTime from, DateTime to) // מחזיר את כל החיפושים בטווח תאריכים
        { return SearchLog.GetAllRange(from, to); }

        public static int DeleteLog(int id) { return SearchLog.DeleteById(id); } // מוחק חיפוש לפי מזהה
    }
}
