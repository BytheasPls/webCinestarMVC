using System;
using Config = System.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;
namespace webCinestar.Controllers.db
{
    public class clsDB
    {
        SqlConnection cn = null;
        SqlCommand cmd = null;
        SqlDataAdapter da = null;

        public clsDB(string connectionString)
        {
            cn = new SqlConnection(connectionString);
            cmd = new SqlCommand("", cn);
            da = new SqlDataAdapter(cmd);
        }

        internal string[] getRegistro()
        {
            try
            {
                DataTable dt = getDataTable();
                if (dt == null || dt.Rows.Count == 0) return null;
                return Array.ConvertAll(dt.Rows[0].ItemArray, x => x.ToString().Trim());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en getRegistros: " + ex.Message);
                return null;
            }
            
            //string[] aRegistro = new string[dt.Columns.Count];
        }

        internal string[][] getRegistros()
        {
            DataTable dt = getDataTable();
            try
            {
                if (dt == null || dt.Rows.Count == 0) return null;

                int i = 0;
                string[][] mRegistros = new string[dt.Rows.Count][];
                foreach (DataRow dr in dt.Rows)
                {
                    mRegistros[i++] = Array.ConvertAll(dr.ItemArray, x => x.ToString().Trim());
                }
                    
                return mRegistros;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error en getRegistros: " + ex.Message);
                return null;
            }

        }

        internal void Sentencia(string SQL)
        {
            try
            {
                cmd.CommandText = SQL;
                cmd.Parameters.Clear();

                if (cn.State == ConnectionState.Closed) cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al ejecutar sentencia: " + ex.Message);
            }finally 
            { 
                if (cn.State == ConnectionState.Open) cn.Close();
            }
            
        }

        internal DataTable getDataTable()
        {
            DataTable dt = new DataTable();
            try
            {
                da.Fill(dt);

            }
            catch (Exception ex) 
            { 
                System.Diagnostics.Debug.WriteLine("Error en getDataTable: " + ex.Message);
            }
            return dt;
        }
    }
}
