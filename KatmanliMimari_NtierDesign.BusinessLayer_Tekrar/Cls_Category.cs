using KatmanliMimari_NtierDesign.DataLayer_Tekrar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NtierDesign.BusinessLayer_Tekrar
{
    public class Cls_Category
    {

        public int CategoryID { get; set; }

        public string CategoryName { get; set; }


        //aklında olsun bundan sonra CategoryRepository olarak class açacaksın.

        public bool Save () 
        {
            try
            {   //sql connection değişkeni yapıp Connection.Connect ile çağırdık.
                SqlConnection sqlConnection = Connection.Connect;

                //daha sonra SqlCommand ile sorguyu çağırıcaz.
                SqlCommand sqlCommand = new SqlCommand("insert into Categories (CategoryName) values (@CategoryName)",sqlConnection);

                //propertydeki değeri @categoryname değişkenine parameters addwithvalue ile gönderiyorum.
                sqlCommand.Parameters.AddWithValue("@CategoryName", CategoryName);

                sqlConnection.Open();
                sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
                //sqlconnection'ı open ile açıyorum. sqlcommand'ı execute ile veriyi kaydettiriyorum.daha sonra sqlconnection'ı close ile kapattırıyorum. veri close'a gelirse kaydetmiş demektir.

                return true;

            }
            catch (Exception)
            {
                return false;
                
            }

        }

        
        
        public SqlDataReader Select()
            //select metodunda try catch yapmaya gerek yok.
        {
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from Categories",sqlConnection);

            sqlConnection.Open();
           
            //SqlDateReader'ı nesne oluşturdum ve ExecuteReader ile çağırdım.
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            return sqlDataReader;
           
        }

        public bool Update()
        {
            try
            {   //bağlantıyı kurdum(connection)
                SqlConnection sqlConnection = Connection.Connect;

                //sqlcommand ile sorguyu yazdım.
                SqlCommand sqlCommand = new SqlCommand("update Categories set CategoryName=@CategoryName where CategoryID=@CategoryID",sqlConnection);

                //parametreleri göndericem:
                sqlCommand.Parameters.AddWithValue("@CategoryID", CategoryID);
                sqlCommand.Parameters.AddWithValue("@CategoryName",CategoryName);
               
                //bağlantıyı açığ kapattım ve komutu executenonquery yaptım. daha sonra true ile return yaptım.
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

        public bool Delete()
        {
            try
            {
                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("delete from Categories where CategoryID=@CategoryID",sqlConnection);

                sqlCommand.Parameters.AddWithValue("@CategoryID", CategoryID);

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

        
        public int FindID(string CategoryName)      //kategori adı alıp ID döndürüyorum.
        {
            /*
            int CategoryID = 0;
            SqlConnection sqlConnection = Connection.Connect;
            SqlCommand sqlCommand = new SqlCommand("select CategoryID from Categories where CategoryName='" + CategoryName + "'", sqlConnection);

            sqlConnection.Open();
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
 
            while (sqlDataReader.Read())
            {
             // CategoryID = Convert.ToInt32(sqlDataReader["CategoryID"]);
                CategoryID = Convert.ToInt32(sqlDataReader[0]);
            }
            sqlConnection.Close();
            return CategoryID;
            */

            var sqlConnection = Connection.Connect;
            var sqlCommand = new SqlCommand($"SELECT CategoryID FROM Categories WHERE CategoryName = @CategoryName", sqlConnection);

            sqlCommand.Parameters.AddWithValue("@CategoryName", CategoryName);

            sqlConnection.Open();

            var sqlDataReader = sqlCommand.ExecuteReader();
            sqlDataReader.Read();
            var categoryID = Convert.ToInt32(sqlDataReader[0]);

            sqlConnection.Close();
            return categoryID;
            
        }

    }

}
