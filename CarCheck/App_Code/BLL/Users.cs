using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DAL;

namespace BLL // שכבת הלוגיקה העסקית
{
    public class Users // מייצגת משתמש במערכת
    {
        public int Id { get; set; } // מזהה ייחודי למשתמש
        public string Username { get; set; } // שם משתמש
        public string PasswordHash { get; set; } // סיסמה מוצפנת
        public string FullName { get; set; } // שם מלא
        public string Email { get; set; } // כתובת אימייל
        public string PhoneNumber { get; set; } // מספר טלפון
        public string Role { get; set; } // תפקיד המשתמש (למשל Admin או רגיל)

        public static Users GetById(int id) // מחזיר משתמש לפי מזהה
        {
            return UserDAL.GetById(id); // שולח את הבקשה לשכבת הגישה לנתונים
        }

        public static List<Users> GetAll() // מחזיר את כל המשתמשים במערכת
        {
            return UserDAL.GetAll(); // שואב את כל המשתמשים מה-Database
        }

        public int Save() // שומר או מעדכן את פרטי המשתמש
        {
            return UserDAL.Save(this); // שולח לשמירה בשכבת הגישה לנתונים
        }

        public static Users CheckLogin(string email, string pass) // בודק התחברות לפי אימייל וסיסמה
        {
            return UserDAL.CheckLogin(email, pass); // שולח את הבדיקה ל-DAL
        }

        public static int DeleteById(int id) // מוחק משתמש לפי מזהה
        {
            return UserDAL.DeleteById(id); // מבצע את המחיקה דרך ה-DAL
        }
    }
}
