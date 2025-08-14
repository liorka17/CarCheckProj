using BLL;
using System;
using System.Web.UI;

namespace CarCheck
{
    public partial class Login : Page // מחלקת עמוד ההתחברות, יורשת מהמחלקה Page של WebForms
    {
        protected void Page_Load(object sender, EventArgs e) // מופעל בעת טעינת העמוד
        {
            if (IsPostBack) return; // אם מדובר בטעינה מחדש של העמוד בעקבות לחיצה על כפתור, יוצא מהפעולה

            if (Session["Uid"] != null) // אם המשתמש כבר מחובר (session פעיל)
            {
                string role = ""; // משתנה שישמור את תפקיד המשתמש
                if (Session["Role"] != null) role = (Session["Role"] + "").ToLower(); // שומר את התפקיד באותיות קטנות

                if (role == "admin") // אם המשתמש הוא אדמין
                {
                    Response.Redirect(ResolveUrl("~/AdminManage/CarList.aspx"), true); // מעביר אותו לעמוד הניהול של הרכבים
                    return;
                }

                Response.Redirect(ResolveUrl("~/AdminManage/SearchCar.aspx"), true); // אם אינו אדמין, מעביר לעמוד חיפוש רכבים
                return;
            }
        }

        protected void BtnLogin_Click(object sender, EventArgs e) // מופעל כשנלחץ כפתור ההתחברות
        {
            string userInput = ""; // ישמור את שם המשתמש או האימייל שהוזן
            string pass = ""; // ישמור את הסיסמה שהוזנה

            if (TxtEmail.Text != null) userInput = TxtEmail.Text.Trim(); // מקבל את הטקסט שהוזן ומסיר רווחים
            if (TxtPass.Text != null) pass = TxtPass.Text.Trim(); // מקבל את הסיסמה ומסיר רווחים

            if (userInput == "" || pass == "") // אם אחד מהם ריק
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "a", "alert('נא להזין אימייל/שם משתמש וסיסמה');", true); // מציג הודעת שגיאה לגולש
                return;
            }

            Users u = Users.CheckLogin(userInput, pass); // בודק אם קיימת התאמה במסד הנתונים
            if (u == null) // אם לא נמצאה התאמה
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "b", "alert('שם משתמש או סיסמה שגויים');", true); // מציג הודעת שגיאה
                return;
            }

            Session["Uid"] = u.Id; // שומר את מזהה המשתמש בזיכרון ה־session
            Session["FullName"] = u.FullName; // שומר את השם המלא של המשתמש

            string role = ""; // משתנה עבור תפקיד המשתמש
            if (u.Role != null) role = u.Role.ToLower(); // שומר את תפקיד המשתמש באותיות קטנות
            Session["Role"] = role; // שומר את התפקיד ב־session

            if (role == "admin") // אם מדובר במשתמש אדמין
            {
                Response.Redirect(ResolveUrl("~/AdminManage/CarList.aspx"), true); // מעביר לעמוד ניהול רכבים
                return;
            }

            Response.Redirect(ResolveUrl("~/AdminManage/SearchCar.aspx"), true); // אחרת מעביר לעמוד חיפוש רכבים
        }
    }
}
