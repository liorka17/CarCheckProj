using System;
using System.Web.UI;
using BLL;

namespace CarCheck.AdminManage
{
    public partial class CarAddEdit : Page // עמוד ASP.NET לניהול טופס הוספה/עריכה של רכב
    {
        private string Clean(string s) // פונקציה שמחזירה מחרוזת נקייה מרווחים
        {
            if (s == null) return ""; // אם null מחזיר מחרוזת ריקה
            return s.Trim(); // מוחק רווחים מההתחלה והסוף
        }

        private bool TryParseInt(string s, out int value) // מנסה להמיר מחרוזת למספר שלם
        {
            if (s == null) s = ""; // אם null – שנה לריק
            s = s.Trim(); // הסר רווחים
            return int.TryParse(s, out value); // החזר האם הצליח להמיר
        }

        private bool TryParseDate(string s, out DateTime value) // מנסה להמיר מחרוזת לתאריך
        {
            if (s == null) s = ""; // אם null – שנה לריק
            s = s.Trim(); // הסר רווחים
            return DateTime.TryParse(s, out value); // החזר האם הצליח להמיר
        }

        protected void Page_Load(object sender, EventArgs e) // נטען בעת טעינת הדף
        {
            if (IsPostBack) return; // אם חזרה מפעולה – אל תמשיך בטעינה ראשונית

            int id = 0; // מזהה רכב
            string qid = Request.QueryString["Id"]; // קבלת מזהה מה-URL
            if (qid != null && qid.Trim() != "") // אם יש מזהה תקין
            {
                int.TryParse(qid.Trim(), out id); // ננסה להמיר למספר
            }

            if (id > 0) // עריכת רכב קיים
            {
                Car c = Car.GetById(id); // שליפת הרכב לפי מזהה
                if (c == null) // אם לא נמצא – הצג שגיאה
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "nf",
                        "alert('הרכב לא נמצא');location.href='CarList.aspx';", true);
                    return;
                }

                LitTitle.Text = "עריכת רכב"; // כותרת לעריכה
                HfId.Value = c.Id.ToString(); // שמירת מזהה מוסתר

                // מילוי השדות לפי הנתונים הקיימים (בדיקת null בכל שדה)
                if (c.MisparRechev == null) TxtPlate.Text = ""; else TxtPlate.Text = c.MisparRechev;
                if (c.TozeretNm == null) TxtMaker.Text = ""; else TxtMaker.Text = c.TozeretNm;
                if (c.DegemNm == null) TxtModel.Text = ""; else TxtModel.Text = c.DegemNm;
                if (c.ShnatYitzur == null) TxtYear.Text = ""; else TxtYear.Text = c.ShnatYitzur.Value.ToString();
                if (c.TzevaRechev == null) TxtColor.Text = ""; else TxtColor.Text = c.TzevaRechev;
                if (c.TokefDt == null) TxtTokef.Text = ""; else TxtTokef.Text = c.TokefDt.Value.ToString("yyyy-MM-dd");
                if (c.SugDelekNm == null) TxtFuel.Text = ""; else TxtFuel.Text = c.SugDelekNm;
                if (c.Misgeret == null) TxtMisgeret.Text = ""; else TxtMisgeret.Text = c.Misgeret;
                if (c.ZehutBaaleiRechev == null) TxtBaalut.Text = ""; else TxtBaalut.Text = c.ZehutBaaleiRechev;
                if (c.SugatRechev == null) TxtSug.Text = ""; else TxtSug.Text = c.SugatRechev;
                if (c.NephachManoa == null) TxtEngine.Text = ""; else TxtEngine.Text = c.NephachManoa;
                if (c.ZehYetzer == null) TxtMakerId.Text = ""; else TxtMakerId.Text = c.ZehYetzer;
            }
            else // הוספת רכב חדש
            {
                LitTitle.Text = "הוספת רכב"; // כותרת להוספה
                HfId.Value = "0"; // מזהה מוסתר – ריק
            }
        }

        protected void BtnSave_Click(object sender, EventArgs e) // פעולה כשלוחצים על "שמור"
        {
            int id = 0; // מזהה הרכב
            int.TryParse(HfId.Value, out id); // המרה ממוסתר למספר

            Car c;
            if (id > 0) // עדכון רכב קיים
            {
                c = Car.GetById(id); // שליפת הרכב
                if (c == null) c = new Car(); // אם לא נמצא – צור חדש
                c.Id = id; // שמור את המזהה
            }
            else // הוספה
            {
                c = new Car(); // יצירת אובייקט חדש
                c.Id = 0; // מציין יצירה
            }

            // קלט מהשדות ושמירה באובייקט
            c.MisparRechev = Clean(TxtPlate.Text);
            c.TozeretNm = Clean(TxtMaker.Text);
            c.DegemNm = Clean(TxtModel.Text);

            int yearVal;
            if (TryParseInt(TxtYear.Text, out yearVal)) c.ShnatYitzur = yearVal;
            else c.ShnatYitzur = null;

            c.TzevaRechev = Clean(TxtColor.Text);

            DateTime tokefVal;
            if (TryParseDate(TxtTokef.Text, out tokefVal)) c.TokefDt = tokefVal;
            else c.TokefDt = null;

            c.SugDelekNm = Clean(TxtFuel.Text);
            c.Misgeret = Clean(TxtMisgeret.Text);
            c.ZehutBaaleiRechev = Clean(TxtBaalut.Text);
            c.SugatRechev = Clean(TxtSug.Text);
            c.NephachManoa = Clean(TxtEngine.Text);
            c.ZehYetzer = Clean(TxtMakerId.Text);

            int rows = c.Save(); // שמירה למסד הנתונים
            if (rows > 0) // הצלחה
            {
                Response.Redirect(ResolveUrl("~/AdminManage/CarList.aspx"), true); // מעבר לרשימת רכבים
            }
            else // כשלון
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err",
                    "alert('שמירת הרכב נכשלה');", true); // הודעה למשתמש
            }
        }
    }
}
