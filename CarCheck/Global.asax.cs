using System;
using System.Web;
using System.Web.UI;
using BLL;

namespace CarCheck
{
    public class Global : HttpApplication // מחלקה שמטפלת באירועים גלובליים של האפליקציה
    {
        protected void Application_Start(object sender, EventArgs e) // מופעל בעת הפעלת האפליקציה
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12; // מוודא שהחיבור החיצוני מאובטח בפרוטוקול TLS 1.2

            try
            {
                var users = Users.GetAll(); // שולף את רשימת המשתמשים דרך ה־BLL
                Application["Users"] = users; // שומר את הרשימה באובייקט Application לזיכרון גלובלי
            }
            catch
            {
                Application["Users"] = null; // אם נכשל, שומר null במקום רשימת משתמשים
            }

            var jquery = new ScriptResourceDefinition(); // יצירת אובייקט שמגדיר את נתיבי הקובץ של jQuery
            jquery.Path = "~/AdminManage/js/jquery.min.js"; // הנתיב המקומי לגרסה המינימלית של jQuery
            jquery.DebugPath = "~/AdminManage/js/jquery.min.js"; // אותו נתיב גם למצב Debug
            jquery.CdnPath = "https://code.jquery.com/jquery-3.6.0.min.js"; // נתיב לגרסת CDN של jQuery
            jquery.CdnDebugPath = "https://code.jquery.com/jquery-3.6.0.js"; // נתיב לגרסת Debug ב-CDN
            jquery.CdnSupportsSecureConnection = true; // מציין שהתמיכה ב-CDN היא בחיבור מאובטח
            jquery.LoadSuccessExpression = "window.jQuery"; // ביטוי שבודק אם jQuery נטען בהצלחה

            var existing = ScriptManager.ScriptResourceMapping.GetDefinition("jquery"); // בדיקה אם כבר קיימת הגדרה ל-jQuery
            if (existing != null)
            {
                ScriptManager.ScriptResourceMapping.RemoveDefinition("jquery"); // אם קיימת הגדרה – מסיר אותה קודם
            }

            ScriptManager.ScriptResourceMapping.AddDefinition("jquery", jquery); // מוסיף את ההגדרה החדשה של jQuery
        }

        protected void Session_Start(object sender, EventArgs e) // מופעל כש-session חדש נוצר
        {
        }

        protected void Application_BeginRequest(object sender, EventArgs e) // מופעל בתחילת כל בקשה
        {
        }

        protected void Application_AuthenticateRequest(object sender, EventArgs e) // מופעל בעת שלב האימות של הבקשה
        {
        }

        protected void Application_Error(object sender, EventArgs e) // מופעל כאשר מתרחשת שגיאה גלובלית באתר
        {
        }

        protected void Session_End(object sender, EventArgs e) // מופעל כאשר session מסתיים
        {
        }

        protected void Application_End(object sender, EventArgs e) // מופעל כאשר האפליקציה נסגרת
        {
        }
    }
}
