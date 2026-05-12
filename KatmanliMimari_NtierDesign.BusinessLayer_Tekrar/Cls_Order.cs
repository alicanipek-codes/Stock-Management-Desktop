using KatmanliMimari_NtierDesign.DataLayer_Tekrar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NtierDesign.BusinessLayer_Tekrar
{
    public class Cls_Order
    {
        public int EmployeeID { get; set; }

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public byte Save()
        {
            try
            {   
                SqlConnection sqlConnection = Connection.Connect;

               // sipariş girişini yeni tablo açarak devam ettiriyoruz.
               //yeni kayıt attık ve iakademi46_orders tablosuna kayıtlar geliyor.

                SqlCommand sqlCommand = new SqlCommand("insert into İakademi46_Orders values (@EmployeeID,@ProductID,@Quantity)", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                sqlCommand.Parameters.AddWithValue("@ProductID", ProductID);
                sqlCommand.Parameters.AddWithValue("@Quantity", Quantity);


                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                

                return 1;

            }
            catch (Exception)
            {
                return 0;

            }

        }

        public SqlDataReader Select()
        {
            
                SqlConnection sqlConnection =Connection.Connect;
                SqlCommand sqlCommand = new SqlCommand("select * from VW_OrderList",sqlConnection);

                sqlConnection.Open();

                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

                return sqlDataReader;
            
        }

    }
}
