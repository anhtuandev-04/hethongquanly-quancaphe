using QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCafe.DAO
{
    public class AccountDAO
    {
        private static AccountDAO instance;
        public static AccountDAO Instance
        {
            get
            {
                if (instance == null) instance = new AccountDAO();
                return AccountDAO.instance;
            }
            private set
            {
                AccountDAO.instance = value;
            }
        }
        private AccountDAO() { }
        public bool Login(string userName, string passWord)
        {
            //Sử dụng MD5 để mã hóa password
            //byte[] temp = ASCIIEncoding.ASCII.GetBytes(passWord);
            //byte[] hasData = new MD5CryptoServiceProvider().ComputeHash(temp);

            //var list = hasData.ToString();
            //list.Reverse();
            //string pass = "";
            //foreach (var item in list)
            //{
            //    pass += item.ToString();
            //}
            //passWord = pass;


            //string query = "exec USP_Login @userName , @passWord";

            //string query = "exec USP_Login @userName , @passWord";
            //DataProvider provider = DataProvider.Instance;
            //var result = provider.ExcuteQuery(query, new object[] { userName, passWord });//nếu cần thì thay list cho password
            //return result.Rows.Count > 0;

            string query = "exec USP_Login @userName , @passWord";
            DataTable result = DataProvider.Instance.ExcuteQuery(query, new object[] { userName, passWord });

            if (result.Rows.Count > 0)
            {
                return Convert.ToInt32(result.Rows[0]["IsValid"]) == 1;  // Kiểm tra giá trị IsValid
            }

            return false;  // Trả về false nếu không có kết quả
        }
        //update account sau khi login
        public bool UpdateAccount(string userName, string displayName, string pass, string newPass)
        {
            int result = DataProvider.Instance.ExcuteNonQuery("exec USP_UpdateAccount @userName , @displayName , @password , @newPassword", new object[] { userName, displayName, pass, newPass });
            return result > 0;
        }


        public bool InsertAccount(string userName, string displayName, int type)
        {
            string query = string.Format("insert dbo.Account (UserName, DisplayName, Type) values (N'{0}', N'{1}', {2}) ", userName, displayName, type);
            int result = DataProvider.Instance.ExcuteNonQuery(query);

            return result > 0;
        }
        //update account khi chinh sua
        public bool UpdateAccountInfo(string userName, string displayName, int type)
        {
            string checkQuery = string.Format(
                "SELECT COUNT(*) FROM dbo.Account WHERE UserName = N'{0}'",
                userName.Replace("'", "''")
            );

            object resultCheck = DataProvider.Instance.ExcuteScalar(checkQuery);
            int count = (resultCheck != null) ? Convert.ToInt32(resultCheck) : 0;

            if (count == 0)
            {
                MessageBox.Show("Tài khoản không tồn tại trong database!");
                return false;
            }

            // Tiến hành cập nhật nếu tài khoản tồn tại
            string query = string.Format(
                "UPDATE dbo.Account SET DisplayName = N'{0}', Type = {1} WHERE UserName = N'{2}'",
                displayName.Replace("'", "''"),  // Tránh lỗi SQL Injection khi có dấu '
                type,
                userName.Replace("'", "''")      // Tránh lỗi SQL Injection khi có dấu '
            );

            Console.WriteLine("SQL Query: " + query); // Debug xem SQL có bị lỗi không

            int result = DataProvider.Instance.ExcuteNonQuery(query);

            Console.WriteLine("Rows affected: " + result); // Debug xem có dòng nào bị ảnh hưởng không

            return result > 0;
        }
        //public bool UpdateAccountInfo(string userName, string displayName, int type)
        //{
        //    string query = "UPDATE dbo.Account SET DisplayName = N'{displayName}', Type = N'{type}' WHERE UserName = N'{userName}'";

        //    int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { displayName, type, userName });

        //    return result > 0;
        //}


        public bool DeleteAccount(string userName)
        {
            string query = string.Format("delete dbo.Account where UserName = N'{0}'", userName);
            //int result = DataProvider.Instance.ExcuteNonQuery("exec USP_UpdateAccount @userName , @displayName , @type", new object[] { userName, displayName, type });
            int result = DataProvider.Instance.ExcuteNonQuery(query);

            return result > 0;
        }

        public bool ResetPassword(string name)
        {
            string query = string.Format("update dbo.Account set PassWord = N'0' where UserName = N'{0}'", name);
            //int result = DataProvider.Instance.ExcuteNonQuery("exec USP_UpdateAccount @userName , @displayName , @type", new object[] { userName, displayName, type });
            int result = DataProvider.Instance.ExcuteNonQuery(query);

            return result > 0;
        }

        public DataTable GetListAccount()
        {
            return DataProvider.Instance.ExcuteQuery("SELECT userName, displayName, type FROM dbo.Account");
        }

        public Account GetAccountByUserName(string userName)
        {
            //string query = "SELECT * FROM dbo.Account WHERE userName = " + userName;
            DataTable data = DataProvider.Instance.ExcuteQuery("SELECT * FROM dbo.Account WHERE userName = '" + userName + "'");
            foreach (DataRow item in data.Rows)
            {
                return new Account(item);
            }
            return null;
            //var result = provider.ExcuteQuery(query, new object[] { userName });
            //return new Account(result.Rows[0]);
        }
    }
}
