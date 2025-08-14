using System; 
using System.Web.UI; 
using BLL; 

namespace CarCheck.AdminManage 
{
    public partial class UserAddEdit : Page 
    {
        private string Clean(string s) // פונקציה שמנקה מחרוזת מרווחים ואם נול מחזירה ריק
        {
            if (s == null) return ""; // אם null מחזיר מחרוזת ריקה
            return s.Trim(); // מחזיר את המחרוזת לאחר הסרת רווחים מהקצוות
        }

        protected void Page_Load(object sender, EventArgs e) // פעולה שפועלת בכל טעינת עמוד
        {
            if (IsPostBack) return; // אם זו לא טעינה ראשונה – יוצא מהפונקציה

            int id = 0; // מזהה המשתמש לעריכה (אם קיים)
            string q = Request.QueryString["Id"]; // מביא את המזהה מה URL
            if (q != null) // אם יש פרמטר Id
            {
                q = q.Trim(); // מנקה רווחים
                if (q != "") // אם לא ריק
                {
                    int.TryParse(q, out id); // מנסה להמיר למספר
                }
            }

            if (id > 0) // אם מדובר בעריכת משתמש קיים
            {
                Users u = Users.GetById(id); // מביא את המשתמש מהמסד לפי מזהה
                if (u == null) // אם לא נמצא
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "nf", // מציג הודעת שגיאה
                        "alert('המשתמש לא נמצא');location.href='UserList.aspx';", true);
                    return;
                }

                LitTitle.Text = "עריכת משתמש"; // מעדכן כותרת הדף
                HfId.Value = u.Id.ToString(); // שומר את המזהה בשדה מוסתר

                if (u.Username == null) TxtUsername.Text = ""; else TxtUsername.Text = u.Username; // מציג שם משתמש
                if (u.FullName == null) TxtFullName.Text = ""; else TxtFullName.Text = u.FullName; // מציג שם מלא
                if (u.Email == null) TxtEmail.Text = ""; else TxtEmail.Text = u.Email; // מציג אימייל
                if (u.PhoneNumber == null) TxtPhone.Text = ""; else TxtPhone.Text = u.PhoneNumber; // מציג טלפון

                string role = ""; // יכיל את תפקיד המשתמש
                if (u.Role != null) role = u.Role.ToLower(); // ממיר לאותיות קטנות
                if (role != "admin" && role != "viewer") role = "viewer"; // רק ערכים חוקיים
                DdlRole.SelectedValue = role; // מציג ברשימה הנפתחת

            }
            else // אם מדובר ביצירת משתמש חדש
            {
                LitTitle.Text = "הוספת משתמש"; // כותרת הדף
                HfId.Value = "0"; // מזהה 0
                DdlRole.SelectedValue = "viewer"; // תפקיד ברירת מחדל
                ChkActive.Checked = true; // המשתמש מופעל כברירת מחדל
            }
        }

        protected void BtnSave_Click(object sender, EventArgs e) // לחיצה על כפתור שמירה
        {
            int id = 0; // מזהה משתמש
            int.TryParse(HfId.Value, out id); // מנסה להמיר את הערך המוסתר למספר

            string username = Clean(TxtUsername.Text); // ניקוי שדה שם משתמש
            string fullName = Clean(TxtFullName.Text); // ניקוי שדה שם מלא
            string email = Clean(TxtEmail.Text); // ניקוי שדה אימייל
            string phone = Clean(TxtPhone.Text); // ניקוי שדה טלפון
            string role = DdlRole.SelectedValue; // ערך נבחר ברשימת תפקידים
            bool isActive = ChkActive.Checked; // האם המשתמש פעיל

            string pass = Clean(TxtNewPass.Text); // סיסמה חדשה
            string pass2 = Clean(TxtNewPass2.Text); // אימות סיסמה

            if (username == "" || email == "") // אם לא הוזן שם משתמש או אימייל
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "req", "alert('שם משתמש ואימייל הם שדות חובה');", true); // הודעה
                return;
            }

            if (id <= 0 && pass == "") // אם זה משתמש חדש ולא הוזנה סיסמה
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "p1", "alert('יש להזין סיסמה בעת יצירת משתמש');", true); // הודעה
                return;
            }

            if (pass != "" && pass != pass2) // אם הוזנה סיסמה אך לא תואמת לאימות
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "p2", "alert('הסיסמאות אינן תואמות');", true); // הודעה
                return;
            }

            Users u; // אובייקט משתמש
            if (id > 0) // אם עריכה של משתמש קיים
            {
                u = Users.GetById(id); // מביא מהמסד
                if (u == null) u = new Users(); // אם לא נמצא יוצר חדש
                u.Id = id; // שומר את המזהה
            }
            else // אם זה משתמש חדש
            {
                u = new Users(); // יוצר אובייקט חדש
                u.Id = 0; // מזהה אפס
            }

            u.Username = username; // שומר שם משתמש
            u.FullName = fullName; // שומר שם מלא
            u.Email = email; // שומר אימייל
            u.PhoneNumber = phone; // שומר טלפון
            u.Role = role; // שומר תפקיד

            if (pass != "") // אם הוזנה סיסמה חדשה
            {
                u.PasswordHash = pass; // שומר את הסיסמה (ללא הצפנה בקוד הזה)
            }

            int rows = u.Save(); // שומר למסד הנתונים
            if (rows > 0) // אם השמירה הצליחה
            {
                Response.Redirect(ResolveUrl("~/AdminManage/UserList.aspx"), true); // מעבר לעמוד רשימת משתמשים
                return;
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('שמירת המשתמש נכשלה');", true); // הודעת שגיאה
        }
    }
}
