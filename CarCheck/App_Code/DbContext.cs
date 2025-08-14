using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace DATA
{
    public class DbContext
    {
        public string Connstr { get; set; } // מכילה את מחרוזת החיבור

        public SqlConnection Conn { get; set; } // מכילה את החיבור למסד הנתונים

        public DbContext()
        {
            string ConnStr = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\USERS\\LIORK.EDEN-TELECOM\\DOCUMENTS\\CARCHECK.MDF;Integrated Security=True;Connect Timeout=30"; // מחרוזת התחברות
            Conn = new SqlConnection(ConnStr); // יצירת אובייקט חיבור עם המחרוזת
            Conn.Open(); // פתיחת החיבור למסד הנתונים
        }

        public void Close() // פעולה לסגירת החיבור
        {
            Conn.Close(); // סגירת החיבור למסד הנתונים
        }

        public int ExecuteNonQuery(string sql) // פעולה להרצת שאילתא שלא מחזירה תוצאה (כמו INSERT או DELETE)
        {
            SqlCommand Cmd = new SqlCommand(sql, Conn); // יצירת פקודת SQL עם החיבור
            return Cmd.ExecuteNonQuery(); // ביצוע הפקודה והחזרת מספר שורות שהושפעו
        }

        public DataTable Execute(string sql) // פעולה להרצת שאילתא שמחזירה תוצאה בטבלת נתונים
        {
            SqlCommand Cmd = new SqlCommand(sql, Conn); // יצירת פקודה עם משפט SQL
            SqlDataAdapter Da = new SqlDataAdapter(Cmd); // יצירת דאטה אדפטר עם הפקודה
            DataTable Dt = new DataTable(); // יצירת אובייקט טבלה לאחסון התוצאות
            Da.SelectCommand = Cmd; // הגדרת הפקודה שתשלוף את הנתונים
            Da.Fill(Dt); // מילוי הטבלה בתוצאות מהמסד
            return Dt; // החזרת הטבלה
        }

        public int ExecuteScalar(string sql) // פעולה להרצת שאילתא שמחזירה ערך בודד (כמו COUNT או MAX)
        {
            SqlCommand Cmd = new SqlCommand(sql, Conn); // יצירת פקודת SQL
            object val = Cmd.ExecuteScalar(); // ביצוע הפקודה והחזרת ערך בודד

            if (val == null || val == DBNull.Value) // אם אין ערך או שהערך ריק
                return -1; // מחזיר ערך -1 כסימן לשגיאה או חוסר תוצאה

            return Convert.ToInt32(val); // המרה והחזרה של הערך כמספר שלם
        }
    }
}
