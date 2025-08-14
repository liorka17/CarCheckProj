using System;
using System.IO;
using System.Web.UI;

namespace CarCheck.AdminManage
{
    public partial class AdminPage : MasterPage // מחלקה עבור דף מאסטר של האדמין
    {
        private void Show(Control c, bool v) { if (c != null) c.Visible = v; } // פונקציה שמציגה או מסתירה אלמנט לפי ערך

        private string Versionize(string vpath) // מחזירה URL עם מזהה גרסה לפי זמן שינוי הקובץ
        {
            try
            {
                var clean = (vpath ?? "").Split('?')[0]; // מנקה פרמטרים מהנתיב
                var phys = Server.MapPath(clean); // ממיר לנתיב פיזי
                if (File.Exists(phys)) // אם הקובץ קיים
                    return ResolveUrl(clean + "?v=" + File.GetLastWriteTimeUtc(phys).Ticks); // מחזיר URL עם מזהה גרסה לפי זמן שינוי
            }
            catch { } // מתעלם משגיאות
            return ResolveUrl((vpath ?? "~/AdminManage/assets/avatars/face-1.jpg") + "?v=" + DateTime.UtcNow.Ticks); // אם הקובץ לא נמצא – מחזיר ברירת מחדל עם מזהה זמן
        }

        private string GetAvatarUrl() // מחזירה את כתובת תמונת האווטאר
        {
            var sess = Session["AvatarUrl"] as string; // בודק אם נשמרה תמונה זמנית בסשן
            if (!string.IsNullOrWhiteSpace(sess)) return Versionize(sess); // אם כן  מחזיר אותה עם מזהה גרסה

            int uid; // מזהה משתמש
            if (Session["Uid"] != null && int.TryParse(Session["Uid"].ToString(), out uid)) // אם יש מזהה משתמש בסשן
            {
                var dir = "~/AdminManage/assets/avatars/";
                var jpg = dir + $"user_{uid}.jpg"; // נתיב לתמונה בפורמט JPG
                var png = dir + $"user_{uid}.png"; // נתיב לתמונה בפורמט PNG
                try
                {
                    if (File.Exists(Server.MapPath(jpg))) return Versionize(jpg); // אם קיימת תמונת JPG  החזר אותה
                    if (File.Exists(Server.MapPath(png))) return Versionize(png); // אם קיימת תמונת PNG  החזר אותה
                }
                catch { } // מתעלם משגיאות
            }

            return Versionize("~/AdminManage/assets/avatars/face-1.jpg"); // ברירת מחדל  תמונת אווטאר כללית
        }

        protected void Page_Load(object sender, EventArgs e) // פעולה בעת טעינת הדף
        {
            if (Session["Uid"] == null) // אם המשתמש לא מחובר
            {
                Response.Redirect(ResolveUrl("~/Login.aspx"), true); // העבר לעמוד התחברות
                return;
            }

            ImgAvatarTop.ImageUrl = GetAvatarUrl(); // קובע את תמונת האווטאר של המשתמש

            if (IsPostBack) return; // אם מדובר בפעולת פוסטבק – לא לטעון שוב

            string role = (Session["Role"] + "").ToLower(); // תפקיד המשתמש
            bool isAdmin = role == "admin"; // האם הוא אדמין

            Show(LiAdminCars, isAdmin); // הצגת תפריט ניהול רכבים רק לאדמין
            Show(LiAdminUsers, isAdmin); // הצגת תפריט ניהול משתמשים רק לאדמין
            Show(LiAdminLogs, isAdmin); // הצגת תפריט לוגים רק לאדמין
            Show(LiUserMySearches, !isAdmin); // הצגת "החיפושים שלי" למשתמש רגיל
            Show(LiSearchCar, true); // הצגת חיפוש רכב תמיד
            Show(LiProfile, true); // הצגת פרופיל תמיד
        }
    }
}
