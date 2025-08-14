using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;

namespace CarCheckApi
{
    public static class WebApiConfig // מחלקה סטטית להגדרות Web API
    {
        public static void Register(HttpConfiguration config) // פונקציה שמריצה את הגדרות הנתיבים
        {
            config.MapHttpAttributeRoutes(); // הפעלה של Routing מבוסס Attribute

            config.Routes.MapHttpRoute( // יצירת נתיב ברירת מחדל
                name: "DefaultApi", // שם הנתיב
                routeTemplate: "api/{controller}/{id}", // תבנית הנתיב עם פרמטר מזהה אופציונלי
                defaults: new { id = RouteParameter.Optional } // הגדרה ש-id אינו חובה בכתובת
            );
        }
    }
}
