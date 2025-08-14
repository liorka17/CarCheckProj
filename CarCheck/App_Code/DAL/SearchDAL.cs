using System;
using System.Collections.Generic;
using System.Data;
using DATA;
using BLL;

namespace DAL
{
    public class SearchDAL
    {
        // עוזרים
        private static string S(string s)
        {
            if (s == null) s = "";
            return s.Replace("'", "''");
        }

        private static int ToInt(object o)
        {
            int n;
            if (int.TryParse((o + "").Trim(), out n)) return n;
            return 0;
        }

        private static bool HasColumn(DataTable dt, string col)
        {
            return dt.Columns.Contains(col);
        }

        private static SearchLog RowToLog(DataRow r, DataTable owner)
        {
            SearchLog s = new SearchLog();
            s.Id = ToInt(r["Id"]);
            s.UserId = ToInt(r["UserId"]);
            s.MisparRechev = r["MisparRechev"] + "";

            if (HasColumn(owner, "CarId"))
                s.CarId = ToInt(r["CarId"]);
            else
                s.CarId = 0;

            if (HasColumn(owner, "CreatedAt"))
            {
                DateTime d;
                if (DateTime.TryParse(r["CreatedAt"] + "", out d)) s.CreatedAt = d;
            }

            return s;
        }

        // ===== קריאות =====

        public static SearchLog GetById(int id)
        {
            DbContext db = new DbContext();
            DataTable dt = db.Execute("SELECT * FROM T_Searches WHERE Id=" + id);
            db.Close();
            if (dt.Rows.Count == 0) return null;
            return RowToLog(dt.Rows[0], dt);
        }

        public static List<SearchLog> GetByUser(int userId)
        {
            DbContext db = new DbContext();
            DataTable dt = db.Execute("SELECT * FROM T_Searches WHERE UserId=" + userId + " ORDER BY CreatedAt DESC");
            db.Close();

            List<SearchLog> list = new List<SearchLog>();
            for (int i = 0; i < dt.Rows.Count; i++) list.Add(RowToLog(dt.Rows[i], dt));
            return list;
        }

        public static List<SearchLog> GetAll()
        {
            DbContext db = new DbContext();
            DataTable dt = db.Execute("SELECT * FROM T_Searches ORDER BY CreatedAt DESC");
            db.Close();

            List<SearchLog> list = new List<SearchLog>();
            for (int i = 0; i < dt.Rows.Count; i++) list.Add(RowToLog(dt.Rows[i], dt));
            return list;
        }

        public static List<SearchLog> GetByUserRange(int userId, DateTime from, DateTime to)
        {
            string fromStr = from.ToString("yyyy-MM-dd");
            string toStr = to.ToString("yyyy-MM-dd 23:59:59");

            DbContext db = new DbContext();
            string sql = "SELECT * FROM T_Searches WHERE UserId=" + userId +
                         " AND CreatedAt BETWEEN '" + fromStr + "' AND '" + toStr + "'" +
                         " ORDER BY CreatedAt DESC";
            DataTable dt = db.Execute(sql);
            db.Close();

            List<SearchLog> list = new List<SearchLog>();
            for (int i = 0; i < dt.Rows.Count; i++) list.Add(RowToLog(dt.Rows[i], dt));
            return list;
        }

        public static List<SearchLog> GetAllRange(DateTime from, DateTime to)
        {
            string fromStr = from.ToString("yyyy-MM-dd");
            string toStr = to.ToString("yyyy-MM-dd 23:59:59");

            DbContext db = new DbContext();
            string sql = "SELECT * FROM T_Searches WHERE CreatedAt BETWEEN '" + fromStr + "' AND '" + toStr + "'" +
                         " ORDER BY CreatedAt DESC";
            DataTable dt = db.Execute(sql);
            db.Close();

            List<SearchLog> list = new List<SearchLog>();
            for (int i = 0; i < dt.Rows.Count; i++) list.Add(RowToLog(dt.Rows[i], dt));
            return list;
        }

        // ===== שמירה/מחיקה =====

        public static int Save(SearchLog s)
        {
            DbContext db = new DbContext();
            string sql;

            if (s.Id <= 0)
            {
                // Insert
                sql = "INSERT INTO T_Searches (UserId, MisparRechev, CarId, CreatedAt) VALUES (" +
                      s.UserId + ", N'" + S(s.MisparRechev) + "', " +
                      (s.CarId > 0 ? s.CarId.ToString() : "NULL") + ", GETDATE())";
            }
            else
            {
                // Update
                sql = "UPDATE T_Searches SET " +
                      "UserId=" + s.UserId + ", " +
                      "MisparRechev=N'" + S(s.MisparRechev) + "', " +
                      "CarId=" + (s.CarId > 0 ? s.CarId.ToString() : "NULL") +
                      " WHERE Id=" + s.Id;
            }

            int rows = db.ExecuteNonQuery(sql);

            if (s.Id <= 0 && rows > 0)
            {
                s.Id = db.ExecuteScalar("SELECT MAX(Id) FROM T_Searches");
            }

            db.Close();
            return rows;
        }

        public static int DeleteById(int id)
        {
            DbContext db = new DbContext();
            int rows = db.ExecuteNonQuery("DELETE FROM T_Searches WHERE Id=" + id);
            db.Close();
            return rows;
        }

        // לשימוש מהעמוד – קצר
        public static int SaveSearch(int userId, string plate, int carId)
        {
            SearchLog s = new SearchLog();
            s.Id = 0;
            s.UserId = userId;
            s.MisparRechev = plate;
            s.CarId = carId;
            return Save(s);
        }
    }
}
