using System;
using System.Collections.Generic;
using System.Data;
using DATA;
using BLL;

namespace DAL
{
    public class CarDAL
    {
        // ---- helpers פשוטים ----
        private static string S(string s) { return (s ?? "").Replace("'", "''"); }
        private static string N(string s) { return s == null || s.Trim() == "" ? "NULL" : "N'" + S(s) + "'"; }
        private static string I(string s)
        {
            int n; return int.TryParse((s ?? "").Trim(), out n) ? n.ToString() : "NULL";
        }
        private static string D(object o)
        {
            if (o == null) return "NULL";
            DateTime dt;
            if (o is DateTime) dt = (DateTime)o;
            else if (!DateTime.TryParse(o + "", out dt)) return "NULL";
            return "N'" + dt.ToString("yyyy-MM-dd") + "'";
        }

        private static int ToInt(object o)
        {
            int n; return int.TryParse((o + "").Trim(), out n) ? n : 0;
        }
        private static DateTime? ToDate(object o)
        {
            DateTime dt; return DateTime.TryParse((o + "").Trim(), out dt) ? (DateTime?)dt : null;
        }

        private static Car RowToCar(DataRow r)
        {
            var c = new Car();
            c.Id = ToInt(r["Id"]);
            c.MisparRechev = r["MisparRechev"] + "";
            c.TozeretNm = r["TozeretNm"] + "";
            c.DegemNm = r["DegemNm"] + "";
            c.ShnatYitzur = ToInt(r["ShnatYitzur"]);     // ← תיקון שם
            c.TzevaRechev = r["TzevaRechev"] + "";
            c.TokefDt = ToDate(r["TokefDt"]);        // ← תאריך אמיתי
            c.ZehutBaaleiRechev = r["ZehutBaaleiRechev"] + "";
            c.SugatRechev = r["SugatRechev"] + "";
            c.MivchanAcharon = ToDate(r["MivchanAcharon"]); // ← תאריך אמיתי
            c.NephachManoa = r["NephachManoa"] + "";
            c.SugDelekNm = r["SugDelekNm"] + "";
            c.Misgeret = r["Misgeret"] + "";
            c.ZehYetzer = r["ZehYetzer"] + "";
            return c;
        }

        public static Car GetById(int id)
        {
            var db = new DbContext();
            var dt = db.Execute("SELECT * FROM T_Cars WHERE Id=" + id);
            db.Close();
            if (dt.Rows.Count == 0) return null;
            return RowToCar(dt.Rows[0]);
        }

        public static Car GetByLicense(string plate)
        {
            var db = new DbContext();
            var dt = db.Execute("SELECT * FROM T_Cars WHERE MisparRechev=N'" + S(plate) + "'");
            db.Close();
            if (dt.Rows.Count == 0) return null;
            return RowToCar(dt.Rows[0]);
        }

        public static List<Car> GetAll()
        {
            var db = new DbContext();
            var dt = db.Execute("SELECT * FROM T_Cars ORDER BY Id DESC");
            db.Close();

            var list = new List<Car>();
            for (int i = 0; i < dt.Rows.Count; i++) list.Add(RowToCar(dt.Rows[i]));
            return list;
        }

        public static int Save(Car c)
        {
            var db = new DbContext();
            string sql;

            if (c.Id <= 0)
            {
                sql = "INSERT INTO T_Cars (MisparRechev,TozeretNm,DegemNm,ShnatYitzur,TzevaRechev,TokefDt," +
                      "ZehutBaaleiRechev,SugatRechev,MivchanAcharon,NephachManoa,SugDelekNm,Misgeret,ZehYetzer,DateFetched) VALUES (" +
                      N(c.MisparRechev) + "," +
                      N(c.TozeretNm) + "," +
                      N(c.DegemNm) + "," +
                      I(c.ShnatYitzur + "") + "," +
                      N(c.TzevaRechev) + "," +
                      D(c.TokefDt) + "," +
                      N(c.ZehutBaaleiRechev) + "," +
                      N(c.SugatRechev) + "," +
                      D(c.MivchanAcharon) + "," +
                      N(c.NephachManoa) + "," +
                      N(c.SugDelekNm) + "," +
                      N(c.Misgeret) + "," +
                      N(c.ZehYetzer) + ",GETDATE())";
            }
            else
            {
                sql = "UPDATE T_Cars SET " +
                      "MisparRechev=" + N(c.MisparRechev) + "," +
                      "TozeretNm=" + N(c.TozeretNm) + "," +
                      "DegemNm=" + N(c.DegemNm) + "," +
                      "ShnatYitzur=" + I(c.ShnatYitzur + "") + "," +
                      "TzevaRechev=" + N(c.TzevaRechev) + "," +
                      "TokefDt=" + D(c.TokefDt) + "," +
                      "ZehutBaaleiRechev=" + N(c.ZehutBaaleiRechev) + "," +
                      "SugatRechev=" + N(c.SugatRechev) + "," +
                      "MivchanAcharon=" + D(c.MivchanAcharon) + "," +
                      "NephachManoa=" + N(c.NephachManoa) + "," +
                      "SugDelekNm=" + N(c.SugDelekNm) + "," +
                      "Misgeret=" + N(c.Misgeret) + "," +
                      "ZehYetzer=" + N(c.ZehYetzer) + " " +
                      "WHERE Id=" + c.Id;
            }

            int rows = db.ExecuteNonQuery(sql);
            if (c.Id <= 0 && rows > 0)
                c.Id = db.ExecuteScalar("SELECT Id FROM T_Cars WHERE MisparRechev=N'" + S(c.MisparRechev) + "'");
            db.Close();
            return rows;
        }

        public static int DeleteById(int id)
        {
            var db = new DbContext();
            int rows = db.ExecuteNonQuery("DELETE FROM T_Cars WHERE Id=" + id);
            db.Close();
            return rows;
        }

        public static int GetIdByPlate(string plate)
        {
            var db = new DbContext();
            int id = db.ExecuteScalar("SELECT Id FROM T_Cars WHERE MisparRechev=N'" + S(plate) + "'");
            db.Close();
            return id; // -1 אם לא קיים
        }

        // Upsert מתוך DataRow שמגיע מה-API
        public static int UpsertFromApiRow(DataRow dr)
        {
            if (dr == null) return 0;

            string plate = dr["MisparRechev"] + "";
            if (plate.Trim() == "") return 0;

            int existId = GetIdByPlate(plate);

            var c = new Car();
            c.Id = existId > 0 ? existId : 0;
            c.MisparRechev = plate;
            c.TozeretNm = dr["TozeretNm"] + "";
            c.DegemNm = dr["DegemNm"] + "";
            c.ShnatYitzur = ToInt(dr["ShnatYitzur"]);
            c.TzevaRechev = dr["TzevaRechev"] + "";
            c.TokefDt = ToDate(dr["TokefDt"]);
            c.ZehutBaaleiRechev = dr["ZehutBaaleiRechev"] + "";
            c.SugatRechev = dr["SugatRechev"] + "";
            c.MivchanAcharon = ToDate(dr["MivchanAcharon"]);
            c.NephachManoa = dr["NephachManoa"] + "";
            c.SugDelekNm = dr["SugDelekNm"] + "";
            c.Misgeret = dr["Misgeret"] + "";
            c.ZehYetzer = dr["ZehYetzer"] + "";

            Save(c);
            return c.Id;
        }
    }
}
