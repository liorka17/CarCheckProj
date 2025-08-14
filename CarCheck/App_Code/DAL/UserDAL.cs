using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using BLL;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls.WebParts;
using DATA;

namespace DAL
{
    public class UserDAL
    {
        private static string S(string s)
        {
            if (s == null) return "";
            return s.Replace("'", "''"); // הגנה פשוטה על גרש
        }

        public static bool EmailExists(string email)
        {
            DbContext db = new DbContext();
            string sql = "SELECT COUNT(*) FROM T_Users WHERE Email=N'" + S(email) + "'";
            object o = db.ExecuteScalar(sql);
            db.Close();
            int n = 0; int.TryParse(o + "", out n);
            return n > 0;
        }

        public static bool UsernameExists(string username)
        {
            DbContext db = new DbContext();
            string sql = "SELECT COUNT(*) FROM T_Users WHERE Username=N'" + S(username) + "'";
            object o = db.ExecuteScalar(sql);
            db.Close();
            int n = 0; int.TryParse(o + "", out n);
            return n > 0;
        }



        public static Users GetById(int id)
        {
            DbContext db = new DbContext();
            string sql = "SELECT * FROM T_Users WHERE Id=" + id;
            DataTable dt = db.Execute(sql);

            Users u = null;
            if (dt.Rows.Count == 1)
            {
                DataRow r = dt.Rows[0];
                u = new Users();
                u.Id = int.Parse(r["Id"] + "");
                u.Username = r["Username"] + "";
                u.PasswordHash = r["PasswordHash"] + "";
                u.FullName = r["FullName"] + "";
                u.Email = r["Email"] + "";
                u.PhoneNumber = r["PhoneNumber"] + "";
                u.Role = r["Role"] + "";
            }
            db.Close();
            return u;
        }

        public static List<Users> GetAll()
        {
            DbContext db = new DbContext();
            string sql = "SELECT * FROM T_Users ORDER BY Id DESC";
            DataTable dt = db.Execute(sql);

            List<Users> list = new List<Users>();
            int i = 0;
            while (i < dt.Rows.Count)
            {
                DataRow r = dt.Rows[i];
                Users u = new Users();
                u.Id = int.Parse(r["Id"] + "");
                u.Username = r["Username"] + "";
                u.PasswordHash = r["PasswordHash"] + "";
                u.FullName = r["FullName"] + "";
                u.Email = r["Email"] + "";
                u.PhoneNumber = r["PhoneNumber"] + "";
                u.Role = r["Role"] + "";
                list.Add(u);
                i = i + 1;
            }
            db.Close();
            return list;
        }

        public static int Save(Users u)
        {
            DbContext db = new DbContext();
            string sql;

            if (u.Id <= 0)
            {
                sql = "INSERT INTO T_Users (Username, PasswordHash, FullName, Email, PhoneNumber, Role) " +
                      "VALUES (N'" + u.Username + "', N'" + u.PasswordHash + "', N'" + u.FullName + "', N'" + u.Email + "', N'" + u.PhoneNumber + "', N'" + u.Role + "')";
            }
            else
            {
                sql = "UPDATE T_Users SET " +
                      "Username=N'" + u.Username + "', " +
                      "PasswordHash=N'" + u.PasswordHash + "', " +
                      "FullName=N'" + u.FullName + "', " +
                      "Email=N'" + u.Email + "', " +
                      "PhoneNumber=N'" + u.PhoneNumber + "', " +
                      "Role=N'" + u.Role + "' " +
                      "WHERE Id=" + u.Id;
            }

            try
            {
                int rows = db.ExecuteNonQuery(sql);

                // אם זה Insert – נמשוך Id חדש לפי המייל
                if (u.Id <= 0)
                {
                    string sqlId = "SELECT MAX(Id) FROM T_Users WHERE Email=N'" + u.Email + "'";
                    object obj = db.ExecuteScalar(sqlId);
                    if (obj != null)
                    {
                        int newId;
                        bool ok = int.TryParse(obj + "", out newId);
                        if (ok && newId > 0) u.Id = newId;
                    }
                }

                db.Close();
                return rows;
            }
            catch (SqlException ex)
            {
                // 2627/2601 = הפרת ייחודיות (Email/Username)
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    db.Close();
                    return -100; // כפילות
                }
                db.Close();
                throw;
            }
        }

        public static Users CheckLogin(string email, string pass)
        {
            DbContext db = new DbContext();
            string sql = "SELECT * FROM T_Users WHERE Email=N'" + email + "' AND PasswordHash=N'" + pass + "'";
            DataTable dt = db.Execute(sql);

            Users u = null;
            if (dt.Rows.Count == 1)
            {
                DataRow r = dt.Rows[0];
                u = new Users();
                u.Id = int.Parse(r["Id"] + "");
                u.Username = r["Username"] + "";
                u.PasswordHash = r["PasswordHash"] + "";
                u.FullName = r["FullName"] + "";
                u.Email = r["Email"] + "";
                u.PhoneNumber = r["PhoneNumber"] + "";
                u.Role = r["Role"] + "";
            }
            db.Close();
            return u;
        }

        public static int DeleteById(int id)
        {
            DbContext db = new DbContext();
            string sql = "DELETE FROM T_Users WHERE Id=" + id;
            int rows = db.ExecuteNonQuery(sql);
            db.Close();
            return rows;
        }
    }
}