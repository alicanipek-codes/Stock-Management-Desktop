using KatmanliMimari_NtierDesign.BusinessLayer_Tekrar;
using KatmanliMimari_NtierDesign.TypeLayer_Tekrar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Employee
{
    public partial class FrmEmployee_RUD : Form
    {
        public FrmEmployee_RUD()
        {
            InitializeComponent();
        }
        
        Cls_Employee cls_Employee = new Cls_Employee();

        int ListViewID = 0; //global değişken bu formdaki her yer buraya erişebilir.

        private void FrmEmployee_RUD_Load(object sender, EventArgs e)
        {
            Fill_Listview();

            lbl_Info.Text = Cls_Common_Message.Info; 
        }

       

        void Fill_Listview()
        {
            
            lst_EmployeeList.Items.Clear();

            SqlDataReader employeeList = cls_Employee.Select();

            while (employeeList.Read())
            {
                ListViewItem listViewItem = new ListViewItem();

                listViewItem.Text = employeeList[0].ToString();
                listViewItem.SubItems.Add(employeeList[2].ToString()+ " "  + employeeList[1].ToString());   //employees tablosunda firstname 2. sırada bu yüzden 2 + 1 yaptık. yani string birleştirme yaptık. ekrana yansıttık.

                lst_EmployeeList.Items.Add(listViewItem); 
            }

        }

                 //listview event click event e tıklandı
        private void lst_EmployeeList_Click(object sender, EventArgs e)
        {

            ListViewID = Convert.ToInt32(lst_EmployeeList.FocusedItem.SubItems[0].Text);

            txt_EmployeeName.Text = lst_EmployeeList.FocusedItem.SubItems[1].Text;
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (ListViewID ==0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);  //listeden seçim yapmadınız mesajı geldi.
            }
            else
            {
                cls_Employee.EmployeeID = ListViewID;          //girdiğimiz ID'yi listview'e gönderdik

                cls_Employee.EmployeeName = txt_EmployeeName.Text;  //classtaki propertyi employename'e gönderdik

                //doğru güncelleme yaptı mı diye kontrol ediyorum

                bool result = cls_Employee.Update();  //classtan update metodunu çağırıyoruz.

                if (result == true)                //update'i yapabiliyorsa
                {

                    Fill_Listview();

                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "update")); //kullanıcıya yapıldı diye mesaj versin

                    txt_EmployeeName.Text = " ";        //temizleme yöntemi
                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "update")); 

                }
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (ListViewID == 0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
            else
            {
                cls_Employee.EmployeeID = ListViewID;

                bool result = cls_Employee.Delete(); 

                if (result==true)
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "delete"));

                    txt_EmployeeName.Text=" ";      

                    Fill_Listview();
                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "delete"));
                }
            }
        }
    }
}
