using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using BLL;
using DATA;

namespace CarCheckApi.Controllers
{
    public class CarController : ApiController // בקר API שמטפל בפעולות על רכבים
    {
        public IHttpActionResult Get(string plate = null) // פעולה שמחזירה רכב לפי מספר רישוי (או את כל הרכבים)
        {
            if (!string.IsNullOrWhiteSpace(plate)) // אם המשתמש שלח מספר רישוי תקני
            {
                var car = CarManager.GetByLicense(plate); // שליפת רכב לפי מספר רישוי
                if (car == null) return NotFound(); // אם לא נמצא  מחזיר 404
                return Ok(car); // אם נמצא  מחזיר 200 עם האובייקט
            }

            List<Car> list = Car.GetAll(); // אם לא נשלח מספר רישוי  מחזיר את כל הרשימה
            return Ok(list); // מחזיר את הרשימה
        }

        public Car Get(int id) // פעולה שמחזירה רכב לפי מזהה מספרי
        {
            return Car.GetById(id); // מחזיר רכב עם id מתאים
        }

        public Car Post([FromBody] Car value) // יצירת רכב חדש (POST)
        {
            if (value == null) return null; // בדיקת null
            value.Id = 0;     // אפס את המזהה כדי שיישמר כרכב חדש
            value.Save();     // שמירת הרכב למסד
            return value;     // החזרת הרכב עם ה-id שנשמר
        }

        public Car Put(int id, [FromBody] Car value) // עדכון רכב קיים לפי ID (PUT)
        {
            if (value == null) return null; // בדיקת null
            value.Id = id;    // שים את ה-id המבוקש
            value.Save();     // שמירה (יעשה עדכון)
            return value;     // החזרת הרכב לאחר העדכון
        }

        public int Delete(int id) // מחיקת רכב לפי ID (DELETE)
        {
            return Car.DeleteById(id); // קריאה לפעולת מחיקה במסד
        }
    }
}
