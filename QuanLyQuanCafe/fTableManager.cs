using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyQuanCafe
{
    public partial class fTableManager : Form
    {
        private Account loginAccount;
        public Account LoginAccount
        {
            get { return loginAccount; }
            set { loginAccount = value; ChangeAccount(loginAccount.Type); }
        }
        //public Account LoginAccount
        //{
        //    get { return loginAccount; }
        //    set
        //    {
        //        loginAccount = value;
        //        if (loginAccount != null)  // Kiểm tra nếu loginAccount không null
        //        {
        //            ChangeAccount(loginAccount.Type);
        //        }
        //    }
        //}
        public fTableManager(Account acc)
        {
            InitializeComponent();

            this.LoginAccount = acc;
            this.Load += fTableManager_Load; // Gọi LoadTable() khi form mở
            LoadTable();
            LoadCategory();
            LoadComboboxTable(cbSwitchTable);
        }



        #region Method
        void ChangeAccount(int type)
        {
            adminToolStripMenuItem.Enabled = type == 1;
            thôngTinCaNhânToolStripMenuItem1.Text += " (" + loginAccount.DisplayName + ")";
            thôngTinCaNhânToolStripMenuItem.Text += " (" + loginAccount.DisplayName + ")";
        }

        //void ChangeAccount(int type)
        //{
        //    if (loginAccount == null) return; // Nếu loginAccount null, thoát khỏi hàm

        //    adminToolStripMenuItem.Enabled = type == 1;
        //    thôngTinCaNhânToolStripMenuItem1.Text = "Thông tin cá nhân";
        //    thôngTinCaNhânToolStripMenuItem.Text = "Thông tin cá nhân";

        //    if (!string.IsNullOrEmpty(loginAccount.DisplayName))
        //    {
        //        thôngTinCaNhânToolStripMenuItem1.Text += " (" + loginAccount.DisplayName + ")";
        //        thôngTinCaNhânToolStripMenuItem.Text += " (" + loginAccount.DisplayName + ")";
        //    }
        //}


        void LoadCategory()
        {
            List<Category> listCategory = CategoryDAO.Instance.GetListCategory();
            cbCategory.DataSource = listCategory;
            cbCategory.DisplayMember = "Name";
        }

        void LoadFoodListByCategoryID(int id)
        {
            //List<Food> listFood = FoodDAO.Instance.GetFoodByCategoryID(id);
            //cbFood.DataSource = listFood;
            //cbFood.DisplayMember = "Name";
            if (cbFood.DataSource == null) // Chỉ tải dữ liệu khi ComboBox chưa có dữ liệu
            {
                List<Food> listFood = FoodDAO.Instance.GetFoodByCategoryID(id);
                cbFood.DataSource = listFood;
                cbFood.DisplayMember = "Name";
            }
        }

        void LoadTable()
        {
            flpTable.Controls.Clear();
            List<Table> tableList = TableDAO.Instance.LoadTableList();

            //MessageBox.Show("Số lượng bàn: " + tableList.Count);

            foreach (Table item in tableList)
            {
                Button btn = new Button() { Width = TableDAO.TableWidth, Height = TableDAO.TableHeight };
                //flpTable.Controls.Add(btn);
                btn.Text = item.Name + Environment.NewLine + item.Status;
                btn.Click += Btn_Click;
                btn.Tag = item;
                switch (item.Status)
                {
                    case "Trống":
                        btn.BackColor = Color.LightGreen; // Bàn trống sẽ có màu LightGreen
                        break;
                    case "Có người":
                        btn.BackColor = Color.LightCoral; // Bàn có người sẽ có màu LightCoral
                        break;
                    default:
                        btn.BackColor = Color.LightGreen; // Màu mặc định cho các trạng thái khác
                        break;
                }

                flpTable.Controls.Add(btn);
            }
        }


        void ShowBill(int id)
        {
            lsvBill.Items.Clear();
            List<FoodMenu> listBillInfo = MenuDAO.Instance.GetListMenuByTable(id);
            float totalPrice = 0;
            foreach (FoodMenu item in listBillInfo)
            {
                ListViewItem lsvItem = new ListViewItem(item.FoodName.ToString());
                lsvItem.SubItems.Add(item.Count.ToString());
                lsvItem.SubItems.Add(item.Price.ToString());
                lsvItem.SubItems.Add(item.TotalPrice.ToString());
                totalPrice += item.TotalPrice;

                lsvBill.Items.Add(lsvItem);
            }
            CultureInfo culture = new CultureInfo("vi-VN");
            //Thread.CurrentThread.CurrentCulture = culture;
            txtTotalPrice.Text = totalPrice.ToString("c", culture);

        }

        void LoadComboboxTable(ComboBox cb)
        {
            cb.DataSource = TableDAO.Instance.LoadTableList();
            cb.DisplayMember = "Name";
        }

        #endregion

        //====================================================================================================EVENTS====================================================================================================

        #region Events
        private void Btn_Click(object sender, EventArgs e)
        {
            int tableID = ((sender as Button).Tag as Table).ID;
            lsvBill.Tag = (sender as Button).Tag;
            flpTable.Tag = (sender as Button).Tag;
            ShowBill(tableID);
        }
        private void thôngTinCaNhânToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAcountProfile f = new fAcountProfile(loginAccount);
            f.UpdateAccount += f_UpdateAccount;
            f.ShowDialog();
        }

        private void f_UpdateAccount(object sender, EventArgs e)
        {
            //thôngTinCaNhânToolStripMenuItem.Text = "Thông tin tài khoản (" + e.Acc.DisplayName + ")";


            AccountEvent accountEvent = e as AccountEvent;  // Cast the EventArgs to AccountEvent
            if (accountEvent != null)
            {
                thôngTinCaNhânToolStripMenuItem.Text = "Thông tin tài khoản (" + accountEvent.Acc.DisplayName + ")";
            }
        }

        private void fTableManager_Load(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void đăngXuâtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void thôngTinCaNhânToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            fAcountProfile f = new fAcountProfile(loginAccount);
            f.UpdateAccount += f_UpdateAccount;
            f.ShowDialog();
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fAdmin f = new fAdmin();
            f.loginAccount = loginAccount;
            f.InsertFood += f_InsertFood;
            f.UpdateFood += f_UpdateFood;
            f.DeleteFood += f_DeleteFood;
            f.InsertTable += f_InsertTable;
            f.UpdateTable += f_UpdateTable;
            f.DeleteTable += f_DeleteTable;
            f.ShowDialog();
        }

        private void f_DeleteTable(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void f_UpdateTable(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void f_InsertTable(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void f_DeleteFood(object sender, EventArgs e)
        {
            LoadFoodListByCategoryID((cbCategory.SelectedItem as Category).Id);
            if (lsvBill.Tag != null)
                ShowBill((lsvBill.Tag as Table).ID);
            LoadTable();
        }

        private void f_UpdateFood(object sender, EventArgs e)
        {
            LoadFoodListByCategoryID((cbCategory.SelectedItem as Category).Id);
            if (lsvBill.Tag != null)
                ShowBill((lsvBill.Tag as Table).ID);
        }

        private void f_InsertFood(object sender, EventArgs e)
        {
            LoadFoodListByCategoryID((cbCategory.SelectedItem as Category).Id);
            if (lsvBill.Tag != null)
                ShowBill((lsvBill.Tag as Table).ID);
        }

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            int id = 0;
            ComboBox cb = sender as ComboBox;
            if (cb.SelectedItem == null) return;

            Category selected = cb.SelectedItem as Category;
            id = selected.Id;

            // Tải danh sách món theo danh mục
            List<Food> listFood = FoodDAO.Instance.GetFoodByCategoryID(id);
            cbFood.DataSource = listFood;
            cbFood.DisplayMember = "Name";

            LoadFoodListByCategoryID(id);
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            Table table = flpTable.Tag as Table;
            if (table == null)
            {
                MessageBox.Show("Hay chon mot ban!");
                return;
            }
            int idBill = BillDAO.Instance.GetUncheckBillIDByTableID(table.ID);
            int foodID = (cbFood.SelectedItem as Food).Id;
            int count = (int)nmFoodCount.Value;
            if (idBill == -1)
            {
                BillDAO.Instance.InsertBill(table.ID);
                BillInfoDAO.Instance.InsertBillInfo(BillDAO.Instance.GetMaxIDBill(), foodID, count);
            }
            else
            {
                BillInfoDAO.Instance.InsertBillInfo(idBill, foodID, count);
            }

            // Cập nhật trạng thái bàn thành "Có người"
            string query = "UPDATE TableFood SET Status = N'Có người' WHERE id = " + table.ID;
            using (SqlConnection conn = new SqlConnection("Data Source=VINZHEN\\SQLEXPRESS;Initial Catalog=QuanLyQuanCafe;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
            }

            ShowBill(table.ID);
            LoadTable();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            Table table = flpTable.Tag as Table;

            if (table == null)
            {
                MessageBox.Show("Hãy chọn một bàn!");
                return;
            }

            int idBill = BillDAO.Instance.GetUncheckBillIDByTableID(table.ID);
            int discount = (int)nmDiscount.Value;

            //float totalPrice = float.Parse(txtTotalPrice.Text.Split(',')[0]);
            float totalPrice;
            if (!float.TryParse(txtTotalPrice.Text.Split(',')[0], out totalPrice))
            {
                MessageBox.Show("Lỗi chuyển đổi tổng tiền, kiểm tra định dạng số.");
                return;
            }
            float finalTotalPrice = totalPrice - (totalPrice / 100) * discount;
            //if (idBill != -1)
            //{
            //    if (MessageBox.Show(string.Format("Bạn có chắc thanh toán hóa đơn cho {0}", table.Name, totalPrice, discount, finalTotalPrice), "Thông báo", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
            //    {
            //        BillDAO.Instance.CheckOut(idBill, discount, finalTotalPrice);
            //        ShowBill(table.ID);
            //        LoadTable();
            //    }
            if (idBill != -1)
            {
                // Tạo thông báo thanh toán
                string message = string.Format(
                    "Hóa đơn thanh toán:\n" +
                    "- {0}\n" +
                    "- Tổng tiền: {1:c}\n" +
                    "- Giảm giá: {2}%\n" +
                    "- Thành tiền: {3:c}\n\n" +
                    "Bạn có chắc chắn muốn thanh toán?",
                    table.Name,
                    totalPrice,
                    discount,
                    finalTotalPrice
                );

                // Hiển thị thông báo xác nhận
                DialogResult result = MessageBox.Show(message, "Xác nhận thanh toán", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                if (result == DialogResult.OK)
                {
                    // Thực hiện thanh toán
                    BillDAO.Instance.CheckOut(idBill, discount, finalTotalPrice);

                    // Làm mới hiển thị
                    ShowBill(table.ID);
                    LoadTable();
                }
            }
            else
            {
                MessageBox.Show("Không có hóa đơn để thanh toán cho bàn này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSwitchTable_Click(object sender, EventArgs e)
        {
            int id1 = (lsvBill.Tag as Table).ID; // ID của bàn cũ
            int id2 = (cbSwitchTable.SelectedItem as Table).ID; // ID của bàn mới

            if (MessageBox.Show(string.Format("Bạn có chắc chắn muốn chuyển bàn {0} qua bàn {1}?",
                (lsvBill.Tag as Table).Name, (cbSwitchTable.SelectedItem as Table).Name),
                "Thông báo", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
            {
                using (SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\QuanLyQuanCafe.mdf;Integrated Security=True;User Instance=True"))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("USP_SwitchTable", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idTable1", id1);
                    cmd.Parameters.AddWithValue("@idTable2", id2);
                    cmd.ExecuteNonQuery();
                }

                // Cập nhật trạng thái bàn trong cơ sở dữ liệu
                string query1 = "UPDATE TableFood SET status = N'Trống' WHERE id = " + id1;
                string query2 = "UPDATE TableFood SET status = N'Có người' WHERE id = " + id2;

                using (SqlConnection conn = new SqlConnection("Data Source=.\\SQLEXPRESS;AttachDbFilename=|DataDirectory|\\QuanLyQuanCafe.mdf;Integrated Security=True;User Instance=True"))
                {
                    conn.Open();
                    SqlCommand cmd1 = new SqlCommand(query1, conn);
                    cmd1.ExecuteNonQuery();
                    SqlCommand cmd2 = new SqlCommand(query2, conn);
                    cmd2.ExecuteNonQuery();
                }

                // Cập nhật màu sắc cho bàn cũ và bàn mới
                //foreach (Button btn in flpTable.Controls)
                //{
                //    Table table = btn.Tag as Table;
                //    if (table != null)
                //    {
                //        if (table.ID == id1) // Bàn cũ (id1), đặt màu thành LightGreen (Trống)
                //        {
                //            btn.BackColor = Color.LightGreen;
                //        }
                //        else if (table.ID == id2) // Bàn mới (id2), đặt màu thành LightCoral (Có người)
                //        {
                //            btn.BackColor = Color.LightCoral;
                //        }
                //    }
                //}

                // Làm mới giao diện
                LoadTable();
            }
        }

        private void thanhToanToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnCheckOut_Click(this, new EventArgs());
        }

        private void thêmMonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddFood_Click(this, new EventArgs());
        }

        private void chưcNăngToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void thanhToanToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            btnCheckOut_Click(this, new EventArgs());
        }

        private void tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btnAddFood_Click(this, new EventArgs());
        }


        #endregion

        //Check out button
        private void btnCheckOut_MouseEnter(object sender, EventArgs e)
        {
            btnCheckOut.BackColor = Color.DeepPink;
        }
        private void btnCheckOut_MouseHover(object sender, EventArgs e)
        {
           
        }

        private void btnCheckOut_MouseLeave(object sender, EventArgs e)
        {
            btnCheckOut.BackColor = Color.DarkTurquoise;
        }
        //Add food button
        private void btnAddFood_MouseEnter(object sender, EventArgs e)
        {
            btnAddFood.BackColor = Color.Aqua;
            btnAddFood.ForeColor = Color.Black;
        }

        private void btnAddFood_MouseLeave(object sender, EventArgs e)
        {
            btnAddFood.BackColor = Color.LightGreen;
            btnAddFood.ForeColor = Color.DimGray;
        }

        //Switch table button
        private void btnSwitchTable_MouseEnter(object sender, EventArgs e)
        {
            btnSwitchTable.BackColor = Color.LightPink;
            btnSwitchTable.ForeColor = Color.Black;
        }

        private void btnSwitchTable_MouseLeave(object sender, EventArgs e)
        {
            btnSwitchTable.BackColor = Color.Purple;
            btnSwitchTable.ForeColor = Color.White;
        }

        //flpTable button
        private void flpTable_MouseEnter(object sender, EventArgs e){ }
        private void flpTable_MouseLeave(object sender, EventArgs e){ }
    }
}