using KatmanliMimari_NtierDesign.DataLayer_Tekrar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NtierDesign.BusinessLayer_Tekrar
{
    public class Cls_Product
    {
        public int productID { get; set; }

        //kapsülleme = encapsulation 
        private string _ProductName { get; set; }
        public string ProductName { 
            get { return _ProductName; }
            set { _ProductName = value.ToUpper();  }
        }


        private int _UnitsInStock { get; set; }
        public int UnitsInStock { 
            get {return _UnitsInStock;}
            set {
                if (value >0)
                {
                    _UnitsInStock = value;
                }
                else
                {
                    _UnitsInStock = Math.Abs(value);
                }
                //burada demek istiyorki; girilen değer 0'dan büyükse o değeri getir.
                //else de ise _unitsınstock değerini Math.Abs formülüyle + ya çevir dedi.
            }
        }

        //kapsülleme böyle yapılır.
        private decimal _UnitPrice { get; set; }
        public decimal UnitPrice { 
            get { return _UnitPrice; } 
            set {
                if (value >0)
                {
                    _UnitPrice = value;
                }
                else
                {
                    _UnitPrice = Math.Abs(value);     //Bu formülle artık girilen fiyatlar -ın hepsi + olarak girilecek.
                }
            }
        }
        private int _CategoryID { get; set; }
        public int CategoryID { 
            get { return _CategoryID; }
            set { _CategoryID = value; }
        }


        public int _SupplierID { get; set; }
        public int SupplierID {
            get { return _SupplierID; }
            set { _SupplierID = value; } 
        }


        public bool Save()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("insert into Products (ProductName,UnitsInStock,UnitPrice,CategoryID,SupplierID) values (@ProductName,@UnitsInStock,@UnitPrice,@CategoryID,@SupplierID)",sqlConnection);

                sqlCommand.Parameters.AddWithValue("@ProductName", _ProductName);   //kapsülleme yaptığımız propertylerde _ çizgili olanı alcaz. çünkü kayıtlar sette olan veriyle çalışıyor.
                sqlCommand.Parameters.AddWithValue("@UnitsInStock", _UnitsInStock);
                sqlCommand.Parameters.AddWithValue("@UnitPrice",_UnitPrice);
                sqlCommand.Parameters.AddWithValue("@CategoryID",_CategoryID);
                sqlCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);


                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();

                return true ;

            }
            catch (Exception)
            {
                return false;

            }

        }



        public SqlDataReader Select()           //productList'i listview'e basan metod
        {
            
                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("select * from VW_ProductList", sqlConnection);

                sqlConnection.Open();

                //SqlDateReader'ı nesne oluşturdum ve ExecuteReader ile çağırdım.
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

                return sqlDataReader;
        }       



       public SqlDataReader Select(string Text)         //arama yapıldığında buradan select yapacak-metod overload
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from VW_ProductList where ProductName like      '%"+ Text +"%'", sqlConnection);       // arama yaparken like '%te%' yapmam gerekiyordu. dinamik yapmak için '%"+ Text +"%' yapmam gerekiyor.

            sqlConnection.Open();

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            return sqlDataReader;
        }

        public SqlDataReader Sort(string Text)               //sıralama yapıldığında bu metodu kullanacak.
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from VW_ProductList order by " + Text, sqlConnection); //order by arası boşluk. text cmb_sorttan ne gelirse ona göre sıralaycak.

            sqlConnection.Open();

            //SqlDateReader'ı nesne oluşturdum ve ExecuteReader ile çağırdım.
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            return sqlDataReader;

        }


        public bool Update()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("update Products set ProductName=@ProductName, UnitsInStock=@UnitsInStock, UnitPrice=@UnitPrice, CategoryID=@CategoryID, SupplierID=@SupplierID where ProductID=@ProductID", sqlConnection);

                sqlCommand.Parameters.AddWithValue("@ProductName", _ProductName);   
                sqlCommand.Parameters.AddWithValue("@UnitsInStock", _UnitsInStock);
                sqlCommand.Parameters.AddWithValue("@UnitPrice", _UnitPrice);
                sqlCommand.Parameters.AddWithValue("@CategoryID", _CategoryID);
                sqlCommand.Parameters.AddWithValue("@SupplierID", _SupplierID);
                sqlCommand.Parameters.AddWithValue("@ProductID", productID);

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();

                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public string Delete()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("delete from Products where ProductID=@ProductID", sqlConnection);

               
                sqlCommand.Parameters.AddWithValue("@ProductID", productID);

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();

                return "Başarılı";
            }
            catch (Exception)
            {

                return "HATA";
            }
        }

     

        public static SqlDataReader ProductDetail(int productID)
        {
        
            SqlConnection sqlConnection = Connection.Connect;
            SqlCommand sqlCommand = new SqlCommand("select * from VW_ProductDetails where ProductID=@ProductID", sqlConnection);

            sqlCommand.Parameters.AddWithValue("@ProductID", productID);

            sqlConnection.Open();

            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            return sqlDataReader;
        }

        public int FindID(string ProductName)      //Ürün adı alıp ID döndürüyorum.
        {
      
            var sqlConnection = Connection.Connect;
            var sqlCommand = new SqlCommand("select ProductID from Products where ProductName=@ProductName", sqlConnection);

            sqlCommand.Parameters.AddWithValue("@ProductName", ProductName);

            sqlConnection.Open();

            var sqlDataReader = sqlCommand.ExecuteReader();
            sqlDataReader.Read();
            var productID = Convert.ToInt32(sqlDataReader[0]);

            sqlConnection.Close();
            return productID;

        }





    }
}
