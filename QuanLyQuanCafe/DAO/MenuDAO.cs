using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyQuanCafe.DTO;
using WinFormsMenu = System.Windows.Forms.Menu;  // Alias cho Menu của WinForms

namespace QuanLyQuanCafe.DAO
{
    public class MenuDAO
    {
        private static MenuDAO instance;
        public static MenuDAO Instance
        {
            get
            {
                if (instance == null) instance = new MenuDAO();
                return MenuDAO.instance;
            }
            private set
            {
                MenuDAO.instance = value;
            }
        }
        private MenuDAO() { }

        public List<FoodMenu> GetListMenuByTable(int id)
        {
            List<FoodMenu> listMenu = new List<FoodMenu>();
            string query1 = "select f.name, bi.count, f.price, f.price*bi.count as totalPrice from dbo.BillInfo as bi, dbo.Bill as b, dbo.Food as f where bi.idBill = b.id and bi.idFood = f.id and b.status = 0 and b.idTable = " + id;
            //string query2 = "SELECT f.name, bi.count, f.price, f.price*bi.count AS totalPrice FROM dbo.Food AS f, dbo.Bill AS b, dbo.BillInfo AS bi WHERE f.id = bi.idFood AND b.id = bi.idBill AND b.status = 0 AND b.idTable = " + id;
            DataTable data = DataProvider.Instance.ExcuteQuery(query1);

            foreach (DataRow item in data.Rows)
            {
                FoodMenu menu = new FoodMenu(item);
                listMenu.Add(menu);
            }
            return listMenu;
        }
    }
}
