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
    public class UsersController : ApiController 
    {
        public IEnumerable<Users> Get() // פעולה שמחזירה את כל המשתמשים (GET ללא פרמטר)
        {
            return Users.GetAll(); // מביאה את כל המשתמשים דרך ה־BLL
        }

        public Users Get(int id) // פעולה שמחזירה משתמש לפי מזהה (GET עם פרמטר)
        {
            return Users.GetById(id); // מחזירה את המשתמש עם המזהה המבוקש
        }

        public Users Post([FromBody] Users value) // פעולה ליצירת משתמש חדש (POST)
        {
            if (value == null) return null; // אם המידע שהתקבל ריק – מחזיר null
            value.Id = 0;   // מאפס את המזהה כדי לוודא שמדובר ביצירה חדשה
            value.Save(); // שומר את המשתמש במסד (ב־Insert)
            return value; // מחזיר את המשתמש שנשמר
        }

        public Users Put(int id, [FromBody] Users value) // פעולה לעדכון משתמש קיים (PUT)
        {
            if (value == null) return null; // אם המידע שהתקבל ריק – מחזיר null
            value.Id = id;  // מוודא שהמזהה תואם למזהה הנתון ב־URL
            value.Save(); // שומר את השינויים במסד (ב־Update)
            return value; // מחזיר את המשתמש לאחר העדכון
        }

        public int Delete(int id) // פעולה למחיקת משתמש לפי מזהה (DELETE)
        {
            return Users.DeleteById(id); // מוחק את המשתמש מהמסד ומחזיר את מספר השורות שנמחקו
        }
    }
}