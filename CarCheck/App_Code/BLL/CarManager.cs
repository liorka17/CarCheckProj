using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace BLL // שכבת הלוגיקה העסקית של האפליקציה
{
    public class CarManager // מחלקה שאחראית על ניהול פעולות רכב
    {
        private static string OnlyDigits(string s) // מחזירה רק את הספרות מתוך מחרוזת
        {
            if (s == null) return ""; // אם המחרוזת ריקה נחזיר מחרוזת ריקה
            s = s.Trim(); // מסיר רווחים מההתחלה והסוף
            string r = ""; // מחרוזת שתכיל את הספרות שנאספו
            int i = 0; // מונה שמתחיל מ־0
            while (i < s.Length) // כל עוד לא עברנו על כל התווים במחרוזת
            {
                char ch = s[i]; // שומר את התו הנוכחי
                if (ch >= '0' && ch <= '9') r += ch; // אם זהו תו ספרה מוסיף אותו למחרוזת התוצאה
                i = i + 1; // ממשיך לתו הבא
            }
            return r; // מחזיר את התוצאה
        }

        private static int ToInt(object o) // ממיר אובייקט למספר שלם
        {
            if (o == null) return -1; // אם אין ערך מחזיר מינוס אחד
            int v;
            if (int.TryParse(o.ToString(), out v)) return v; // מנסה להמיר למספר שלם אם הצליח מחזיר אותו
            return -1; // אם לא הצליח מחזיר מינוס אחד
        }

        private static DateTime ToDate(object o) // ממיר אובייקט לתאריך
        {
            if (o == null) return DateTime.MinValue; // אם אין ערך מחזיר תאריך מינימלי
            DateTime d;
            if (DateTime.TryParse(o.ToString(), out d)) return d; // מנסה להמיר לתאריך אם הצליח מחזיר אותו
            return DateTime.MinValue; // אם לא הצליח מחזיר תאריך מינימלי
        }

        private static Car FromApiRow(DataRow dr) // ממיר שורת נתונים מרשומה לרכב
        {
            Car c = new Car(); // יוצר אובייקט רכב חדש
            c.MisparRechev = dr.Table.Columns.Contains("mispar_rechev") ? (dr["mispar_rechev"] + "") : ""; // קובע את מספר הרכב אם קיים בעמודה
            c.TozeretNm = dr.Table.Columns.Contains("tozeret_nm") ? (dr["tozeret_nm"] + "") : ""; // קובע את שם היצרן אם קיים
            c.DegemNm = dr.Table.Columns.Contains("degem_nm") ? (dr["degem_nm"] + "") : ""; // קובע את הדגם אם קיים
            c.ShnatYitzur = ToInt(dr.Table.Columns.Contains("shnat_yitzur") ? dr["shnat_yitzur"] : null); // קובע את שנת הייצור לאחר המרה למספר
            c.TzevaRechev = dr.Table.Columns.Contains("tzeva_rechev") ? (dr["tzeva_rechev"] + "") : ""; // קובע את הצבע אם קיים
            c.TokefDt = ToDate(dr.Table.Columns.Contains("tokef_dt") ? dr["tokef_dt"] : null); // קובע את תאריך התוקף לאחר המרה
            c.ZehutBaaleiRechev = dr.Table.Columns.Contains("baalut") ? (dr["baalut"] + "") : ""; // קובע את זהות הבעלים אם קיימת
            c.SugatRechev = dr.Table.Columns.Contains("sug_rechev") ? (dr["sug_rechev"] + "") : ""; // קובע את סוג הרכב אם קיים
            c.MivchanAcharon = ToDate(dr.Table.Columns.Contains("mivchan_acharon_dt") ? dr["mivchan_acharon_dt"] : null); // קובע את מועד הטסט האחרון
            c.NephachManoa = dr.Table.Columns.Contains("nefah_manoa") ? (dr["nefah_manoa"] + "") : ""; // קובע את נפח המנוע אם קיים
            c.SugDelekNm = dr.Table.Columns.Contains("sug_delek_nm") ? (dr["sug_delek_nm"] + "") : ""; // קובע את סוג הדלק אם קיים
            c.Misgeret = dr.Table.Columns.Contains("misgeret") ? (dr["misgeret"] + "") : ""; // קובע את מספר השלדה אם קיים
            c.ZehYetzer = dr.Table.Columns.Contains("zehut_yetzer") ? (dr["zehut_yetzer"] + "") : ""; // קובע את זהות היצרן אם קיימת
            c.DateFetched = DateTime.Now; // קובע את תאריך שליפת הנתונים
            return c; // מחזיר את הרכב שנוצר
        }

        public static Car GetByLicense(string plate) // מחזיר רכב לפי מספר רישוי
        {
            if (plate == null) plate = ""; // אם אין ערך בלוחית קובע מחרוזת ריקה
            string lic = OnlyDigits(plate); // מחלץ רק ספרות מתוך הלוחית
            if (lic == "") return null; // אם אין ספרות מחזיר null

            Car fromDb = CarDAL.GetByLicense(lic); // מנסה להביא את הרכב מהמסד
            if (fromDb != null) return fromDb; // אם נמצא מחזיר אותו

            DataRow dr = CarApiHelper.GetCarFromApi(lic); // מנסה להביא את הרכב מה־API
            if (dr == null) return null; // אם לא חזר כלום מחזיר null

            Car car = FromApiRow(dr); // ממיר את שורת הנתונים לרכב
            car.MisparRechev = lic; // שומר את מספר הרישוי
            car.DateFetched = DateTime.Now; // שומר את מועד השליפה

            CarDAL.Save(car); // שומר למסד הנתונים

            Car saved = CarDAL.GetByLicense(lic); // בודק אם נשמר בהצלחה
            if (saved != null) return saved; // אם כן מחזיר אותו
            return car; // אחרת מחזיר את הרכב שיצרנו
        }

        public static Car RefreshFromApi(string plate) // מרענן נתוני רכב לפי לוחית
        {
            if (plate == null) plate = ""; // אם אין ערך מחזיר ריק
            string lic = OnlyDigits(plate); // מוציא את הספרות מתוך לוחית
            if (lic == "") return null; // אם אין תוצאה מחזיר null

            DataRow dr = CarApiHelper.GetCarFromApi(lic); // שולף מה־API
            if (dr == null) return null; // אם אין נתונים מחזיר null

            Car car = FromApiRow(dr); // ממיר לשורת רכב
            car.MisparRechev = lic; // קובע מספר רישוי
            car.DateFetched = DateTime.Now; // מעדכן תאריך שליפה

            CarDAL.Save(car); // שומר למסד
            Car saved = CarDAL.GetByLicense(lic); // מוודא ששמר
            if (saved != null) return saved; // אם כן מחזיר אותו
            return car; // אחרת מחזיר את מה שיצרנו
        }
    }
}
