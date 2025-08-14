using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI;
using BLL;

namespace CarCheck.AdminManage
{
    public partial class MySearches : Page // דף ASPX שמציג את החיפושים של המשתמש המחובר
    {
        private static string Clean(string s) // פעולה שמחזירה מחרוזת נקייה מרווחים
        {
            if (s == null) return ""; // אם המחרוזת ריקה מחזיר מחרוזת ריקה
            return s.Trim(); // מחזיר את המחרוזת לאחר הסרת רווחים מההתחלה והסוף
        }

        protected void Page_Load(object sender, EventArgs e) // מופעלת בעת טעינת הדף
        {
            if (!IsPostBack) // אם לא מדובר ברענון דף (למשל לחיצה על כפתור)
            {
                string qPlate = Request.QueryString["plate"]; // קורא פרמטר plate מה־URL אם קיים
                if (!string.IsNullOrEmpty(qPlate)) TxtPlate.Text = qPlate; // אם יש ערך, שים אותו בטקסטבוקס

                BindGrid(); // טען את הטבלה עם החיפושים של המשתמש
            }
        }

        private int CurrentUserId() // פעולה שמחזירה את מזהה המשתמש מה־Session
        {
            int uid = 0; // הגדרת משתנה למזהה
            if (Session["Uid"] != null) int.TryParse(Session["Uid"] + "", out uid); // אם קיים מזהה ב־Session, ננסה להמיר למספר
            return uid; // נחזיר את המזהה
        }

        private void BindGrid() // פעולה שמביאה נתונים ומציגה אותם בטבלה
        {
            int uid = CurrentUserId(); // מקבל את מזהה המשתמש המחובר
            if (uid <= 0) // אם אין משתמש מחובר
            {
                Response.Redirect(ResolveUrl("~/Login.aspx"), true); // מעביר לדף ההתחברות
                return;
            }

            // שליפת נתונים
            DateTime from, to; // משתנים עבור טווח תאריכים
            List<SearchLog> data; // רשימת תוצאות

            bool hasFrom = DateTime.TryParse(TxtFrom.Text, out from); // ננסה להמיר את השדה מתאריך התחלה
            bool hasTo = DateTime.TryParse(TxtTo.Text, out to); // ננסה להמיר את השדה מתאריך סיום

            if (hasFrom && hasTo) // אם שני התאריכים תקינים
            {
                data = SearchLog.GetByUserRange(uid, from, to); // שלוף טווח לפי משתמש
            }
            else
            {
                data = SearchLog.GetByUser(uid); // שלוף את כל החיפושים של המשתמש
            }

            string plate = Clean(TxtPlate.Text); // מנקה את טקסט לוחית הרישוי מהקלט
            if (plate != "") // אם הוזנה לוחית
            {
                string p = plate; // שם עזר
                data = data.Where(x => (x.MisparRechev ?? "").Contains(p)).ToList(); // סינון לפי טקסט בלוחית
            }

            RptLogs.DataSource = data; // הגדרת מקור נתונים לריפיטר
            RptLogs.DataBind(); // הצגת הנתונים בריפיטר

            bool hasRows = data.Count > 0; // בדיקה אם יש תוצאות
            PnlTable.Visible = hasRows; // הצגת הפאנל אם יש תוצאות
            PnlEmpty.Visible = !hasRows; // הצגת הודעת "אין תוצאות" אם אין תוצאות
        }

        protected void BtnFilter_Click(object sender, EventArgs e) // פעולה שמופעלת בלחיצה על כפתור סינון
        {
            BindGrid(); // טען מחדש את הנתונים לפי הסינון
        }

        protected void BtnClear_Click(object sender, EventArgs e) // פעולה שמופעלת בלחיצה על כפתור איפוס
        {
            TxtFrom.Text = ""; // איפוס תאריך התחלה
            TxtTo.Text = ""; // איפוס תאריך סיום
            TxtPlate.Text = ""; // איפוס שדה לוחית
            BindGrid(); // טען מחדש את כל הנתונים
        }

        protected string CarIdOrDash(object carIdObj) // מחזיר מזהה רכב או מקף אם לא תקין
        {
            int id;
            if (int.TryParse((carIdObj + "").Trim(), out id) && id > 0) return id.ToString(); // אם קלט תקין, מחזיר את המזהה כמחרוזת
            return "—"; // אחרת מחזיר מקף
        }
    }
}
