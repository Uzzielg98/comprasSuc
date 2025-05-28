using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.App_Code
{
    public class ApiClient
    {
        public static Respuesta Request(string API, string CONTROLLER, string METODO, string[] URL_PARAM, string JSON_BODY, string METHOD)
        {
            Respuesta res = new Respuesta();

            try
            {
                string URL = string.Format("{0}/{1}/{2}", API, CONTROLLER, METODO);

                if (URL_PARAM != null)
                {
                    for (int i = 0; i < URL_PARAM.Length; i++)
                    {
                        URL = URL + "/" + URL_PARAM[i];
                    }
                }

                var request = (HttpWebRequest)WebRequest.Create(URL);
                request.Method = METHOD;
                request.ContentType = "application/json";
                request.Accept = "application/json";

                if (JSON_BODY != null)
                {
                    using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                    {
                        streamWriter.Write(JSON_BODY);
                        streamWriter.Flush();
                        streamWriter.Close();
                    }
                }

                using (WebResponse response = request.GetResponse())
                {
                    using (Stream strReader = response.GetResponseStream())
                    {
                        if (strReader == null)
                        {
                            res.estatus = Estatus.Error;
                            res.mensaje = "Error al consumir API";
                        }
                        else
                        {
                            using (StreamReader objReader = new StreamReader(strReader))
                            {
                                string responseBody = objReader.ReadToEnd();
                                res = JsonConvert.DeserializeObject<Respuesta>(responseBody);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                res.estatus = Estatus.Error;
                res.mensaje = ex.Message;
            }

            return res;
        }

        public class METHOD
        {
            public static string POST = "POST";
            public static string GET = "GET";
            public static string PATCH = "PATCH";
            public static string PUT = "PUT";
        }

    }

}
