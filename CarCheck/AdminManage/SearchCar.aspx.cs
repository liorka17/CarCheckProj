using System; 
using System.Data; 
using System.Web.UI; 
using DAL; 

namespace CarCheck.AdminManage 
{
    public partial class SearchCar : Page 
    {
        private static string Clean(string s) // פונקציה שמנקה מחרוזת מרווחים מיותרים
        {
            string t = s; // שומר את הערך המקורי
            if (t == null) t = ""; // אם null מחליף למחרוזת ריקה
            t = t.Trim(); // מסיר רווחים בתחילה ובסוף
            return t; // מחזיר את המחרוזת הנקייה
        }

        protected void Page_Load(object sender, EventArgs e) // נטען כאשר הדף עולה
        {
            if (!IsPostBack) // רק בפעם הראשונה שהעמוד נטען, לא ברענון או שליחת טופס
            {
                string role = (Session["Role"] + "").ToLower(); // לוקח את התפקיד של המשתמש מה-Session
                bool isAdmin = role == "admin"; // בודק אם המשתמש הוא אדמין
                BtnSaveCar.Visible = isAdmin; // כפתור שמירת רכב יופיע רק אם המשתמש אדמין
            }
        }

        private void BindRow(DataRow dr) // פעולה שמציגה נתוני רכב בטופס מתוך שורת נתונים
        {
            LblMispar.Text = dr["MisparRechev"] + ""; // מציג מספר רכב
            LblTozeret.Text = dr["TozeretNm"] + ""; // מציג יצרן
            LblDegem.Text = dr["DegemNm"] + ""; // מציג דגם
            LblShana.Text = dr["ShnatYitzur"] + ""; // מציג שנת ייצור
            LblTzeva.Text = dr["TzevaRechev"] + ""; // מציג צבע
            LblTokef.Text = dr["TokefDt"] + ""; // מציג תוקף רישוי
            LblBaalut.Text = dr["ZehutBaaleiRechev"] + ""; // מציג בעלות
            LblSug.Text = dr["SugatRechev"] + ""; // מציג סוג רכב
            LblMivchan.Text = dr["MivchanAcharon"] + ""; // מציג מועד מבחן אחרון
            LblNefah.Text = dr["NephachManoa"] + ""; // מציג נפח מנוע
            LblDelek.Text = dr["SugDelekNm"] + ""; // מציג סוג דלק
            LblMisgeret.Text = dr["Misgeret"] + ""; // מציג מספר שלדה
            LblZehYetzer.Text = dr["ZehYetzer"] + ""; // מציג מזהה יצרן
        }

        protected void BtnSearch_Click(object sender, EventArgs e) // אירוע לחיצה על כפתור "חפש"
        {
            string plate = Clean(TxtPlate.Text); // מנקה את תוכן תיבת הקלט
            if (plate == "") // אם לא הוזן מספר רכב
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "a", "alert('נא להזין מספר רכב');", true); // הודעה למשתמש
                PnlResult.Visible = false; // מסתיר את אזור התוצאה
                return; // יוצא מהפעולה
            }

            DataRow dr = CarApiHelper.GetCarFromApi(plate); // שולף נתוני רכב מה-API לפי מספר רכב
            if (dr == null) // אם לא נמצאו נתונים
            {
                PnlResult.Visible = false; // מסתיר את אזור התוצאה
                ScriptManager.RegisterStartupScript(this, GetType(), "b", "alert('לא נמצאו נתונים לרכב הזה');", true); // מציג הודעת שגיאה
                return; // יוצא
            }

            BindRow(dr); // מציג את הנתונים בטופס
            PnlResult.Visible = true; // מציג את אזור התוצאה
        }

        protected void BtnSaveCar_Click(object sender, EventArgs e) // אירוע לחיצה על כפתור "שמור רכב"
        {
            string plate = Clean(TxtPlate.Text); // מנקה את מספר הרכב
            if (plate == "") // אם לא הוזן
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "x1", "alert('נא להזין מספר רכב');", true); // מציג הודעה
                return; // יוצא
            }

            DataRow dr = CarApiHelper.GetCarFromApi(plate); // שולף את הנתונים מה-API שוב
            if (dr == null) // אם לא חזרו נתונים
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "x2", "alert('לא ניתן לשמור: אין נתונים מהרשות');", true); // הודעה מתאימה
                return; // יציאה
            }

            int carId = CarDAL.UpsertFromApiRow(dr); // שומר או מעדכן את הרכב במסד נתונים
            if (carId > 0) // אם הצליח
                ScriptManager.RegisterStartupScript(this, GetType(), "x3", "alert('הרכב נשמר/עודכן');", true); // הודעת הצלחה
            else
                ScriptManager.RegisterStartupScript(this, GetType(), "x4", "alert('שמירת הרכב נכשלה');", true); // הודעת כישלון
        }

        protected void BtnSaveSearch_Click(object sender, EventArgs e) // אירוע לחיצה על "שמור חיפוש"
        {
            int uid = 0; // ברירת מחדל למזהה משתמש
            if (Session["Uid"] != null) int.TryParse(Session["Uid"] + "", out uid); // מנסה להמיר את ה־Uid מה־Session למספר

            string plate = Clean(TxtPlate.Text); // מנקה את מספר הרכב
            if (plate == "") // אם לא הוזן
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "y1", "alert('נא להזין מספר רכב');", true); // הודעה
                return; // יוצא
            }

            int carId = CarDAL.GetIdByPlate(plate); // מנסה להביא את מזהה הרכב מה־DB לפי המספר
            int rows = SearchDAL.SaveSearch(uid, plate, carId); // שומר את החיפוש בטבלת הלוגים

            if (rows > 0) // אם נשמר בהצלחה
                ScriptManager.RegisterStartupScript(this, GetType(), "y2", "alert('החיפוש נשמר');", true); // הודעה חיובית
            else
                ScriptManager.RegisterStartupScript(this, GetType(), "y3", "alert('שמירת החיפוש נכשלה');", true); // הודעת שגיאה
        }
    }
}
