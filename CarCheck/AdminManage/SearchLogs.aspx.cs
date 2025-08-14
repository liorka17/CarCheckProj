using System; 
using System.Collections.Generic; 
using System.Linq; 
using System.Text; 
using System.Web; 
using System.Web.UI;
using System.Web.UI.WebControls; 
using BLL; 

namespace CarCheck.AdminManage // מרחב שמות לניהול אדמין של CarCheck
{
    public partial class SearchLogs : Page // דף ניהול יומני חיפוש
    {
        private static string Clean(string s) // פונקציה שמנקה מחרוזת מרווחים ואם null מחזירה ""
        {
            if (s == null) return ""; // אם המחרוזת null מחזיר ריק
            return s.Trim(); // מחזיר מחרוזת ללא רווחים בתחילה ובסוף
        }

        protected void Page_Load(object sender, EventArgs e) // נטען עם טעינת הדף
        {
            if (!IsPostBack) // בטעינה ראשונה בלבד
            {
                DateTime now = DateTime.Now; // שומר את הזמן הנוכחי
                TxtFrom.Text = now.AddDays(-7).ToString("yyyy-MM-dd"); // קובע "מתאריך" לשבוע אחורה
                TxtTo.Text = now.ToString("yyyy-MM-dd"); // קובע "עד תאריך" להיום
                BindGrid(); // טוען את הנתונים לטבלה
            }
        }

        private List<SearchLog> GetFilteredData() // מחזיר את הנתונים המסוננים
        {
            List<SearchLog> data; // מגדיר רשימה של SearchLog
            DateTime from, to; // תאריכים לסינון
            bool hasFrom = DateTime.TryParse(TxtFrom.Text, out from); // מנסה להמיר את הטקסט לתאריך
            bool hasTo = DateTime.TryParse(TxtTo.Text, out to); // מנסה להמיר את הטקסט לתאריך

            if (hasFrom && hasTo) // אם שני התאריכים תקינים
                data = SearchLog.GetAllRange(from, to); // מחזיר רשומות בטווח התאריכים
            else
                data = SearchLog.GetAll(); // אם לא תקינים – מחזיר את כל הרשומות

            string plate = Clean(TxtPlate.Text); // מנקה את שדה מספר הרכב
            if (plate != "") // אם הוזן מספר רכב
                data = data.Where(x => (x.MisparRechev ?? "").Contains(plate)).ToList(); // מסנן לפי מספר הרכב

            int uidFilter; // מזהה משתמש
            if (int.TryParse(Clean(TxtUserId.Text), out uidFilter) && uidFilter > 0) // אם מזהה תקין
                data = data.Where(x => x.UserId == uidFilter).ToList(); // מסנן לפי מזהה המשתמש

            data = data.OrderByDescending(x => x.CreatedAt).ToList(); // ממיין לפי תאריך מהחדש לישן
            return data; // מחזיר את הרשימה
        }

        private void BindGrid() // קושר נתונים ל־Repeater
        {
            List<SearchLog> data = GetFilteredData(); // מקבל את הנתונים לאחר סינון
            RptLogs.DataSource = data; // מגדיר מקור נתונים
            RptLogs.DataBind(); // מבצע את הקשירה בפועל

            bool hasRows = data.Count > 0; // בודק אם יש תוצאות
            PnlTable.Visible = hasRows; // מציג את הטבלה אם יש
            PnlEmpty.Visible = !hasRows; // מציג הודעה אם אין
        }

        protected void BtnFilter_Click(object sender, EventArgs e) // כפתור סינון נלחץ
        {
            BindGrid(); // רענון התצוגה לפי סינון
        }

        protected void BtnClear_Click(object sender, EventArgs e) // כפתור ניקוי נלחץ
        {
            TxtFrom.Text = ""; // מנקה את שדה מתאריך
            TxtTo.Text = ""; // מנקה את שדה עד תאריך
            TxtPlate.Text = ""; // מנקה את שדה מספר רכב
            TxtUserId.Text = ""; // מנקה את שדה מזהה משתמש
            BindGrid(); // טוען את כל הנתונים מחדש
        }

        protected void RptLogs_ItemCommand(object source, RepeaterCommandEventArgs e) // אירוע פקודה בתוך Repeater
        {
            if (e.CommandName == "del") // אם הפקודה היא מחיקה
            {
                int id; // מזהה למחיקה
                if (int.TryParse(e.CommandArgument + "", out id) && id > 0) // אם המזהה תקף
                {
                    int rows = SearchLog.DeleteById(id); // מנסה למחוק לפי מזהה
                    if (rows > 0) // אם הצליח למחוק
                        ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('נמחק בהצלחה');", true); // הודעת הצלחה
                    else
                        ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('מחיקה נכשלה');", true); // הודעת שגיאה

                    BindGrid(); // רענון התצוגה
                }
            }
        }

        protected string CarIdOrDash(object carIdObj) // מחזיר מזהה רכב או מקף אם לא קיים
        {
            int id; // מזהה רכב
            if (int.TryParse((carIdObj + "").Trim(), out id) && id > 0) // אם תקין
                return id.ToString(); // מחזיר את המזהה
            return "—"; // אחרת מחזיר מקף
        }

        protected void BtnExportCsv_Click(object sender, EventArgs e) // כפתור ייצוא CSV
        {
            List<SearchLog> data = GetFilteredData(); // מביא את הנתונים
            string csv = BuildCsv(data); // בונה מחרוזת CSV
            string fileName = "SearchLogs_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv"; // שם לקובץ

            Response.Clear(); // איפוס תגובה
            Response.ContentType = "text/csv; charset=utf-8"; // קובע סוג קובץ
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName); // הופך לקובץ להורדה

            byte[] bom = Encoding.UTF8.GetPreamble(); // מוסיף BOM לקידוד
            Response.BinaryWrite(bom); // כותב את ה־BOM

            Response.Write(csv); // כותב את הנתונים
            Response.Flush(); // שולח אותם
            Response.End(); // מסיים את התגובה
        }

        protected void BtnExportExcel_Click(object sender, EventArgs e) // כפתור ייצוא Excel
        {
            List<SearchLog> data = GetFilteredData(); // מביא את הנתונים
            string html = BuildExcelHtml(data); // בונה HTML של טבלה
            string fileName = "SearchLogs_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".xls"; // שם קובץ

            Response.Clear(); // איפוס תגובה
            Response.ContentType = "application/vnd.ms-excel"; // סוג MIME לאקסל
            Response.AddHeader("Content-Disposition", "attachment; filename=" + fileName); // מוריד כקובץ

            Response.ContentEncoding = Encoding.UTF8; // קובע קידוד
            byte[] bom = Encoding.UTF8.GetPreamble(); // מוסיף BOM
            Response.BinaryWrite(bom); // כותב אותו

            Response.Write(html); // כותב את ה־HTML
            Response.Flush(); // שולח אותו
            Response.End(); // מסיים תגובה
        }

        private string CsvCell(string s) // פונקציה שמכינה תא CSV
        {
            if (s == null) s = ""; // אם null אז ריק
            s = s.Replace("\"", "\"\""); // מחליף גרשיים כפולים
            if (s.IndexOf(',') >= 0 || s.IndexOf('"') >= 0 || s.IndexOf('\n') >= 0 || s.IndexOf('\r') >= 0)
                s = "\"" + s + "\""; // אם יש תו בעייתי מוסיף גרשיים
            return s; // מחזיר את התא
        }

        private string BuildCsv(List<SearchLog> data) // בונה מחרוזת CSV
        {
            StringBuilder sb = new StringBuilder(); // אוגר מחרוזת
            sb.AppendLine("תאריך,UserId,מספר רכב,CarId"); // שורת כותרת

            int i = 0; // אינדקס
            while (i < data.Count) // מעבר על כל הרשומות
            {
                SearchLog r = data[i]; // רשומה נוכחית
                string created = r.CreatedAt.ToString("yyyy-MM-dd HH:mm"); // תאריך
                string uid = r.UserId.ToString(); // מזהה משתמש
                string plate = r.MisparRechev == null ? "" : r.MisparRechev; // מספר רכב
                string car = r.CarId > 0 ? r.CarId.ToString() : ""; // מזהה רכב

                sb.Append(CsvCell(created)).Append(","); // תא תאריך
                sb.Append(CsvCell(uid)).Append(","); // תא מזהה
                sb.Append(CsvCell(plate)).Append(","); // תא מספר רכב
                sb.Append(CsvCell(car)).AppendLine(); // תא מזהה רכב

                i++; // עובר לרשומה הבאה
            }

            return sb.ToString(); // מחזיר את כל הטקסט
        }

        private string BuildExcelHtml(List<SearchLog> data) // בונה טבלת HTML ל־Excel
        {
            StringBuilder sb = new StringBuilder(); // אוגר מחרוזות
            sb.Append("<html><head><meta charset='utf-8' /></head><body>"); // פתיחת HTML
            sb.Append("<table border='1' cellspacing='0' cellpadding='4'>"); // פתיחת טבלה
            sb.Append("<tr><th>תאריך</th><th>UserId</th><th>מספר רכב</th><th>CarId</th></tr>"); // שורת כותרת

            int i = 0; // אינדקס
            while (i < data.Count) // מעבר על כל הרשומות
            {
                SearchLog r = data[i]; // רשומה נוכחית
                sb.Append("<tr>"); // שורת טבלה
                sb.Append("<td>").Append(HttpUtility.HtmlEncode(r.CreatedAt.ToString("yyyy-MM-dd HH:mm"))).Append("</td>"); // תא תאריך
                sb.Append("<td>").Append(HttpUtility.HtmlEncode(r.UserId.ToString())).Append("</td>"); // תא מזהה
                sb.Append("<td>").Append(HttpUtility.HtmlEncode(r.MisparRechev == null ? "" : r.MisparRechev)).Append("</td>"); // תא מספר רכב
                sb.Append("<td>").Append(HttpUtility.HtmlEncode(r.CarId > 0 ? r.CarId.ToString() : "")).Append("</td>"); // תא מזהה רכב
                sb.Append("</tr>"); // סגירת שורה
                i++; // מעבר לרשומה הבאה
            }

            sb.Append("</table></body></html>"); // סגירת הטבלה וה־HTML
            return sb.ToString(); // מחזיר את HTML המלא
        }
    }
}
