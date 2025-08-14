using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLL;

namespace CarCheck.AdminManage // מרחב שמות עבור ניהול המערכת
{
    public partial class UserList : Page // עמוד ASPX שמציג את רשימת המשתמשים
    {
        protected void Page_Load(object sender, EventArgs e) // אירוע טעינת הדף
        {
            if (!IsPostBack) // מתבצע רק בטעינה הראשונה (ולא בלחיצה על כפתור למשל)
            {
                BindUsers(); // טוען את רשימת המשתמשים ומציג אותה
            }
        }

        private void BindUsers() // פעולה שקושרת את רשימת המשתמשים ל Repeater
        {
            List<Users> list = Users.GetAll(); // מקבל את כל המשתמשים מה־BLL
            RptUsers.DataSource = list; // מגדיר את מקור הנתונים ל Repeater
            RptUsers.DataBind(); // קושר את הנתונים בפועל – מציג אותם בדף
        }

        protected void RptUsers_ItemCommand(object source, RepeaterCommandEventArgs e) // מתבצע כאשר נלחץ כפתור בתוך ה  Repeater
        {
            if (e.CommandName == "del") // בודק אם הפקודה שנלחצה היא מחיקה
            {
                int id; // מזהה המשתמש למחיקה
                if (int.TryParse(e.CommandArgument + "", out id)) // מוודא שהמזהה תקף 
                {
                    Users.DeleteById(id); // מוחק את המשתמש מהמסד לפי מזהה
                    BindUsers(); // מרענן את רשימת המשתמשים לאחר המחיקה
                }
            }
        }
    }
}