using QuanLyQuanCafe.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyQuanCafe.DAO
{
    public class BillInfoDAO
    {
        private static BillInfoDAO instance;
        public static BillInfoDAO Instance
        {
            get
            {
                if (instance == null) instance = new BillInfoDAO();
                return BillInfoDAO.instance;
            }
            private set
            {
                BillInfoDAO.instance = value;
            }
        }
        private BillInfoDAO() { }

        //Xóa BillInfo theo idFood
        public void DeleteBillInfoByFoodID(int id)
        {
            DataProvider.Instance.ExcuteNonQuery("DELETE dbo.BillInfo WHERE idFood = " + id);
        }
        //Xóa BillInfo theo idBill
        public void DeleteBillInfoByBillID(int id)
        {
            DataProvider.Instance.ExcuteNonQuery("DELETE dbo.BillInfo WHERE idBill = " + id);
        }
        //Xóa BillInfo theo idTable
        public void DeleteBillInfoByTableID(int id)
        {
            DataProvider.Instance.ExcuteNonQuery("DELETE dbo.BillInfo WHERE idBill IN (SELECT id FROM dbo.Bill WHERE idTable = " + id + ")");
        }
        //Lấy danh sách BillInfo theo idBill
        public List<BillInfo> GetListBillInfo(int id)
        {
            List<BillInfo> listBillInfo = new List<BillInfo>();
            DataTable data = DataProvider.Instance.ExcuteQuery("SELECT * FROM dbo.BillInfo WHERE idBill = " + id);
            foreach (DataRow item in data.Rows)
            {
                BillInfo info = new BillInfo(item);
                listBillInfo.Add(info);
            }
            return listBillInfo;
        }

        public void InsertBillInfo(int idBill, int idFood, int count)
        {
            DataProvider.Instance.ExcuteNonQuery("EXEC USP_InsertBillInfo @idBill , @idFood , @count", new object[] { idBill, idFood, count });
        }
    }
}
