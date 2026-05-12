using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NtierDesign.DataLayer_Tekrar
{
    public class Connection
    {
        //kendi bilgisayarından bağlandığında bu işlemi yapman yeterli.
        public static SqlConnection Connect
        {
            get
            {   
                SqlConnection sqlConnection = new SqlConnection("Server=ALICAN\\SQLEXPRESS;Trusted_Connection=True;Database=NORTHWND;TrustServerCertificate=True;");

                return sqlConnection;

            }
        }

        //eğer başka bir pc ye bağlanıyorsan aşağıdaki kodu yazman yeterli olacak.

        //  SqlConnection sqlConnection = new SqlConnection("Server=localhost\\SQLEXPRESS;User ID=sa;Password=as;Database=NORTHWND;TrustServerCertificate=True;");

        

    }
}
