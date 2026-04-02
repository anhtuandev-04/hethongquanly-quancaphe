using QuanLyQuanCafe.DAO;
using QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Reporting.WinForms;

namespace QuanLyQuanCafe
{
    public partial class fAdmin : Form
    {
        BindingSource foodList = new BindingSource();

        BindingSource accountList = new BindingSource();
        public Account loginAccount;
        public fAdmin()
        {
            InitializeComponent();

            ////dtpkToDate now
            //dtpkToDate.Value = DateTime.Now;

            ////dtpkFromDate -1 day
            //dtpkFromDate.Value = DateTime.Now.AddDays(-1);
            //LoadDateTimePickerBill();
            //LoadListBillByDate(dtpkFromDate.Value, dtpkToDate.Value);
            //LoadAccountList();
            //LoadListFood();
            Load_Full();

        }

        void Load_Full()
        {
            dtgvFood.DataSource = foodList;
            dtgvAccount.DataSource = accountList;

            LoadDateTimePickerBill();
            LoadListBillByDate(dtpkFromDate.Value, dtpkToDate.Value);
            //LoadAccountList();
            LoadListFood();
            LoadAccount();
            AddFoodBinding();
            LoadCategoryIntoCombobox(cbFoodCategory);
            LoadCategory();
            AddCategoryBinding();
            LoadTable();
            AddTableBinding();
            AddAccountBinding();
            LoadReport(dtpkFromDate.Value, dtpkToDate.Value);

            // Trạng thái bàn vào ComboBox
            cbTableStatus.Items.Clear();
            cbTableStatus.Items.Add("Trống");
            cbTableStatus.Items.Add("Có người");
        }
        private void fAdmin_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'quanLyQuanCafeDataSet.USP_GetTableList' table. You can move, or remove it, as needed.
            //this.uSP_GetTableListTableAdapter.Fill(this.quanLyQuanCafeDataSet.USP_GetTableList);
            //cbTableStatus.Items.Clear();
            //cbTableStatus.Items.Add("Trống");
            //cbTableStatus.Items.Add("Có người");
            //this.rpViewer.RefreshReport();
            //this.rpViewer.RefreshReport();
            //this.rpViewer.RefreshReport();
            //this.rpViewer.RefreshReport();
            // Khởi tạo ReportViewẻ
            rpViewer.ProcessingMode = ProcessingMode.Local;
            rpViewer.LocalReport.ReportEmbeddedResource = "QuanLyQuanCafe.Report2.rdlc"; // Đảm bảo đúng đường dẫn file RDLC
            rpViewer.RefreshReport();


        }

        //void LoadAccountList()
        //{
        //    string query = "exec dbo.USP_GetAccountByUserName @userName";
        //    DataProvider provider = DataProvider.Instance;

        //    dtgvAccount.DataSource = provider.ExcuteQuery(query, new object[] { "Admin" });
        //}

        #region methods
        void LoadListBillByDate(DateTime checkIn, DateTime checkOut)
        {
            dtgvBill.DataSource = BillDAO.Instance.GetBillListByDate(checkIn, checkOut);
        }
        void LoadDateTimePickerBill()
        {
            DateTime today = DateTime.Now;
            dtpkFromDate.Value = new DateTime(today.Year, today.Month, 1);
            dtpkToDate.Value = dtpkFromDate.Value.AddMonths(1).AddDays(-1);//ngày cuối của tháng, thêm 1 tháng rồi trừ đi 1 ngày
        }

        //Binding Food
        void AddFoodBinding()
        {
            txbFoodName.DataBindings.Add(new Binding("Text", dtgvFood.DataSource, "name", true, DataSourceUpdateMode.Never));
            txbFoodID.DataBindings.Add(new Binding("Text", dtgvFood.DataSource, "id", true, DataSourceUpdateMode.Never));
            //cbFoodCategory.AccessibilityObject.DataBindings.Add(new Binding("Text", dtgvFood.DataSource, "idCategory", true, DataSourceUpdateMode.Never));
            nmFoodPrice.DataBindings.Add(new Binding("Value", dtgvFood.DataSource, "price", true, DataSourceUpdateMode.Never));
        }

        //Binding Category
        void AddCategoryBinding()
        {
            txbCategoryID.DataBindings.Clear();
            txtCategoryName.DataBindings.Clear();

            txtCategoryName.DataBindings.Add(new Binding("Text", dtgvCategory.DataSource, "name", true, DataSourceUpdateMode.Never));
            txbCategoryID.DataBindings.Add(new Binding("Text", dtgvCategory.DataSource, "id", true, DataSourceUpdateMode.Never));
        }

        //Binding Table
        void AddTableBinding()
        {
            //txbTableID.DataBindings.Clear();
            txbTableName.DataBindings.Clear();
            cbTableStatus.DataBindings.Clear();

            txbTableName.DataBindings.Add(new Binding("Text", dtgvTable.DataSource, "name", true, DataSourceUpdateMode.Never));
            //txbTableID.DataBindings.Add(new Binding("Text", dtgvTable.DataSource, "id", true, DataSourceUpdateMode.Never));
            cbTableStatus.DataBindings.Add(new Binding("Text", dtgvTable.DataSource, "Status", true, DataSourceUpdateMode.Never));
        }
        void LoadCategoryIntoCombobox(System.Windows.Forms.ComboBox cb)
        {
            cb.DataSource = null; //Giúp cbFoodCategory luôn hiển thị danh sách danh mục mới nhất
            cb.DataSource = CategoryDAO.Instance.GetListCategory();
            cb.DisplayMember = "name";
        }

        void LoadListFood()
        {
            foodList.DataSource = FoodDAO.Instance.GetListFood();
        }
        void LoadCategory()
        {
            dtgvCategory.DataSource = CategoryDAO.Instance.GetListCategory();

        }

        void LoadTable()
        {
            //dtgvTable.DataSource = TableDAO.Instance.LoadTableList();
            List<Table> tableList = TableDAO.Instance.LoadTableList();
            dtgvTable.DataSource = tableList;
        }

        //List<Food> SearchFoodByName(string name)
        //{
        //    List<Food> listFood = FoodDAO.Instance.SearchFoodByName(name);
        //    return listFood;
        //}

        void AddAccountBinding()
        {
            txtUsername.DataBindings.Add(new Binding("Text", dtgvAccount.DataSource, "UserName", true, DataSourceUpdateMode.Never));
            txtDisplayname.DataBindings.Add(new Binding("Text", dtgvAccount.DataSource, "DisplayName", true, DataSourceUpdateMode.Never));
            //nmAccountType.DataBindings.Add(new Binding("Value", dtgvAccount.DataSource, "Type", true, DataSourceUpdateMode.Never));
        }

        void LoadAccount()
        {
            accountList.DataSource = AccountDAO.Instance.GetListAccount();
        }

        void ResetPassword(string userName)
        {
            if (AccountDAO.Instance.ResetPassword(userName))
            {
                MessageBox.Show("Đặt lại mật khẩu thành công");
            }
            else
            {
                MessageBox.Show("Đặt lại mật khẩu thất bại");
            }
        }

        void LoadListBillByDate(int page)
        {
            dtgvBill.DataSource = BillDAO.Instance.GetBillListByDateAndPage(dtpkFromDate.Value, dtpkToDate.Value, page);
        }

        private void LoadReport(DateTime checkIn, DateTime checkOut)
        {
            DataTable dt = BillDAO.Instance.GetBillListByDate(checkIn, checkOut);

            // Kiểm tra xem có dữ liệu không
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để hiển thị trong báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            rpViewer.LocalReport.DataSources.Clear();
            rpViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", dt));
            rpViewer.RefreshReport();
            //DataTable dt = BillDAO.Instance.GetBillListByDate(checkIn, checkOut);
            //rpViewer.LocalReport.DataSources.Clear();
            //rpViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", dt));
            //rpViewer.RefreshReport();
        }
        #endregion
        //========================================================================================================================================================================================================


        //===========================================EVENTS=====================================================================================================================================================
        #region events
        //Danh sách thức ăn theo danh mục
        private void txbFoodID_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (dtgvFood.SelectedCells.Count > 0)
                {
                    int id = (int)dtgvFood.SelectedCells[0].OwningRow.Cells["idCategory"].Value;
                    Category category = CategoryDAO.Instance.GetCategoryByID(id);
                    cbFoodCategory.SelectedItem = category;
                    int index = -1;
                    int i = 0;
                    foreach (Category item in cbFoodCategory.Items)
                    {
                        if (item.Id == category.Id)
                        {
                            index = i;
                            break;
                        }
                        i++;
                    }
                    cbFoodCategory.SelectedIndex = index;
                }
            }
            catch { }
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            string name = txbFoodName.Text;
            int idCategory = (cbFoodCategory.SelectedItem as Category).Id;
            float price = (float)nmFoodPrice.Value;
            if (FoodDAO.Instance.InsertFood(name, idCategory, price))
            {
                MessageBox.Show("Thêm món thành công");
                LoadListFood();
                if (insertFood != null)
                    insertFood(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm!");
            }
        }

        private void btnEditFood_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txbFoodID.Text);
            string name = txbFoodName.Text;
            int idCategory = (cbFoodCategory.SelectedItem as Category).Id;
            float price = (float)nmFoodPrice.Value;
            if (FoodDAO.Instance.UpdateFood(id, name, idCategory, price))
            {
                MessageBox.Show("Sửa món thành công");
                LoadListFood();
                if (updateFood != null)
                    updateFood(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi sửa!");
            }
        }

        private void btnDeleteFood_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txbFoodID.Text);
            if (FoodDAO.Instance.DeleteFood(id))
            {
                MessageBox.Show("Xóa món thành công");
                LoadListFood();
                if (deleteFood != null)
                    deleteFood(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi xóa!");
            }
        }

        private void btnViewbill_Click(object sender, EventArgs e)         //Thống kê 
        {
            LoadListBillByDate(dtpkFromDate.Value, dtpkToDate.Value);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            LoadListFood();
        }

        private event EventHandler insertFood;
        public event EventHandler InsertFood
        {
            add { insertFood += value; }
            remove { insertFood -= value; }
        }

        private event EventHandler deleteFood;
        public event EventHandler DeleteFood
        {
            add { deleteFood += value; }
            remove { deleteFood -= value; }
        }

        private event EventHandler updateFood;
        public event EventHandler UpdateFood
        {
            add { updateFood += value; }
            remove { updateFood -= value; }
        }

        //================================================================================================
        //Danh sách danh mục
        private event EventHandler insertCategory;
        public event EventHandler InsertCategory
        {
            add { insertCategory += value; }
            remove { insertCategory -= value; }
        }

        private event EventHandler deleteCategory;
        public event EventHandler DeleteCategory
        {
            add { deleteCategory += value; }
            remove { deleteCategory -= value; }
        }

        private event EventHandler updateCategory;
        public event EventHandler UpdateCategory
        {
            add { updateCategory += value; }
            remove { updateCategory -= value; }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            string name = txtCategoryName.Text;
            if (CategoryDAO.Instance.InsertCategory(name))
            {
                MessageBox.Show("Thêm danh mục thành công");
                LoadCategory();
                LoadCategoryIntoCombobox(cbFoodCategory);
                if (insertCategory != null)
                    insertCategory(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm!");
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txbCategoryID.Text);
            if (CategoryDAO.Instance.DeleteCategory(id))
            {
                MessageBox.Show("Xóa danh mục thành công");
                LoadCategory();
                LoadCategoryIntoCombobox(cbFoodCategory);
                if (deleteCategory != null)
                    deleteCategory(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi xóa!");
            }
        }

        private void btnEditCategory_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txbCategoryID.Text);
            string name = txtCategoryName.Text;
            if (CategoryDAO.Instance.UpdateCategory(id, name))
            {
                MessageBox.Show("Sửa danh mục thành công");
                int rowIndex = dtgvCategory.SelectedCells[0].OwningRow.Index; // Lấy chỉ số dòng được chọn trên DataGridView trước khi load lại danh sách
                //int rowIndex = dtgvCategory.CurrentCell.RowIndex; // Lưu dòng hiện tại
                LoadCategory();
                LoadCategoryIntoCombobox(cbFoodCategory);
                AddCategoryBinding(); // Gán lại Binding

                // Đặt lại dòng được chọn sau khi load lại danh sách
                if (dtgvCategory.Rows.Count > rowIndex)
                    dtgvCategory.Rows[rowIndex].Selected = true;

                if (updateCategory != null)
                    updateCategory(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi sửa!");
            }
        }

        private void btnShowCategory_Click(object sender, EventArgs e)
        {
            LoadCategory();
        }

        private void dtgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dtgvCategory.SelectedCells.Count > 0)
            {
                int id = (int)dtgvCategory.SelectedCells[0].OwningRow.Cells["id"].Value;
                Category category = CategoryDAO.Instance.GetCategoryByID(id);
                txtCategoryName.Text = category.Name;
                txbCategoryID.Text = category.Id.ToString();
            }
        }

        //================================================================================================
        //Danh sách bàn
        private event EventHandler insertTable;
        public event EventHandler InsertTable
        {
            add { insertTable += value; }
            remove { insertTable -= value; }
        }

        private event EventHandler deleteTable;
        public event EventHandler DeleteTable
        {
            add { deleteTable += value; }
            remove { deleteTable -= value; }
        }

        private event EventHandler updateTable;
        public event EventHandler UpdateTable
        {
            add { updateTable += value; }
            remove { updateTable -= value; }
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            string name = txbTableName.Text;
            string status = cbTableStatus.SelectedItem.ToString();
            if (TableDAO.Instance.InsertTable(name))
            {
                MessageBox.Show("Thêm bàn thành công");
                LoadTable();

                if (insertTable != null)
                    insertTable(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm!");
            }
        }

        private void btnDeleteTable_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txbTableID.Text);

            if (TableDAO.Instance.DeleteTable(id))
            {
                MessageBox.Show("Xóa bàn thành công");
                LoadTable();
                if (deleteTable != null)
                    deleteTable(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi xóa!");
            }
        }

        private void btnEditTable_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(txbTableID.Text);
            string name = txbTableName.Text;
            string status = cbTableStatus.SelectedItem.ToString();

            if (TableDAO.Instance.UpdateTable(id, name, status))
            {
                MessageBox.Show("Sửa bàn thành công");
                LoadTable();
                if (updateTable != null)
                    updateTable(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi sửa!");
            }
        }

        private void btnShowTable_Click(object sender, EventArgs e)
        {
            LoadTable();
        }

        private void dtgvTable_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (dtgvTable.SelectedCells.Count > 0)
            //{
            //    int id = (int)dtgvTable.SelectedCells[0].OwningRow.Cells["id"].Value;
            //    Table table = TableDAO.Instance.GetTableByID(id);
            //    //txbTableName.Text = table.Name;
            //    //txbTableID.Text = table.ID.ToString();
            //    //cbTableStatus.SelectedItem = table.Status;
            //    if (table != null)
            //    {
            //        txbTableID.Text = table.ID.ToString();
            //        txbTableName.Text = table.Name;
            //        cbTableStatus.SelectedItem = table.Status;
            //    }
            //}

            if (dtgvTable.SelectedCells.Count > 0)
            {
                int id = (int)dtgvTable.SelectedCells[0].OwningRow.Cells["ID"].Value;
                Table table = TableDAO.Instance.GetTableByID(id);

                if (table != null)
                {
                    txbTableID.Text = table.ID.ToString();
                    txbTableName.Text = table.Name;

                    if (cbTableStatus.Items.Contains(table.Status))
                    {
                        cbTableStatus.SelectedItem = table.Status;
                    }
                    else
                    {
                        cbTableStatus.SelectedIndex = -1;
                    }
                }

            }
        }

        private void btnSearchFood_Click(object sender, EventArgs e)
        {
            foodList.DataSource = FoodDAO.Instance.SearchFoodByName(txbSearchFoodName.Text);
            //foodList.DataSource = SearchFoodByName(txbSearchFoodName.Text);
        }
        //==================================================================================================================================================================
        //Danh sách tài khoản
        private event EventHandler insertAccount;
        public event EventHandler InsertAccount
        {
            add { insertAccount += value; }
            remove { insertAccount -= value; }
        }

        private event EventHandler deleteAccount;
        public event EventHandler DeleteAccount
        {
            add { deleteAccount += value; }
            remove { deleteAccount -= value; }
        }

        private event EventHandler updateAccount;
        public event EventHandler UpdateAccount
        {
            add { updateAccount += value; }
            remove { updateAccount -= value; }
        }

        private void btnShowAccount_Click(object sender, EventArgs e)
        {
            LoadAccount();
        }

        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text;
            string displayName = txtDisplayname.Text;
            int type = Convert.ToInt32(nmAccountType.Value);
            if (AccountDAO.Instance.InsertAccount(userName, displayName, type))
            {
                MessageBox.Show("Thêm tài khoản thành công");
                LoadAccount();
                if (insertAccount != null)
                    insertAccount(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Có lỗi khi thêm!");
            }
        }

        private void btnEditAccount_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text.Trim();
            string displayName = txtDisplayname.Text.Trim();
            int type = Convert.ToInt32(nmAccountType.Value);
            Console.WriteLine("UserName cần sửa: " + userName);

            if (AccountDAO.Instance.UpdateAccountInfo(userName, displayName, type))
            {
                MessageBox.Show("Sửa tài khoản thành công!");
                LoadAccount();
                updateAccount?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Không tìm thấy tài khoản hoặc có lỗi khi sửa!");
            }
        }

        private void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text;
            if (loginAccount.UserName.Equals(userName))
            {
                MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!");
                return;
            }

            if (AccountDAO.Instance.DeleteAccount(userName))
            {
                MessageBox.Show("Xóa tài khoản thành công");
                LoadAccount();
                if (updateAccount != null)
                    updateAccount(this, new EventArgs());
            }
            else
            {
                MessageBox.Show("Xóa tài khoản thất bại!");
            }
        }

        //private void dtgvAccount_CellClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (dtgvAccount.SelectedCells.Count > 0)
        //    {
        //        string userName = dtgvAccount.SelectedCells[0].OwningRow.Cells["UserName"].Value.ToString();
        //        Account account = AccountDAO.Instance.GetAccountByUserName(userName);
        //        txtUsername.Text = account.UserName;
        //        txtDisplayname.Text = account.DisplayName;
        //        nmAccountType.Value = account.Type;
        //    }
        //}

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string userName = txtUsername.Text;
            ResetPassword(userName);
        }

        //==================================================================================================================================================================
        //Page danh sách hoá đơn
        private void btnFirstBillPage_Click(object sender, EventArgs e)
        {
            txtPageBill.Text = "1";
            LoadListBillByDate(1);
        }

        private void btnPrevioursBillPage_Click(object sender, EventArgs e)
        {
            int page = Convert.ToInt32(txtPageBill.Text);
            if (page > 1)
                page--;
            txtPageBill.Text = page.ToString();
            LoadListBillByDate(page);
        }

        private void btnLastBillPage_Click(object sender, EventArgs e)
        {
            int sumRecord = BillDAO.Instance.GetNumBillListByDate(dtpkFromDate.Value, dtpkToDate.Value);
            int lastPage = sumRecord / 10;
            if (sumRecord % 10 != 0)
            {
                lastPage++;
            }
            txtPageBill.Text = lastPage.ToString();
            LoadListBillByDate(lastPage);
        }

        private void btnNextBillPage_Click(object sender, EventArgs e)
        {
            //int page = Convert.ToInt32(txtPageBill.Text);
            //int sumRecord = BillDAO.Instance.GetNumBillListByDate(dtpkFromDate.Value, dtpkToDate.Value);
            //if (page < sumRecord)
            //    page++;
            //txtPageBill.Text = page.ToString();
            //LoadListBillByDate(page);
            int page = Convert.ToInt32(txtPageBill.Text);
            int sumRecord = BillDAO.Instance.GetNumBillListByDate(dtpkFromDate.Value, dtpkToDate.Value);
            int recordPerPage = 10; // Số bản ghi trên mỗi trang
            int totalPage = (int)Math.Ceiling((double)sumRecord / recordPerPage); // Tính tổng số trang

            if (page < totalPage) // Giới hạn không vượt quá tổng số trang
            {
                page++;
                txtPageBill.Text = page.ToString();
                LoadListBillByDate(page);
            }
        }

        private void txtPageBill_TextChanged(object sender, EventArgs e)
        {
            dtgvBill.DataSource = BillDAO.Instance.GetBillListByDateAndPage(dtpkFromDate.Value, dtpkToDate.Value, Convert.ToInt32(txtPageBill.Text));
        }

        private void txtPageBill_TextChanged_1(object sender, EventArgs e)
        {
            int page;
            if (!int.TryParse(txtPageBill.Text, out page))
            {
                LoadListBillByDate(page);
            }
        }

        #endregion

        private void x(object sender, EventArgs e)
        {

        }//cái này tui lở tay click ae đừng để ý

        private void tcAdmin_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem tab hiện tại có phải là tab chứa báo cáo không

            if (tcAdmin.SelectedTab == tabPage1)
            {
                LoadReport(dtpkFromDate.Value, dtpkToDate.Value);
            }


        }

        //btnViewbill_MouseEnter
        private void btnViewbill_MouseEnter(object sender, EventArgs e)
        {
            btnViewbill.BackColor = ColorTranslator.FromHtml("#acc6d9");
            btnViewbill.ForeColor = Color.White;
        }

        private void btnViewbill_MouseLeave(object sender, EventArgs e)
        {
            btnViewbill.BackColor = Color.LightGreen;
            btnViewbill.ForeColor = Color.FromArgb(64, 64, 64);
        }

        //btnFirstBillPage_MouseEnter
        private void btnFirstBillPage_MouseEnter(object sender, EventArgs e)
        {
            //191, 87, 122
            btnFirstBillPage.BackColor = Color.OrangeRed;
            btnFirstBillPage.ForeColor = Color.White;

        }
        private void btnFirstBillPage_MouseLeave(object sender, EventArgs e)
        {
            btnFirstBillPage.BackColor = Color.FromArgb(191, 87, 122);
            btnFirstBillPage.ForeColor = Color.White;
        }

        //btnPrevioursBillPage_MouseEnter
        private void btnPrevioursBillPage_MouseEnter(object sender, EventArgs e)
        {
            btnPrevioursBillPage.BackColor = Color.OrangeRed;
            btnPrevioursBillPage.ForeColor = Color.White;
        }
        private void btnPrevioursBillPage_MouseLeave(object sender, EventArgs e)
        {
            btnPrevioursBillPage.BackColor = Color.FromArgb(191, 87, 122);
            btnPrevioursBillPage.ForeColor = Color.White;
        }

        //btnLastBillPage_MouseEnter
        private void btnLastBillPage_MouseEnter(object sender, EventArgs e)
        {
            btnLastBillPage.BackColor = Color.OrangeRed;
            btnLastBillPage.ForeColor = Color.White;
        }

        private void btnLastBillPage_MouseLeave(object sender, EventArgs e)
        {
            btnLastBillPage.BackColor = Color.FromArgb(191, 87, 122);
            btnLastBillPage.ForeColor = Color.White;
        }

        //btnNextBillPage_MouseEnter
        private void btnNextBillPage_MouseEnter(object sender, EventArgs e)
        {
            btnNextBillPage.BackColor = Color.OrangeRed;
            btnNextBillPage.ForeColor = Color.White;
        }
        private void btnNextBillPage_MouseLeave(object sender, EventArgs e)
        {
            btnNextBillPage.BackColor = Color.FromArgb(191, 87, 122);
            btnNextBillPage.ForeColor = Color.White;
        }

        //btnAddFood_MouseEnter
        private void btnAddFood_MouseEnter(object sender, EventArgs e)
        {
            btnAddFood.BackColor = Color.MediumPurple;
            btnAddFood.ForeColor = Color.Black;
        }

        private void btnAddFood_MouseLeave(object sender, EventArgs e)
        {
            btnAddFood.BackColor = Color.LightBlue;
            btnAddFood.ForeColor = Color.Black;
        }

        //btnEditFood_MouseEnter
        private void btnEditFood_MouseEnter(object sender, EventArgs e)
        {
            btnEditFood.BackColor = Color.MediumPurple; // Khi hover
            btnEditFood.ForeColor = Color.Black;
        }

        private void btnEditFood_MouseLeave(object sender, EventArgs e)
        {
            btnEditFood.BackColor = Color.Chartreuse; // Khi rời chuột
            btnEditFood.ForeColor = Color.Black;
        }

        //btnDeleteFood_MouseEnter
        private void btnDeleteFood_MouseEnter(object sender, EventArgs e)
        {
            btnDeleteFood.BackColor = Color.MediumPurple;
            btnDeleteFood.ForeColor = Color.Black;
        }

        private void btnDeleteFood_MouseLeave(object sender, EventArgs e)
        {
            btnDeleteFood.BackColor = Color.Coral;
            btnDeleteFood.ForeColor = Color.Black;
        }

        //btnShowFood_MouseEnter là button1
        private void btnShowFood_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.MediumPurple;
            button1.ForeColor = Color.Black;
        }

        private void btnShowFood_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.Khaki;
            button1.ForeColor = Color.Black;
        }

        //btnSearchFood_MouseEnter
        private void btnSearchFood_MouseEnter(object sender, EventArgs e)
        {
            btnSearchFood.BackColor = ColorTranslator.FromHtml("#bc5689");
            btnSearchFood.ForeColor = Color.Black;
        }

        private void btnSearchFood_MouseLeave(object sender, EventArgs e)
        {
            btnSearchFood.BackColor = Color.Transparent;
            btnSearchFood.ForeColor = Color.Black;
        }

        // btnAddCategory
        private void btnAddCategory_MouseEnter(object sender, EventArgs e)
        {
            btnAddCategory.BackColor = Color.MediumPurple;
            btnAddCategory.ForeColor = Color.Black;
        }

        private void btnAddCategory_MouseLeave(object sender, EventArgs e)
        {
            btnAddCategory.BackColor = Color.LightBlue;
            btnAddCategory.ForeColor = Color.Black;
        }

        // btnEditCategory
        private void btnEditCategory_MouseEnter(object sender, EventArgs e)
        {
            btnEditCategory.BackColor = Color.MediumPurple;
            btnEditCategory.ForeColor = Color.Black;
        }

        private void btnEditCategory_MouseLeave(object sender, EventArgs e)
        {
            btnEditCategory.BackColor = Color.Chartreuse;
            btnEditCategory.ForeColor = Color.Black;
        }

        // btnDeleteCategory
        private void btnDeleteCategory_MouseEnter(object sender, EventArgs e)
        {
            btnDeleteCategory.BackColor = Color.MediumPurple;
            btnDeleteCategory.ForeColor = Color.Black;
        }

        private void btnDeleteCategory_MouseLeave(object sender, EventArgs e)
        {
            btnDeleteCategory.BackColor = Color.Coral;
            btnDeleteCategory.ForeColor = Color.Black;
        }

        // btnShowCategory
        private void btnShowCategory_MouseEnter(object sender, EventArgs e)
        {
            btnShowCategory.BackColor = Color.MediumPurple;
            btnShowCategory.ForeColor = Color.Black;
        }

        private void btnShowCategory_MouseLeave(object sender, EventArgs e)
        {
            btnShowCategory.BackColor = Color.Khaki;
            btnShowCategory.ForeColor = Color.Black;
        }

        // btnAddTable
        private void btnAddTable_MouseEnter(object sender, EventArgs e)
        {
            btnAddTable.BackColor = Color.MediumPurple;
            btnAddTable.ForeColor = Color.Black;
        }

        private void btnAddTable_MouseLeave(object sender, EventArgs e)
        {
            btnAddTable.BackColor = Color.LightBlue;
            btnAddTable.ForeColor = Color.Black;
        }

        // btnEditTable
        private void btnEditTable_MouseEnter(object sender, EventArgs e)
        {
            btnEditTable.BackColor = Color.MediumPurple;
            btnEditTable.ForeColor = Color.Black;
        }

        private void btnEditTable_MouseLeave(object sender, EventArgs e)
        {
            btnEditTable.BackColor = Color.Chartreuse;
            btnEditTable.ForeColor = Color.Black;
        }

        // btnDeleteTable
        private void btnDeleteTable_MouseEnter(object sender, EventArgs e)
        {
            btnDeleteTable.BackColor = Color.MediumPurple;
            btnDeleteTable.ForeColor = Color.Black;
        }

        private void btnDeleteTable_MouseLeave(object sender, EventArgs e)
        {
            btnDeleteTable.BackColor = Color.Coral;
            btnDeleteTable.ForeColor = Color.Black;
        }

        // btnShowTable
        private void btnShowTable_MouseEnter(object sender, EventArgs e)
        {
            btnShowTable.BackColor = Color.MediumPurple;
            btnShowTable.ForeColor = Color.Black;
        }

        private void btnShowTable_MouseLeave(object sender, EventArgs e)
        {
            btnShowTable.BackColor = Color.Khaki;
            btnShowTable.ForeColor = Color.Black;
        }

        // btnAddAccount
        private void btnAddAccount_MouseEnter(object sender, EventArgs e)
        {
            btnAddAccount.BackColor = Color.MediumPurple;
            btnAddAccount.ForeColor = Color.Black;
        }

        private void btnAddAccount_MouseLeave(object sender, EventArgs e)
        {
            btnAddAccount.BackColor = Color.LightBlue;
            btnAddAccount.ForeColor = Color.Black;
        }

        // btnEditAccount
        private void btnEditAccount_MouseEnter(object sender, EventArgs e)
        {
            btnEditAccount.BackColor = Color.MediumPurple;
            btnEditAccount.ForeColor = Color.Black;
        }

        private void btnEditAccount_MouseLeave(object sender, EventArgs e)
        {
            btnEditAccount.BackColor = Color.Chartreuse;
            btnEditAccount.ForeColor = Color.Black;
        }

        // btnDeleteAccount
        private void btnDeleteAccount_MouseEnter(object sender, EventArgs e)
        {
            btnDeleteAccount.BackColor = Color.MediumPurple;
            btnDeleteAccount.ForeColor = Color.Black;
        }

        private void btnDeleteAccount_MouseLeave(object sender, EventArgs e)
        {
            btnDeleteAccount.BackColor = Color.Coral;
            btnDeleteAccount.ForeColor = Color.Black;
        }

        // btnShowAccount
        private void btnShowAccount_MouseEnter(object sender, EventArgs e)
        {
            btnShowAccount.BackColor = Color.MediumPurple;
            btnShowAccount.ForeColor = Color.Black;
        }

        private void btnShowAccount_MouseLeave(object sender, EventArgs e)
        {
            btnShowAccount.BackColor = Color.Khaki;
            btnShowAccount.ForeColor = Color.Black;
        }

        private void btnResetPassword_MouseEnter(object sender, EventArgs e)
        {
            btnResetPassword.BackColor = Color.Plum;
            btnResetPassword.ForeColor = Color.Black;
        }

        private void btnResetPassword_MouseLeave(object sender, EventArgs e)
        {
            btnResetPassword.BackColor = Color.LightPink;
            btnResetPassword.ForeColor = Color.Black;
        }
    }
}


