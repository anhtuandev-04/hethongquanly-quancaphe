using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyQuanCafe.DTO
{
    public class Bill
    {
        private int id;
        private DateTime? dateCheckIn;
        private DateTime? dateCheckOut;
        private int status;
        private int discount;
        private float totalPrice;
        public Bill(int id, DateTime? dateCheckIn, DateTime? dateCheckOut, int status, int discount = 0, float TotalPrice = 0)
        {
            this.ID = id;
            this.DateCheckIn = dateCheckIn;
            this.DateCheckOut = dateCheckOut;
            this.Status = status;
            this.Discount = discount;
            this.TotalPrice = totalPrice;
        }

        public Bill(DataRow row)
        {
            this.ID = (int)row["id"]; // Truy xuất cột 'id'

            // Đảm bảo truy xuất đúng cột 'DateCheckIn'
            this.DateCheckIn = row["DateCheckIn"] == DBNull.Value ? null : (DateTime?)row["DateCheckIn"];

            // Đảm bảo truy xuất đúng cột 'DateCheckOut'
            //var dateCheckOutTemp = row["DateCheckOut"];
            //if(dateCheckOutTemp.ToString() != "NULL")
            //{
            //    this.DateCheckOut = (DateTime?)dateCheckOutTemp;
            //}
            //this.DateCheckOut = dateCheckOutTemp == DBNull.Value ? null : (DateTime?)dateCheckOutTemp;
            this.DateCheckOut = row["DateCheckOut"] == DBNull.Value ? (DateTime?)null : (DateTime?)row["DateCheckOut"];

            this.Status = (int)row["status"]; // Truy xuất cột 'status'
            //this.Discount = (int)row["discount"]; // Truy xuất cột 'discount'
            this.Discount = row["discount"] == DBNull.Value ? 0 : Convert.ToInt32(row["discount"]);
            //this.TotalPrice = (float)Convert.ToDouble(row["totalPrice"].ToString()); // Truy xuất cột 'totalPrice'
            try
            {
                this.TotalPrice = row["totalPrice"] == DBNull.Value ? 0 : Convert.ToSingle(row["totalPrice"]);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi chuyển đổi totalPrice: {ex.Message}");
                this.TotalPrice = 0; // Gán giá trị mặc định nếu có lỗi
            }
        }
        public int ID { get => id; set => id = value; }
        public DateTime? DateCheckIn { get => dateCheckIn; set => dateCheckIn = value; }
        public DateTime? DateCheckOut { get => dateCheckOut; set => dateCheckOut = value; }
        public int Status { get => status; set => status = value; }
        public int Discount { get => discount; set => discount = value; }
        public float TotalPrice { get => totalPrice; set => totalPrice = value; }
    }
}
