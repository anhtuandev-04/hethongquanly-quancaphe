using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyQuanCafe.DTO;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QuanLyQuanCafe.DAO
{
    public class TableDAO
    {
        private static TableDAO instance;
        public static int TableWidth = 90;
        public static int TableHeight = 90;
        public static TableDAO Instance
        {
            get
            {
                if (instance == null) instance = new TableDAO();
                return TableDAO.instance;
            }
            private set
            {
                TableDAO.instance = value;
            }
        }
        private TableDAO() { }

        public void SwitchTable(int id1, int id2)
        {
            string query = "exec USP_SwitchTable @idTable1 =" + id1 + ", @idTable2 =" + id2;
            DataProvider.Instance.ExcuteQuery(query, new object[] { id1, id2 });

            //string query = "USP_SwitchTable @idTable1 , @idTable2";
            //DataProvider.Instance.ExcuteQuery(query, new object[] { id1, id2 });
            //string query = "USP_SwitchTable @idTable1 , @idTable2";
            var result = DataProvider.Instance.ExcuteQuery(query, new object[] { id1, id2 });
            if (result == null || result.Rows.Count == 0)
            {
                MessageBox.Show("Thực thi thủ tục chuyển bàn thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            LoadTableList();
            // Sau khi chuyển bàn, cập nhật màu sắc của các bàn

        }

        public List<Table> LoadTableList()
        {
            List<Table> tableList = new List<Table>();

            DataTable data = DataProvider.Instance.ExcuteQuery("USP_GetTablelist_1");
            foreach (DataRow item in data.Rows)
            {
                Table table = new Table(item);
                tableList.Add(table);
            }
            return tableList;
        }

        public Table GetTableByID(int id)
        {
            Table table = null;
            string query = "SELECT * FROM dbo.TableFood WHERE id = " + id;
            DataTable data = DataProvider.Instance.ExcuteQuery(query);
            foreach (DataRow item in data.Rows)
            {
                table = new Table(item);
                return table;
            }
            return table;
        }

        public bool InsertTable(string name)
        {
            // Kiểm tra xem tên bàn đã tồn tại chưa
            string checkQuery = "SELECT COUNT(*) FROM TableFood WHERE name = @name";
            int count = (int)DataProvider.Instance.ExcuteScalar(checkQuery, new object[] { name });

            if (count > 0)
            {
                MessageBox.Show("Tên bàn đã tồn tại, vui lòng nhập tên khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string query = string.Format("INSERT dbo.TableFood ( name ) VALUES  ( N'{0}')", name);
            int result = DataProvider.Instance.ExcuteNonQuery(query);

            return result > 0;
        }

        //public bool UpdateTable(int id, string name)
        //{
        //    string query = string.Format("UPDATE dbo.TableFood SET name = N'{0}' WHERE id = {1}", name, id);
        //    int result = DataProvider.Instance.ExcuteNonQuery(query);
        //    return result > 0;
        //}
        public bool UpdateTable(int id, string name, string status)
        {
            // Kiểm tra xem có bàn khác có cùng tên không
            string checkQuery = "SELECT COUNT(*) FROM TableFood WHERE name = @name AND id != @id";
            int count = (int)DataProvider.Instance.ExcuteScalar(checkQuery, new object[] { name, id });

            if (count > 0)
            {
                MessageBox.Show("Tên bàn đã tồn tại, vui lòng nhập tên khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string query = "UPDATE dbo.TableFood SET name = @name , status = @status WHERE id = @id";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { name, status, id });
            return result > 0;
        }

        public bool DeleteTable(int id)
        {
            //BillInfoDAO.Instance.DeleteBillInfoByTableID(id);
            //string query = string.Format("DELETE dbo.TableFood WHERE id = {0}", id);
            //int result = DataProvider.Instance.ExcuteNonQuery(query);
            //return result > 0;

            // Kiểm tra xem bàn có hóa đơn chưa thanh toán không
            string checkBillQuery = "SELECT COUNT(*) FROM Bill WHERE idTable = @id AND status = 0";
            int count = (int)DataProvider.Instance.ExcuteScalar(checkBillQuery, new object[] { id });

            if (count > 0)
            {
                MessageBox.Show("Bàn này đang có hóa đơn chưa thanh toán, không thể xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Nếu không có hóa đơn nào chưa thanh toán thì xóa
            BillInfoDAO.Instance.DeleteBillInfoByTableID(id);
            string query = "DELETE dbo.TableFood WHERE id = @id";
            int result = DataProvider.Instance.ExcuteNonQuery(query, new object[] { id });
            return result > 0;

        }

    }
}
