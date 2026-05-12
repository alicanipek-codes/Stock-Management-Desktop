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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Product
{
    public partial class FrmProduct_RUD : Form
    {
        public FrmProduct_RUD()
        {
            InitializeComponent();
        }

        Cls_Product cls_Product = new Cls_Product();

        Cls_Category cls_Category = new Cls_Category();

        Cls_Supplier cls_Supplier = new Cls_Supplier();

        private void FrmProduct_RUD_Load(object sender, EventArgs e)
        {
            Fill_Listview("load");            //load parametresi göndereceğim için formun load'ında parametreyi ekleyelim.
            Fill_Sort_Combobox();
            Fill_Category_Combobox();
            Fill_Supplier_Combobox();
          
            lbl_Info.Text = Cls_Common_Message.Info;
        }

        void Fill_Listview(string Text)             //önce listview'e parametre gelsin.
        {
            lst_ProductList.Items.Clear();

            SqlDataReader productList;              //productList'i dışarıda tanımlayalım.

            int count = 0;          //count'u 0 olarak tanımladım.

            if (Text == "load")               //buraya gelen text load'sa select sorgusunu yapsın. ama diğer kısımlar if'in içinde olduğu için kızarıcak. bu yüzden  sqldatareader tipinde productList olsun yani.
            {
                productList = cls_Product.Select();
            }
            else if (Text == "TextChanged")
            {   //arama-search yapacağımız yer
                productList = cls_Product.Select(txt_Search.Text);         //arama yaptığımızda bir select metodu çağırsın. içine de arama kısmına ne yazarsak onu versin.
            }
            else
            {
                //sıralama combobox-sort

                productList = cls_Product.Sort(Text);         //buraya da sıralama yapılacak sort metodu gelsin.
            }

            while (productList.Read())
            {
                count++;                        //her while döndürdüğünde count'u arttır.
                ListViewItem listViewItem = new ListViewItem();

                listViewItem.Text = productList[0].ToString();              //1. kolon
                listViewItem.SubItems.Add(productList[1].ToString());       //2. kolon    
                listViewItem.SubItems.Add(productList[2].ToString());       //3. kolon
                listViewItem.SubItems.Add(productList[3].ToString());       //4.kolon   
                listViewItem.SubItems.Add(productList[4].ToString());       //5. kolon
                listViewItem.SubItems.Add(productList[5].ToString());       //6. kolon

                lst_ProductList.Items.Add(listViewItem);
            }
            lbl_Count.Text = count.ToString() + " ADET ÜRÜN VAR";              //countlabel'ına bas.

        }

        int ListviewID = 0;

        private void lst_ProductList_Click(object sender, EventArgs e)
        {
            ListviewID = Convert.ToInt32(lst_ProductList.FocusedItem.SubItems[0].Text);

            txt_ProductName.Text = lst_ProductList.FocusedItem.SubItems[1].Text;

            txt_UnitsInStock.Text = lst_ProductList.FocusedItem.SubItems[2].Text;

            txt_UnitPrice.Text = lst_ProductList.FocusedItem.SubItems[3].Text;
            
            cmb_CategoryID.Text = lst_ProductList.FocusedItem.SubItems[4].Text;

            cmb_SupplierID.Text = lst_ProductList.FocusedItem.SubItems[5].Text;
                
        }

        
        private void btn_Update_Click(object sender, EventArgs e)
        {
            int degisken = ListviewID;

            if (ListviewID == 0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
            else
            {
                cls_Product.productID = ListviewID;

                cls_Product.ProductName = txt_ProductName.Text;

                cls_Product.UnitsInStock = Convert.ToInt32(txt_UnitsInStock.Text);

                cls_Product.UnitPrice = Convert.ToDecimal(txt_UnitPrice.Text);

                cls_Product.CategoryID = cls_Category.FindID(cmb_CategoryID.SelectedItem.ToString()); //silinmiş kayıtlar olabilir selectedıtem olacak ve bunu bir metodla yakalayacak. cls_category'den findID metodu.
                cls_Product.SupplierID = cls_Supplier.FindID_Supplier(cmb_SupplierID.SelectedItem.ToString());  
                //cls_supplier dan FinIDSupplierID metodu

                bool result = cls_Product.Update();

                if (result == true)
                {
                    Clear();
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "update"));
                    Fill_Listview("load");
                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "update"));
                }

            }
        }   

        void Clear()
        {
            txt_ProductName.Text = txt_UnitsInStock.Text = txt_UnitPrice.Text =  " ";

            cmb_CategoryID.SelectedIndex = cmb_SupplierID.SelectedIndex = -1;
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
            else
            {
                cls_Product.productID = ListviewID;

                string result = cls_Product.Delete();

                if (result == "Başarılı")
                {
                    Clear();
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "delete"));
                    Fill_Listview("load");      //listview'i silince çağırsın.
                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "delete"));
                }
            }

        }

        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            Fill_Listview("TextChanged");
        }

        void Fill_Sort_Combobox()
        {
            cmb_Sort.Items.Add("İsme Göre Sırala A-Z");
            cmb_Sort.Items.Add("İsme Göre Sırala Z-A");
            cmb_Sort.Items.Add("Fiyata Göre Artan");
            cmb_Sort.Items.Add("Fiyata Göre Azalan");
            cmb_Sort.Items.Add("Stoğa Göre Artan");
            cmb_Sort.Items.Add("Stoğa Göre Azalan");
        }

        private void cmb_Sort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_Sort.Text== "İsme Göre Sırala A-Z")
            {
                Fill_Listview("ProductName");   //if else yaptık. eğer ada göre sırala a-z ise listview'i bas. productName'i al oldu. çünkü listview string gelen text değerini alacak. sort metodunda yazdığımız + text değeri sıralamada onu yakalayacak.
            }
            else if (cmb_Sort.Text == "İsme Göre Sırala Z-A")
            {
                Fill_Listview("ProductName desc");
            }
            else if (cmb_Sort.Text== "Fiyata Göre Artan")
            {
                Fill_Listview("UnitPrice");
            }
            else if (cmb_Sort.Text == "Fiyata Göre Azalan")
            {
                Fill_Listview("UnitPrice desc");
            }
            else if (cmb_Sort.Text== "Stoğa Göre Artan")
            {
                Fill_Listview("UnitsInStock");
            }
            else if (cmb_Sort.Text == "Stoğa Göre Azalan")
            {
                Fill_Listview("UnitsInStock desc");
            }
            else
            {
                Fill_Listview("ProductID");         //hiçbir if'e girmezse productID'ye göre sıralasın

            }

        }

        void Fill_Category_Combobox()
        {

            cmb_CategoryID.Items.Clear();

            SqlDataReader categoryList = cls_Category.Select();

            while (categoryList.Read())
            {
                cmb_CategoryID.Items.Add(categoryList[1]);
            }

            //product_rud da bulunan cmb_categoryID combobox'ını doldurmak için önce içini temizledik. daha sonra cls_category den select ile çağırdık. while ile döndürüp categoryList'in 2. kolonunu bastık.
        }

        void Fill_Supplier_Combobox()
        {
            cmb_SupplierID.Items.Clear();

            SqlDataReader supplierList = cls_Supplier.Select();

            while (supplierList.Read())
            {
                cmb_SupplierID.Items.Add(supplierList[1]);
            }
            //cmb_supplierID combobox'ı sql den gelsin diye yukarıdaki işlemlerin aynısını yaptık.
        }


        private void btn_Details_Click(object sender, EventArgs e)
        {
            

            if (ListviewID > 0)
            {
                FrmProductDetails frmProductDetails = new FrmProductDetails(ListviewID);
                frmProductDetails.ShowDialog();
            }
            else
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
        }


    }

}
