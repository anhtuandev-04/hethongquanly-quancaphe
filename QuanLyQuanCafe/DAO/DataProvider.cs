using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanCafe.DAO
{
    public class DataProvider
    {
        //private string connectionSTR = "Data Source=VINZHEN\\SQLEXPRESS;Initial Catalog=QuanLyQuanCafe;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
        private string connectionSTR = System.Configuration.ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;
        private DataProvider() { }
        private static DataProvider instance;
        public static DataProvider Instance
        {
            get
            {
                if(instance == null)
                    instance = new DataProvider();
                return instance;
            }
            set
            {
                instance = value;
            }
        }

        //ExcuteQuery
        public DataTable ExcuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();

            //dung 'using' de giup tu giai phong du lieu
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand sqlCommand = new SqlCommand(query, connection);
                //sqlCommand.Parameters.AddWithValue("@userName", id);
                if (parameter != null ) 
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    { 
                        if(item.Contains('@'))
                        {
                            sqlCommand.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }
                

                SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand);
                adapter.Fill(data);

                connection.Close();
            }


        return data;

        }

        //ExcuteNonQuery tra so dong thanh cong
        public int ExcuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;

            //dung 'using' de giup tu giai phong du lieu
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand sqlCommand = new SqlCommand(query, connection);
                //sqlCommand.Parameters.AddWithValue("@userName", id);
                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            sqlCommand.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }
                data = sqlCommand.ExecuteNonQuery();
                connection.Close();
            }


            return data;


        }

        //ExcuteScalar dem so luong thanh cong
        //public object ExcuteScalar(string query, object[] parameter = null)
        //{
        //    object data = 0;

        //    //dung 'using' de giup tu giai phong du lieu
        //    using (SqlConnection connection = new SqlConnection(connectionSTR))
        //    {
        //        connection.Open();

        //        SqlCommand sqlCommand = new SqlCommand(query, connection);
        //        //sqlCommand.Parameters.AddWithValue("@userName", id);
        //        if (parameter != null)
        //        {
        //            string[] listPara = query.Split(' ');
        //            int i = 0;
        //            foreach (string item in listPara)
        //            {
        //                if (item.Contains('@'))
        //                {
        //                    sqlCommand.Parameters.AddWithValue(item, parameter[i]);
        //                    i++;
        //                }
        //            }
        //        }
        //        data = sqlCommand.ExecuteScalar();
        //        connection.Close();
        //    }


        //    return data;

        //}
        public object ExcuteScalar(string query, object[] parameter = null)
        {
            object data = 0;

            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand sqlCommand = new SqlCommand(query, connection);
                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            sqlCommand.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }
                data = sqlCommand.ExecuteScalar();
                connection.Close();
            }

            return data;
        }

    }
}
