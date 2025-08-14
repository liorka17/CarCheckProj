using BLL;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Script.Serialization;

namespace DAL
{
    public class CarApiHelper
    {
        public static DataRow GetCarFromApi(string plate)
        {
            try
            {
                string url = "https://data.gov.il/api/3/action/datastore_search";
                string resourceId = "053cea08-09bc-40ec-8f7a-156f0677aff3";
                string fullUrl = $"{url}?resource_id={resourceId}&filters={{\"mispar_rechev\":\"{plate}\"}}&limit=1";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(fullUrl);
                request.Method = "GET";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    string json = reader.ReadToEnd();
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    dynamic result = js.Deserialize<dynamic>(json);

                    if (result["success"] == true)
                    {
                        var recordsObj = result["result"]["records"];
                        if (recordsObj is object[] records && records.Length > 0)
                        {
                            var record = records[0] as Dictionary<string, object>;

                            DataTable dt = new DataTable();
                            dt.Columns.Add("MisparRechev");
                            dt.Columns.Add("TozeretNm");
                            dt.Columns.Add("DegemNm");
                            dt.Columns.Add("ShnatYitzur");
                            dt.Columns.Add("TzevaRechev");
                            dt.Columns.Add("TokefDt");
                            dt.Columns.Add("ZehutBaaleiRechev");
                            dt.Columns.Add("SugatRechev");
                            dt.Columns.Add("MivchanAcharon");
                            dt.Columns.Add("NephachManoa");
                            dt.Columns.Add("SugDelekNm");
                            dt.Columns.Add("Misgeret");
                            dt.Columns.Add("ZehYetzer");

                            DataRow dr = dt.NewRow();
                            dr["MisparRechev"] = record?.ContainsKey("mispar_rechev") == true ? record["mispar_rechev"] : "";
                            dr["TozeretNm"] = record?.ContainsKey("tozeret_nm") == true ? record["tozeret_nm"] : "";
                            dr["DegemNm"] = record?.ContainsKey("degem_nm") == true ? record["degem_nm"] : "";
                            dr["ShnatYitzur"] = record?.ContainsKey("shnat_yitzur") == true ? record["shnat_yitzur"] : "";
                            dr["TzevaRechev"] = record?.ContainsKey("tzeva_rechev") == true ? record["tzeva_rechev"] : "";
                            dr["TokefDt"] = record?.ContainsKey("tokef_dt") == true ? record["tokef_dt"] : "";
                            dr["ZehutBaaleiRechev"] = record?.ContainsKey("baalut") == true ? record["baalut"] : "";
                            dr["SugatRechev"] = record?.ContainsKey("sug_rechev") == true ? record["sug_rechev"] : "";
                            dr["MivchanAcharon"] = record?.ContainsKey("mivchan_acharon_dt") == true ? record["mivchan_acharon_dt"] : "";
                            dr["NephachManoa"] = record?.ContainsKey("nefah_manoa") == true ? record["nefah_manoa"] : "";
                            dr["SugDelekNm"] = record?.ContainsKey("sug_delek_nm") == true ? record["sug_delek_nm"] : "";
                            dr["Misgeret"] = record?.ContainsKey("misgeret") == true ? record["misgeret"] : "";
                            dr["ZehYetzer"] = record?.ContainsKey("zehut_yetzer") == true ? record["zehut_yetzer"] : "";

                            dt.Rows.Add(dr);
                            return dr;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // שגיאה בקריאה לAPI - לא נבצע כלום
            }

            return null;
        }
    }
}