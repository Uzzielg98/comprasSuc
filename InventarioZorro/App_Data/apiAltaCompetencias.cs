using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza
{
    public class apiAltaCompetencias
    {
        public static RespuestaCompetencia api_altaCompetencia(string strRFC, string strRazon, string strNombre, string strSuc)
        {

            RespuestaCompetencia competenciaRespuesta = new RespuestaCompetencia();
            try
            {
                string apiLink = ConfigurationManager.AppSettings["APIUSUC"].ToString();
                string apiKey = ";;Q19m3gxwH1Lio9997sRQPOXTY:VxhI1Xnquk3S7-zpe?mYP";

                var url = apiLink + "altaCompetencia";
                var request = (HttpWebRequest)WebRequest.Create(url);

                RecepcionCompetencia compet = new RecepcionCompetencia
                {
                    NombreCompetencia = strNombre,
                    RazonSocialCompetencia = strRazon,
                    Tipo = "",
                    Formato = "",
                    Clave = "",
                    FechaRegistro = "",
                    Id_UsuarioRegistro = "",
                    Estatus = "",
                    RFC = strRFC,
                    Suc = strSuc,
                    strValidacion = apiKey
                };

                string jsonUser = JsonConvert.SerializeObject(compet);

                request.Method = "POST";
                request.ContentType = "application/json";
                request.Accept = "application/json";

                using (var streamWriter = new StreamWriter(request.GetRequestStream()))
                {
                    streamWriter.Write(jsonUser);
                    streamWriter.Flush();
                    streamWriter.Close();
                }

                try
                {
                    using (WebResponse response = request.GetResponse())
                    {
                        using (Stream strReader = response.GetResponseStream())
                        {
                            using (StreamReader objReader = new StreamReader(strReader))
                            {
                                string responseBody = objReader.ReadToEnd();
                                competenciaRespuesta = JsonConvert.DeserializeObject<RespuestaCompetencia>(responseBody);
                                return competenciaRespuesta;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    competenciaRespuesta.Estatus = "Error";
                    competenciaRespuesta.MensajeError = ex.Message;
                    return competenciaRespuesta;
                }
            }
            catch (Exception e)
            {
                competenciaRespuesta.Estatus = "Error";
                competenciaRespuesta.MensajeError = e.Message;
                return competenciaRespuesta;
            }
        }
    }
}
