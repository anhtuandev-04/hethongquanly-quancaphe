using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class fLogin : Form
    {
        public fLogin()
        {
            InitializeComponent();
        }

        private void fLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        bool Login(string userName, string passWord)
        {
            //string query = "EXEC USP_Login @userName , @passWord";
            //DataTable result = DataProvider.Instance.ExcuteQuery(query, new object[] { userName, passWord });

            //// Nếu truy vấn trả về giá trị 1 thì đăng nhập thành công
            //return result.Rows.Count > 0 && (int)result.Rows[0]["IsValid"] == 1;
            return AccountDAO.Instance.Login(userName, passWord);
        }


        //private void btnLogin_Click(object sender, EventArgs e)
        //{
        //    string userName = txtUsername.Text;
        //    string passWord = txtPassword.Text;

        //    if (Login(userName, passWord))
        //    {
        //        Account loginAccount = AccountDAO.Instance.GetAccountByUserName(userName);
        //        fTableManager f = new fTableManager(loginAccount);
        //        this.Hide();
        //        f.ShowDialog();
        //        this.Show();
        //    }
        //    else
        //    {
        //        MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        //    }
        //}
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text.Trim();
            string passWord = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(passWord))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Login(userName, passWord))  // Kiểm tra cả tên và mật khẩu
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Account loginAccount = AccountDAO.Instance.GetAccountByUserName(userName);
            fTableManager f = new fTableManager(loginAccount);
            this.Hide();
            f.ShowDialog();
            this.Show();
        }


        private void fLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát không?", "Thông báo", MessageBoxButtons.OKCancel) != System.Windows.Forms.DialogResult.OK)
            {
                e.Cancel = true;
            }
        }

        private void btnLogin_MouseEnter(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.LightGreen;
            btnLogin.ForeColor = Color.Black;
           // btnLogin.Size = new Size(80, 34);
        }

        private void btnLogin_MouseLeave(object sender, EventArgs e)
        {
            btnLogin.BackColor = Color.RoyalBlue;
            btnLogin.ForeColor = Color.White;
            //btnLogin.Size = new Size(77, 31);
        }

        private void btnExit_MouseEnter(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.OrangeRed;
            btnExit.ForeColor = Color.White;
        }

        private void btnExit_MouseLeave(object sender, EventArgs e)
        {
            btnExit.BackColor = Color.SandyBrown;
            btnExit.ForeColor = Color.White;
        }
    }
}
