using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComprasPlaza.App_Code
{
    class Cls_DBHelper
    {
        private string _mensajeerror;
        protected SqlConnection cnn;
        protected SqlConnection cnnOf;
        private int iTime = 300;

        public Cls_DBHelper()
        {
            iTime = 3000;
            cnn = new SqlConnection(@"Data Source=172.17.220.118;Initial Catalog=TCADBGZA;User ID=sa;Password=Zlgdb54;");
            cnnOf = new SqlConnection(@"Data Source=192.168.220.200;Initial Catalog=TCADBGZA;User ID=ZRSERV04;Password=Prueba2019;");
        }

        public DataTable GetQuery(string psQuery)
        {

            DataTable dtRegistros = new DataTable();

            try
            {
                if (cnn.State != ConnectionState.Open)
                    cnn.Open();

                SqlCommand cmd = new SqlCommand(psQuery, cnn);
                cmd.CommandTimeout = iTime;
                SqlDataAdapter daRegistros = new SqlDataAdapter(cmd);
                dtRegistros.BeginLoadData();
                daRegistros.Fill(dtRegistros);
                dtRegistros.EndLoadData();

                cmd.Dispose();
                daRegistros.Dispose();

            }
            catch (Exception ex)
            {
                _mensajeerror = ex.Message;
                dtRegistros = null;
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }
            return dtRegistros;
        }

        public DataTable GetQuery(SqlCommand pcSqlCom)
        {
            DataTable dtDatos = new DataTable();

            try
            {
                if (cnn.State == ConnectionState.Closed)
                    cnn.Open();

                pcSqlCom.CommandTimeout = iTime;
                SqlDataAdapter adapter = new SqlDataAdapter(pcSqlCom);
                dtDatos.BeginLoadData();
                adapter.Fill(dtDatos);
                dtDatos.EndLoadData();

                pcSqlCom.Dispose();
                adapter.Dispose();
            }
            catch (Exception ex)
            {
                _mensajeerror = ex.Message;
                dtDatos = null;
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            return dtDatos;
        }
        public int ExecuteCommand(string psSqlExecute)
        {
            int regafect;
            try
            {
                if (cnn.State != ConnectionState.Open)
                    cnn.Open();

                SqlCommand cmdsql = new SqlCommand(psSqlExecute, cnn);
                cmdsql.CommandType = CommandType.Text;
                cmdsql.CommandTimeout = 0;
                regafect = cmdsql.ExecuteNonQuery();

                cmdsql.Dispose();
            }
            catch (Exception ex)
            {
                _mensajeerror = ex.Message;
                regafect = 0;
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            return regafect;
        }
        public int ExecuteCommand(SqlCommand psSqlExecute)
        {
            int regafect;
            try
            {
                if (cnn.State != ConnectionState.Open)
                    cnn.Open();

                psSqlExecute.Connection = cnn;
                psSqlExecute.CommandType = CommandType.StoredProcedure;
                psSqlExecute.CommandTimeout = 0;
                regafect = psSqlExecute.ExecuteNonQuery();

                psSqlExecute.Dispose();
            }
            catch (Exception ex)
            {
                _mensajeerror = ex.Message;
                regafect = 0;
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            return regafect;
        }

        public void OpenConnection()
        {
            try
            {
                if (cnn.State != ConnectionState.Open)
                    cnn.Open();
            }
            catch (Exception ex)
            {

            }
        }

        public void CloseConnection()
        {
            try
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }
            catch (Exception ex)
            {

            }
        }

        public DataTable GetQueryOf(string psQuery)
        {

            DataTable dtRegistros = new DataTable();

            try
            {
                if (cnnOf.State != ConnectionState.Open)
                    cnnOf.Open();

                SqlCommand cmd = new SqlCommand(psQuery, cnnOf);
                cmd.CommandTimeout = iTime;
                SqlDataAdapter daRegistros = new SqlDataAdapter(cmd);
                dtRegistros.BeginLoadData();
                daRegistros.Fill(dtRegistros);
                dtRegistros.EndLoadData();

                cmd.Dispose();
                daRegistros.Dispose();

            }
            catch (Exception ex)
            {
                _mensajeerror = ex.Message;
                dtRegistros = null;
            }
            finally
            {
                if (cnnOf.State == ConnectionState.Open)
                    cnnOf.Close();
            }
            return dtRegistros;
        }

        public int ExecuteCommandOf(string psSqlExecute)
        {
            int regafect;
            try
            {
                if (cnnOf.State != ConnectionState.Open)
                    cnnOf.Open();

                SqlCommand cmdsql = new SqlCommand(psSqlExecute, cnnOf);
                cmdsql.CommandType = CommandType.Text;
                cmdsql.CommandTimeout = 0;
                regafect = cmdsql.ExecuteNonQuery();

                cmdsql.Dispose();
            }
            catch (Exception ex)
            {
                _mensajeerror = ex.Message;
                regafect = 0;
            }
            finally
            {
                if (cnnOf.State == ConnectionState.Open)
                    cnnOf.Close();
            }

            return regafect;
        }

    }
}
