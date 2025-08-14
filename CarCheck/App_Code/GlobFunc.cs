//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Text;
//using System.Threading.Tasks;
//using System.Web;
//using System.Web.Script.Serialization;

//namespace CarCheck
//{
//    public class GlobFunc
//    {
//        public static string GetRndStr(int length)
//        {
//            string st = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
//            string RetVal = "";
//            Random rnd = new Random();
//            for (int i = 0; i < length; i++)
//            {
//                int index = rnd.Next(st.Length);
//                RetVal += st[index];
//            }
//            return RetVal;
//        }

//    }
//}