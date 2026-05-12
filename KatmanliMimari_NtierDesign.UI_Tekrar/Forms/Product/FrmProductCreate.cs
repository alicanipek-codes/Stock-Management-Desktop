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

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Product
{
    public partial class FrmProductCreate : Form
    {
        public FrmProductCreate()
        {
            InitializeComponent();
        }

        Cls_Product cls_Product = new Cls_Product();

        Cls_Category cls_Category = new Cls_Category();

        Cls_Supplier cls_Supplier = new Cls_Supplier();

        private void btn_Save_Click(object sender, EventArgs e)
        {
            //kullanıcıdan adlığımız bilgileri property lere gönderdik

            cls_Product.ProductName = txt_ProductName.Text;
            cls_Product.UnitsInStock = Convert.ToInt32( txt_UnitsInStock.Text);
            cls_Product.UnitPrice = Convert.ToDecimal(txt_UnitPrice.Text);
            cls_Product.CategoryID =  cls_Category.FindID(cmb_CategoryID.SelectedItem.ToString());      //comboboxta categoryname ler ID leri yakalasın diye metod yazmıştık.onu çağırdık.

            cls_Product.SupplierID = cls_Supplier.FindID_Supplier(cmb_SupplierID.SelectedItem.ToString());      //comboboxta companyname ler ID leri yakalasın diye metod yazmıştık.onu çağırdık.


            // save metodunu başlattık.

            bool answer = cls_Product.Save();
           
            if (answer == true) 
            {
                CleanProperty();

                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "insert")); 
            }
            else
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "insert"));
            }

        }

        //kayıt yapıldıktan sonra temizlenmesi için clean metodu yazıyoruz.
        void CleanProperty()
        {
            txt_ProductName.Text = txt_UnitPrice.Text = txt_UnitsInStock.Text = " ";

            cmb_CategoryID.SelectedIndex = -1;              // -1 comboboxlarda temizleme işlemi yapar.
            cmb_SupplierID.SelectedIndex = -1;

        }

        private void FrmProductCreate_Load(object sender, EventArgs e)
        {
            lbl_Info.Text = Cls_Common_Message.Info;

            //önce aşağıdan comboboxların içini doldurucaz.
            // Daha sonra load ın içine metodları yazarak çağırıcaz.

            Fill_Category_Combobox();
            Fill_Supplier_Combobox();
        }

        void Fill_Category_Combobox()
        {
            cmb_CategoryID.Items.Clear();           // önce cmb_category'nin ıtemslarını temizle

            SqlDataReader categoryList = cls_Category.Select();     //Sqldatareader tipinde categorylist oluştur ve cls.category den select metodu ile çağır.

            while (categoryList.Read())         //categorylist'i while ile dön read ile verileri oku.
            {
                cmb_CategoryID.Items.Add(categoryList[1]);      //cmb_categoryID'nin ıtemslarına categoryList'in 1.kolonunu bas yani adını.
            }

        }

        void Fill_Supplier_Combobox()
        {
           //aynı işlemi supplier Combobox'ına da yap.

            cmb_SupplierID.Items.Clear();       // önce cmb_supplier'nin ıtemslarını temizle

            SqlDataReader supplierList = cls_Supplier.Select();     //Sqldatareader tipinde supplierList oluştur ve cls_Supplier den select metodu ile çağır.

            while (supplierList.Read())             //supplierList'i while ile dön read ile verileri oku.
            {
                cmb_SupplierID.Items.Add(supplierList[1]);          //cmb_SupplierID'nin ıtemslarına supplierList'in 1.kolonunu bas yani adını.
            }
        }



    }
}
