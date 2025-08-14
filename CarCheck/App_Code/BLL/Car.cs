using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DAL;

namespace BLL // תחום השם של שכבת הלוגיקה העסקית
{
    public class Car // מחלקה המייצגת רכב
    {
        public int Id { get; set; } // מזהה ייחודי של הרכב במסד הנתונים
        public string MisparRechev { get; set; } // מספר רישוי של הרכב
        public string TozeretNm { get; set; } // שם היצרן של הרכב
        public string DegemNm { get; set; } // דגם הרכב
        public int? ShnatYitzur { get; set; } // שנת ייצור (יכול להיות null)
        public string TzevaRechev { get; set; } // צבע הרכב
        public DateTime? TokefDt { get; set; } // תוקף רישיון הרכב (תאריך, יכול להיות null)
        public string ZehutBaaleiRechev { get; set; } // ת"ז של בעל הרכב
        public string SugatRechev { get; set; } // סוג הרכב (משאית, פרטי, וכו')
        public DateTime? MivchanAcharon { get; set; } // מועד הטסט האחרון (יכול להיות null)
        public string NephachManoa { get; set; } // נפח מנוע
        public string SugDelekNm { get; set; } // סוג דלק (בנזין, דיזל וכו')
        public string Misgeret { get; set; } // מספר שלדה
        public string ZehYetzer { get; set; } // מזהה היצרן
        public DateTime? DateFetched { get; set; } // תאריך בו נמשכו הנתונים מה-API או מאגר

        // עטיפות ל-DAL (Data Access Layer)
        public static Car GetById(int id) { return CarDAL.GetById(id); } // מחזיר רכב לפי מזהה
        public static Car GetByLicense(string license) { return CarDAL.GetByLicense(license); } // מחזיר רכב לפי מספר רישוי
        public static List<Car> GetAll() { return CarDAL.GetAll(); } // מחזיר את כל כלי הרכב במסד
        public int Save() { return CarDAL.Save(this); } // שומר את האובייקט למסד הנתונים
        public static int DeleteById(int id) { return CarDAL.DeleteById(id); } // מוחק רכב לפי מזהה
    }
}
