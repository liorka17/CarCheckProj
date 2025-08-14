using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;
using BLL;
using DATA;

namespace CarCheckApi.Controllers
{
    public class SearchesController : ApiController // בקר שמטפל בלוגים של חיפושי רכבים
    {
        public IHttpActionResult Get(int? userId = null) // פעולה שמחזירה את כל הלוגים או לפי מזהה משתמש
        {
            if (userId.HasValue) // אם התקבל userId בבקשה
                return Ok(SearchLog.GetByUser(userId.Value)); // מחזיר את החיפושים של המשתמש הזה

            return Ok(SearchLog.GetAll()); // אחרת מחזיר את כל הלוגים
        }

        public SearchLog Get(int id) // פעולה שמחזירה חיפוש בודד לפי מזהה
        {
            return SearchLog.GetById(id); // שולפת את הלוג לפי מזהה
        }

        public object Post([FromBody] SearchRequest value) // פעולה שמבצעת חיפוש חדש ושומרת לוג
        {
            if (value == null || string.IsNullOrWhiteSpace(value.Plate)) // אם הבקשה ריקה או לוחית רישוי ריקה
                return new { found = false, car = (object)null }; // מחזיר שלא נמצא כלום

            string ip = ""; string ua = ""; // משתנים לשמירת IP וUserAgent
            if (HttpContext.Current != null && HttpContext.Current.Request != null) // בדיקה שהבקשה הגיעה מWeb
            {
                ip = HttpContext.Current.Request.UserHostAddress ?? ""; // קבלת כתובת IP
                ua = HttpContext.Current.Request.UserAgent ?? ""; // קבלת סוג הדפדפן
            }

            Car car = SearchManager.SearchCarAndLog(value.UserId, value.Plate, ip, ua); // חיפוש רכב לפי לוחית ושמירת לוג
            bool found = (car != null); // בדיקה אם הרכב נמצא
            return new { found = found, car = car }; // מחזיר תשובה עם השדה found והרכב אם נמצא
        }

        public int Delete(int id) // מחיקת לוג חיפוש לפי מזהה
        {
            return SearchLog.DeleteById(id); // מחיקת הרשומה מהמסד
        }

        public class SearchRequest // מחלקת עזר שמייצגת בקשת חיפוש
        {
            public int UserId { get; set; } // מזהה המשתמש שביצע את החיפוש
            public string Plate { get; set; } // לוחית הרישוי שחיפשו
        }
    }
}
