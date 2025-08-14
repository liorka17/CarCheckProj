using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Web; 
using DAL; 

namespace BLL // שכבת הלוגיקה העסקית
{
    public class AuthManager // מחלקה לניהול התחברות/התנתקות וסשן
    {
        public static Users Login(string email, string pass) // התחברות משתמש לפי אימייל וסיסמה
        {
            if (email == null) email = ""; // בדיקה אם המייל ריק
            if (pass == null) pass = ""; // בדיקה אם הסיסמה ריקה
            email = email.Trim(); // הסרת רווחים מיותרים מהמייל
            pass = pass.Trim(); // הסרת רווחים מיותרים מהסיסמה

            Users u = Users.CheckLogin(email, pass); // בדיקת התחברות במסד הנתונים
            if (u == null) return null; // אם לא נמצא משתמש – מחזירים null

            HttpContext ctx = HttpContext.Current; // שליפת הקשר הבקשה הנוכחי
            if (ctx != null) // בדיקה אם יש קונטקסט
            {
                ctx.Session["Uid"] = u.Id; // שמירת מזהה המשתמש בסשן
                ctx.Session["FullName"] = u.FullName; // שמירת שם מלא בסשן
                ctx.Session["Role"] = (u.Role == null) ? "" : u.Role.ToLower(); // שמירת תפקיד באותיות קטנות
                ctx.Session["Login"] = "1"; // סימון שהמשתמש מחובר
            }

            return u; // מחזירים את אובייקט המשתמש
        }

        public static void Logout() // פעולה לניתוק המשתמש מהמערכת
        {
            HttpContext ctx = HttpContext.Current; // שליפת הקשר הנוכחי
            if (ctx != null) // בדיקה אם יש קונטקסט
            {
                ctx.Session.Clear(); // ניקוי כל משתני הסשן
                ctx.Session.Abandon(); // סיום הסשן לחלוטין
            }
        }

        public static bool IsLogged() // בדיקה אם המשתמש מחובר
        {
            HttpContext ctx = HttpContext.Current; // שליפת קונטקסט
            if (ctx == null) return false; // אם אין קונטקסט  לא מחובר
            if (ctx.Session["Uid"] == null) return false; // אם אין מזהה  לא מחובר
            return true; // המשתמש מחובר
        }

        public static bool IsAdmin() // בדיקה אם המשתמש הוא אדמין
        {
            HttpContext ctx = HttpContext.Current; // שליפת קונטקסט
            if (ctx == null) return false; // אם אין קונטקסט  false
            object r = ctx.Session["Role"]; // שליפת התפקיד מהסשן
            if (r == null) return false; // אם לא הוגדר תפקיד false
            string role = r.ToString().ToLower(); // המרה לאותיות קטנות
            return role == "admin"; // החזרת true אם אדמין
        }

        public static int CurrentUid() // שליפת מזהה המשתמש המחובר
        {
            HttpContext ctx = HttpContext.Current; // שליפת קונטקסט
            if (ctx == null) return -1; // אם אין קונטקסט מחזירים -1
            object o = ctx.Session["Uid"]; // שליפת מזהה מהסשן
            if (o == null) return -1; // אם לא קיים  מחזירים -1
            try { return Convert.ToInt32(o); } catch { return -1; } // ניסיון להמרה למספר
        }

        public static string CurrentRole() // שליפת תפקיד המשתמש
        {
            HttpContext ctx = HttpContext.Current; // שליפת קונטקסט
            if (ctx == null) return ""; // אם אין קונטקסט  מחזירים מחרוזת ריקה
            object o = ctx.Session["Role"]; // שליפת התפקיד מהסשן
            if (o == null) return ""; // אם לא קיים  מחזירים סטרינג ריק
            return o.ToString(); // החזרת התפקיד
        }
    }
}
