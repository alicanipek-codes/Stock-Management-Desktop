using KatmanliMimari_NtierDesign.DataLayer_Tekrar;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NtierDesign.BusinessLayer_Tekrar
{
    public class Cls_Employee
    {
        public int EmployeeID { get; set; }

        private string _EmployeeName { get; set; }          //kapsülleme yaptık.
        public string EmployeeName {
            get { return _EmployeeName; }
            set { _EmployeeName = value.ToUpper(); }
        }

        public int Save()
        {
            try
            {
                string[] FirstName_LastName = EmployeeName.Split(' ');      //split ile employee kaydı yaptığımızda firstname'i ve lastname'i ayırarak bize verecek.


                SqlConnection sqlConnection = Connection.Connect;


                SqlCommand sqlCommand = new SqlCommand("insert into Employees (FirstName,LastName) values (@FirstName,@LastName)", sqlConnection);


                sqlCommand.Parameters.AddWithValue("@FirstName", FirstName_LastName[0]);    //parametre olarak firstname_lastname'in 0 ıncısını yani ilk kelimesi firstname'i yakalayacak.
                sqlCommand.Parameters.AddWithValue("@LastName", FirstName_LastName[1]);     //parametre olarak firstname_lastname'in 1.sini yani ikinci kelimesi lastname'i yakalayacak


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
            SqlConnection sqlConnection = Connection.Connect;

            SqlCommand sqlCommand = new SqlCommand("select * from Employees", sqlConnection);

            sqlConnection.Open();

            //SqlDateReader'ı nesne oluşturdum ve ExecuteReader ile çağırdım.
            SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();

            return sqlDataReader;

        }

        public bool Update()
        {
            try
            {
                string[] FirstName_LastName = EmployeeName.Split(' ');      //splitle isim soy isim ayıralım

                SqlConnection sqlConnection = Connection.Connect;

                SqlCommand sqlCommand = new SqlCommand("update Employees set LastName=@LastName,FirstName=@FirstName where EmployeeID=@EmployeeID",sqlConnection);

                sqlCommand.Parameters.AddWithValue("@FirstName", FirstName_LastName[0]);    //firstname'i yakala
                sqlCommand.Parameters.AddWithValue("@LastName", FirstName_LastName[1]);     //lastname'i yakala
                sqlCommand.Parameters.AddWithValue("@EmployeeID",EmployeeID);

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

                SqlCommand sqlCommand = new SqlCommand("delete from Employees where EmployeeID=@EmployeeID", sqlConnection);

              
                sqlCommand.Parameters.AddWithValue("@EmployeeID", EmployeeID);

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

        public int FindID(string FirstNameLastName)      //Kullanıcı adı alıp ID döndürüyorum.
        {
            string[] FirstName_LastName = FirstNameLastName.Split(' ');


            var sqlConnection = Connection.Connect;
            var sqlCommand = new SqlCommand("SELECT EmployeeID FROM Employees where FirstName=@FirstName and  Lastname=@Lastname", sqlConnection);

            sqlCommand.Parameters.AddWithValue("@FirstName", FirstName_LastName[0]);
            sqlCommand.Parameters.AddWithValue("@Lastname", FirstName_LastName[1]);

            sqlConnection.Open();

            var sqlDataReader = sqlCommand.ExecuteReader();
            sqlDataReader.Read();
            var employeeID = Convert.ToInt32(sqlDataReader[0]);

            sqlConnection.Close();
            return employeeID;

        }

    }
}
