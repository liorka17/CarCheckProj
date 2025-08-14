using BLL;
using DAL;
using System;
using System.Web.UI;

namespace CarCheck // מרחב שמות של הפרויקט
{
    public partial class Register : Page 
    {
        private static string Clean(string s) // פונקציה שמנקה מחרוזת מרווחים ואם היא נול מחזירה ריק
        {
            string t = s; // שומר את הקלט במשתנה זמני
            if (t == null) t = ""; // אם null – מחזיר מחרוזת ריקה
            return t.Trim(); // מסיר רווחים מההתחלה והסוף
        }

        protected void Page_Load(object sender, EventArgs e) { } 

        protected void BtnRegister_Click(object sender, EventArgs e) // מופעלת בעת לחיצה על כפתור ההרשמה
        {
            string email = Clean(TxtEmail.Text); // ניקוי שדה אימייל
            string username = Clean(TxtUsername.Text); // ניקוי שדה שם משתמש
            string fullName = Clean(TxtFullName.Text); // ניקוי שדה שם מלא
            string phone = Clean(TxtPhone.Text); // ניקוי שדה טלפון
            string pass = Clean(TxtPass.Text); // ניקוי שדה סיסמה
            string pass2 = Clean(TxtPass2.Text); // ניקוי שדה אימות סיסמה

            if (email == "" || username == "" || pass == "") // בדיקה אם שדות חובה ריקים
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "a", "alert('אימייל, שם משתמש וסיסמה הם שדות חובה');", true); // הצגת שגיאה
                return;
            }
            if (pass != pass2) // בדיקה אם הסיסמאות אינן תואמות
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "b", "alert('הסיסמאות אינן תואמות');", true); // הודעת שגיאה
                return;
            }
            if (UserDAL.EmailExists(email)) // בדיקה אם האימייל כבר קיים במסד
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "dupEmail", "alert('האימייל כבר בשימוש');", true); // הודעה מתאימה
                return;
            }
            if (UserDAL.UsernameExists(username)) // בדיקה אם שם המשתמש קיים כבר
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "dupUser", "alert('שם המשתמש כבר בשימוש');", true); // הודעה מתאימה
                return;
            }

            Users u = new Users(); // יצירת אובייקט משתמש חדש
            u.Id = 0; // מזהה 0 – עבור יצירה חדשה
            u.Username = username; // שמירת שם המשתמש
            u.PasswordHash = pass; // שמירת הסיסמה (לא מוצפנת בקוד הזה)
            u.FullName = fullName; // שמירת שם מלא
            u.Email = email; // שמירת אימייל
            u.PhoneNumber = phone; // שמירת טלפון
            u.Role = "viewer"; // ברירת מחדל – צופה רגיל

            int rows = u.Save(); // שמירה למסד הנתונים
            if (rows <= 0) // אם לא נשמר בהצלחה
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('הרשמה נכשלה');", true); // הודעת שגיאה
                return;
            }

            Users logged = Users.CheckLogin(email, pass); // ניסיון להתחבר אוטומטית לאחר הרשמה
            if (logged == null) // אם ההתחברות נכשלה
            {
                Response.Redirect(ResolveUrl("~/Login.aspx"), true); // מעבר לדף התחברות רגיל
                return;
            }

            Session["Uid"] = logged.Id; // שמירת מזהה המשתמש בסשן
            Session["FullName"] = logged.FullName; // שמירת שם מלא בסשן
            string role = ""; // משתנה מקומי עבור תפקיד
            if (logged.Role != null) role = logged.Role.ToLower(); // המרה לאותיות קטנות
            Session["Role"] = role; // שמירת התפקיד בסשן

            if (role == "admin") // אם המשתמש הוא אדמין
                Response.Redirect(ResolveUrl("~/AdminManage/CarList.aspx"), true); // מעבר לניהול רכבים
            else
                Response.Redirect(ResolveUrl("~/AdminManage/SearchCar.aspx"), true); // מעבר לחיפוש רכב רגיל
        }
    }
}