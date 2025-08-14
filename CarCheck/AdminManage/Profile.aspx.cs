using System;
using System.IO;
using System.Web;
using System.Web.UI;
using BLL;

namespace CarCheck.AdminManage
{
    public partial class Profile : Page
    {
        private string Clean(string s) => (s ?? "").Trim(); // מנקה מחרוזת – אם null מחזיר ריק, אחרת Trim

        private int CurrentUid() // מחזיר את מזהה המשתמש מתוך הסשן
        {
            int uid = 0; // משתנה מקומי למזהה
            if (Session["Uid"] != null) int.TryParse(Session["Uid"] + "", out uid); // ממיר את הערך למספר
            return uid; // מחזיר את התוצאה
        }

        private string Versionize(string vpath) // מוסיף מזהה גרסה ל־URL כדי למנוע קאש
        {
            try
            {
                string p = Server.MapPath(vpath); // ממפה נתיב וירטואלי לפיזי
                if (File.Exists(p)) // אם הקובץ קיים
                    return ResolveUrl(vpath.Split('?')[0] + "?v=" + File.GetLastWriteTimeUtc(p).Ticks); // מחזיר URL עם מזהה זמן
            }
            catch { }
            return ResolveUrl(vpath + "?v=" + DateTime.UtcNow.Ticks); // אם הקובץ לא קיים מחזיר תאריך נוכחי
        }

        private string GetAvatarUrl(int uid) // מחזיר את כתובת התמונה של המשתמש
        {
            var sess = Session["AvatarUrl"] as string; // בדיקת כתובת מתוך הסשן
            if (!string.IsNullOrWhiteSpace(sess)) return Versionize(sess); // אם קיים ערך מחזיר עם גרסה

            string jpg = $"~/AdminManage/uploads/avatars/user_{uid}.jpg"; // נתיב לקובץ jpg
            string png = $"~/AdminManage/uploads/avatars/user_{uid}.png"; // נתיב לקובץ png
            try
            {
                if (File.Exists(Server.MapPath(jpg))) return Versionize(jpg); // מחזיר jpg אם קיים
                if (File.Exists(Server.MapPath(png))) return Versionize(png); // אחרת png אם קיים
            }
            catch { }
            return Versionize("~/AdminManage/assets/avatars/face-1.jpg"); // תמונה ברירת מחדל
        }

        protected void Page_Load(object sender, EventArgs e) // מופעל בטעינת הדף
        {
            if (Session["Uid"] == null) // אם המשתמש לא מחובר
            {
                Response.Redirect(ResolveUrl("~/Login.aspx"), true); // ניתוב לדף התחברות
                return;
            }

            if (IsPostBack) return; // אם מדובר בהגשה מחדש, לא לטעון שוב

            int uid = CurrentUid(); // מקבל מזהה משתמש
            HfUid.Value = uid.ToString(); // שומר את המזהה בשדה מוסתר

            var u = Users.GetById(uid); // מביא את פרטי המשתמש מהמסד
            if (u != null)
            {
                TxtFull.Text = u.FullName ?? ""; // שם מלא
                TxtUser.Text = u.Username ?? ""; // שם משתמש
                TxtEmail.Text = u.Email ?? ""; // אימייל
                TxtPhone.Text = u.PhoneNumber ?? ""; // טלפון
            }

            ImgPreview.ImageUrl = GetAvatarUrl(uid); // הצגת תמונה
        }

        protected void BtnSave_Click(object sender, EventArgs e) // מופעל בלחיצה על שמירה
        {
            int uid = CurrentUid(); // מזהה משתמש
            var u = Users.GetById(uid) ?? new Users { Id = uid }; // מביא את המשתמש או יוצר חדש

            u.FullName = Clean(TxtFull.Text); // עדכון שם מלא
            u.Username = Clean(TxtUser.Text); // עדכון שם משתמש
            u.Email = Clean(TxtEmail.Text); // עדכון מייל
            u.PhoneNumber = Clean(TxtPhone.Text); // עדכון טלפון

            string p1 = Clean(TxtNewPass.Text); // סיסמה חדשה
            string p2 = Clean(TxtNewPass2.Text); // אימות סיסמה
            if (!string.IsNullOrEmpty(p1) || !string.IsNullOrEmpty(p2))
            {
                if (p1 != p2) // בדיקת התאמה
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "p", "alert('הסיסמאות אינן תואמות');", true); // הצגת שגיאה
                    return;
                }
                u.PasswordHash = p1; // שמירת סיסמה (לימודי בלבד)
            }

            int rows = u.Save(); // שמירה למסד
            if (rows <= 0)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "errU", "alert('שמירת הפרופיל נכשלה');", true); // שגיאת שמירה
                return;
            }

            if (FileAvatar.HasFile) // אם נבחר קובץ
            {
                try
                {
                    var ext = Path.GetExtension(FileAvatar.FileName).ToLower(); // סיומת קובץ
                    if (ext == ".jpeg") ext = ".jpg"; // התאמה ל־.jpg
                    if (ext != ".jpg" && ext != ".png") // בדיקת פורמט
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "badType", "alert('נא לבחור קובץ JPG/PNG');", true);
                        return;
                    }
                    if (FileAvatar.PostedFile.ContentLength > 5 * 1024 * 1024) // בדיקת גודל קובץ
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "big", "alert('הקובץ גדול מדי (מקס׳ ~5MB)');", true);
                        return;
                    }

                    string vdir = "~/AdminManage/uploads/avatars/"; // נתיב וירטואלי
                    string pdir = Server.MapPath(vdir); // נתיב פיזי
                    Directory.CreateDirectory(pdir); // יצירת תיקייה אם לא קיימת

                    string vpath = vdir + $"user_{uid}{ext}"; // נתיב לשמירה
                    string ppath = Server.MapPath(vpath); // מיפוי לנתיב פיזי

                    FileAvatar.SaveAs(ppath); // שמירת הקובץ

                    string other = ext == ".png" ? vdir + $"user_{uid}.jpg" : vdir + $"user_{uid}.png"; // מחיקת סיומת אחרת
                    string otherP = Server.MapPath(other);
                    if (File.Exists(otherP)) File.Delete(otherP);

                    Session["AvatarUrl"] = vpath; // שמירה בסשן

                    ImgPreview.ImageUrl = Versionize(vpath); // הצגה עם גרסה
                }
                catch
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "errImg", "alert('שמירת התמונה נכשלה');", true); // שגיאה בשמירה
                    return;
                }
            }

            ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('הפרופיל נשמר בהצלחה');", true); // הצלחה
        }
    }
}
