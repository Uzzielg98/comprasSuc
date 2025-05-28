using ComprasPlaza.App_Code;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Runtime.CompilerServices;

class connectService
{

    public Boolean conectado()
    {
        Boolean resultado = false;

        SqlConnection connection = new SqlConnection(GetConnectionString());
        try
        {
            connection.Open();
            resultado = true;
        }
        catch (SqlException)
        {
            resultado = false;
        }
        catch (Exception)
        {
            resultado = false;
        }
        finally
        {

            if (connection.State == ConnectionState.Open)
                connection.Close();

        }

        return resultado;
    }

    public DataSet fillConsultaSQL(String comando, String nombreTabla, SqlParameter[] parametros)
    {

        DataSet resultado = new DataSet();

        SqlConnection connection = null;
        connection = new SqlConnection(GetConnectionString());

        SqlCommand command = new SqlCommand(comando);
        command.CommandText = comando;
        command.CommandType = CommandType.Text;
        command.Connection = connection;
        command.CommandTimeout = 0;

        command.Parameters.AddRange(parametros);

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        if ((nombreTabla == null) | (nombreTabla == string.Empty))
        {
            try
            {
                adapter.Fill(resultado);
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                DataTable table = new DataTable();
                DataColumn column = new DataColumn("Resultado");
                column.DataType = Type.GetType("System.String");
                table.Columns.Add(column);
                resultado.Tables.Add(table);
                resultado.ExtendedProperties["dsError"] = exception.Message.ToString();
            }
        }
        else
        {
            try
            {
                adapter.Fill(resultado, nombreTabla);
            }
            catch (Exception exception3)
            {

                Exception exception2 = exception3;
                DataTable table2 = new DataTable();
                DataColumn column2 = new DataColumn("Resultado");
                column2.DataType = Type.GetType("System.String");
                table2.Columns.Add(column2);
                resultado.Tables.Add(table2);
                resultado.ExtendedProperties["dsError"] = exception2.Message.ToString();

            }
        }

        if (connection != null)
        {
            connection.Close();
        }

        return resultado;
    }

    public static DataSet fillConsultaSQL_(String comando, String nombreTabla, SqlParameter[] parametros)
    {

        DataSet resultado = new DataSet();

        SqlConnection connection = null;
        connection = new SqlConnection(GetConnectionString_());

        SqlCommand command = new SqlCommand(comando);
        command.CommandText = comando;
        command.CommandType = CommandType.Text;
        command.Connection = connection;
        command.CommandTimeout = 0;

        command.Parameters.AddRange(parametros);

        SqlDataAdapter adapter = new SqlDataAdapter(command);
        if ((nombreTabla == null) | (nombreTabla == string.Empty))
        {
            try
            {
                adapter.Fill(resultado);
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                DataTable table = new DataTable();
                DataColumn column = new DataColumn("Resultado");
                column.DataType = Type.GetType("System.String");
                table.Columns.Add(column);
                resultado.Tables.Add(table);
                resultado.ExtendedProperties["dsError"] = exception.Message.ToString();
            }
        }
        else
        {
            try
            {
                adapter.Fill(resultado, nombreTabla);
            }
            catch (Exception exception3)
            {

                Exception exception2 = exception3;
                DataTable table2 = new DataTable();
                DataColumn column2 = new DataColumn("Resultado");
                column2.DataType = Type.GetType("System.String");
                table2.Columns.Add(column2);
                resultado.Tables.Add(table2);
                resultado.ExtendedProperties["dsError"] = exception2.Message.ToString();

            }
        }

        if (connection != null)
        {
            connection.Close();
        }

        return resultado;
    }

    public Object ejecutaConsultaEscalar(String comando, SqlParameter[] parametros)
    {
        Object resultado = null;
        SqlConnection connection = null;
        connection = new SqlConnection(GetConnectionString());

        SqlCommand command = new SqlCommand();
        command.CommandText = comando;
        command.Connection = connection;
        command.CommandType = CommandType.Text;
        command.CommandTimeout = 0;

        command.Parameters.AddRange(parametros);

        try
        {
            connection.Open();
            resultado = RuntimeHelpers.GetObjectValue(command.ExecuteScalar());
        }
        finally
        {
            if (connection != null)
                connection.Close();
        }
        return resultado;
    }

    public int ejecutaConsulta(String comando, SqlParameter[] parametros)
    {
        int resultado = 0;

        SqlConnection connection = new SqlConnection(GetConnectionString());
        SqlCommand command = new SqlCommand(comando);
        command.CommandText = comando;
        command.CommandType = CommandType.Text;
        command.Connection = connection;
        command.CommandTimeout = 0;

        command.Parameters.AddRange(parametros);

        try
        {
            connection.Open();
            resultado = command.ExecuteNonQuery();
        }
        catch (Exception exception1)
        {

            Exception exception = exception1;
            resultado = -1000;

        }
        finally
        {
            if (connection != null)
            {
                connection.Close();
            }
        }



        return resultado;

    }

    public int ejecutaStored(String storedNombre, SqlParameter[] parametros)
    {
        int resultado = 0;

        SqlConnection connection = new SqlConnection(GetConnectionString());
        SqlCommand command = new SqlCommand(storedNombre);
        //command.CommandText = comando;
        command.CommandType = CommandType.StoredProcedure;
        command.Connection = connection;
        command.CommandTimeout = 0;

        command.Parameters.AddRange(parametros);

        try
        {
            connection.Open();
            resultado = command.ExecuteNonQuery();
        }
        catch (Exception exception1)
        {

            Exception exception = exception1;
            resultado = -1000;

        }
        finally
        {
            if (connection != null)
            {
                connection.Close();
            }
        }



        return resultado;

    }

    public String GetConnectionString()
    {
        String cadenaConexion = "";

        try
        {
            string SERVER_IP = ConfigurationSettings.AppSettings["SERVER_IP"].ToString();
            string SERVER_DB = ConfigurationSettings.AppSettings["SERVER_DB"].ToString();
            string SERVER_US = ConfigurationSettings.AppSettings["SERVER_US"].ToString();
            string SERVER_PW = ConfigurationSettings.AppSettings["SERVER_PW"].ToString();

            cadenaConexion = "Data Source=" + SERVER_IP + ";Initial Catalog=" + SERVER_DB + ";Persist Security Info=True;User ID=" + SERVER_US + ";Password=" + SERVER_PW + ";APP=Sistema Compras en Plaza;Connect Timeout=0";
        }
        catch (Exception ex) { String strError = ex.Message; }

        return cadenaConexion;
    }

    private static String GetConnectionString_()
    {
        String cadenaConexion = "";

        try
        {
            string SERVER_IP = ConfigurationSettings.AppSettings["SERVER_IP"].ToString();
            string SERVER_DB = ConfigurationSettings.AppSettings["SERVER_DB"].ToString();
            string SERVER_US = ConfigurationSettings.AppSettings["SERVER_US"].ToString();
            string SERVER_PW = ConfigurationSettings.AppSettings["SERVER_PW"].ToString();

            cadenaConexion = "Data Source=" + SERVER_IP + ";Initial Catalog=" + SERVER_DB + ";Persist Security Info=True;User ID=" + SERVER_US + ";Password=" + SERVER_PW + ";APP=Sistema Compras en Plaza;Connect Timeout=0";
        }
        catch (Exception ex) { String strError = ex.Message; }

        return cadenaConexion;
    }

    public String GetRutaLog()
    {
        return ConfigurationSettings.AppSettings["RUTAEXCEL"].ToString();
    }

    #region ConsultasNuevas

    //Agregado por Alex Cruz - Ziegmann
    // Funciones para realizar las consultas devolviendo un objeto definido para la obtencion de información de la bd

    public static Respuesta Select(string consulta)
    {
        Respuesta res = new Respuesta();

        try
        {
            DataTable dataTable = new DataTable();
            connectService sc = new connectService();

            SqlConnection connection = new SqlConnection(sc.GetConnectionString());
            SqlCommand cmd = new SqlCommand(consulta, connection);

            connection.Open();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            connection.Close();
            da.Dispose();

            if (dataTable.Rows.Count > 0)
            {
                res.estatus = Estatus.Correcto;
                res.mensaje = JsonConvert.SerializeObject(dataTable);
            }
            else
            {
                res.estatus = Estatus.NoDatos;
                res.mensaje = "No se encontro información.";
            }
        }
        catch (Exception e)
        {
            res.estatus = Estatus.Error;
            res.mensaje = "Ocurrio en error al ejecutar la consulta: " + e.Message;
        }

        return res;
    }

    public static DataTable SelectDatatable(string consulta)
    {
        DataTable dataTable = new DataTable();

        try
        {

            connectService sc = new connectService();

            SqlConnection connection = new SqlConnection(sc.GetConnectionString());
            SqlCommand cmd = new SqlCommand(consulta, connection);

            connection.Open();

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            connection.Close();
            da.Dispose();


        }
        catch (Exception e)
        {

        }

        return dataTable;
    }

    public static Respuesta SelectEscalar(string consulta)
    {
        Respuesta res = new Respuesta();

        try
        {
            connectService sc = new connectService();

            SqlConnection connection = new SqlConnection(sc.GetConnectionString());

            SqlCommand cmd = new SqlCommand(consulta, connection);

            connection.Open();

            var firstColumn = cmd.ExecuteScalar();

            if (firstColumn != null)
            {
                res.estatus = Estatus.Correcto;
                res.mensaje = firstColumn.ToString();
            }
            else
            {
                res.estatus = Estatus.NoDatos;
                res.mensaje = "No se encontro información.";
            }

            connection.Close();
        }
        catch (Exception e)
        {
            res.estatus = Estatus.Error;
            res.mensaje = "Ocurrio en error al ejecutar la consulta: " + e.Message;
        }

        return res;
    }

    #endregion

}