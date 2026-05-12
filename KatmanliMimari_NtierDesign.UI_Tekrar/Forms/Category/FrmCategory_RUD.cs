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

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Category
{
    public partial class FrmCategory_RUD : Form
    {
        public FrmCategory_RUD()
        {
            InitializeComponent();
        }
        //new ile nesne oluşturduk
        Cls_Category cls_Category = new Cls_Category();

        int ListviewID = 0; //global değişken. Bu formdaki her yer buna erişebilir.

        private void FrmCategory_RUD_Load(object sender, EventArgs e)
        {
            Fill_Listview();

            lbl_Info.Text = Cls_Common_Message.Info;
        }

        //önce formun loadına ulaşıcam. Daha sonra void ile listwiew i yazıcaz.
        //Daha sonra formun load ına bu listview i çekicez. Bunu çekmesi için de Select metodua yazcam class a.


        void Fill_Listview()
        {
            //önce listview'i temizleyelim.
            lst_CategoryList.Items.Clear();

            //sqldatareader tipinde categorList'i select metodunu cls_category'den çağırıyoruz.
            SqlDataReader categoryList = cls_Category.Select();

            while (categoryList.Read())     //while döngüsü categoryList'i read ile okusun.
            {
              ListViewItem listViewItem = new ListViewItem();         //ListViewItem tanımla new ile nesne oluştur

                listViewItem.Text = categoryList[0].ToString();        //burası sabit 1. kolon
                listViewItem.SubItems.Add(categoryList[1].ToString());  //burası 2.kolon

                lst_CategoryList.Items.Add(listViewItem);              //categoryList'in ıtemslarına listviewItem'sı bas
            }
        }
                //listview event click event e tıklandı
        private void lst_CategoryList_Click(object sender, EventArgs e)
        {  //break point attım
            //debug mode'da test yapıyorum.

            ListviewID = Convert.ToInt32(lst_CategoryList.FocusedItem.SubItems[0].Text);

            txt_CategoryName.Text = lst_CategoryList.FocusedItem.SubItems[1].Text;

        }
                //update butonu patlatıldı
        private void btn_Update_Click(object sender, EventArgs e)
        {
            int degisken = ListviewID;

            //ListviewID

            if (ListviewID == 0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
            else
            {
                cls_Category.CategoryID = ListviewID;   //girdiği ID yi kategoriye gönderdik.
                cls_Category.CategoryName = txt_CategoryName.Text;   //girdiği categoryname e gönderdik

               bool result = cls_Category.Update(); //daha sonra da gönderdiği bilgileri doğru güncelleme yaptı mı /diye if else yaptık.

                if (result == true)
                {
                    txt_CategoryName.Text = "";

                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "update"));

                    Fill_Listview();

                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "update"));   
                }
                   
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
            else
            {
                cls_Category.CategoryID = ListviewID; //Id yi propertye gönderdik.

                bool result = cls_Category.Delete();

                if (result == true)
                {
                    Fill_Listview();            //listview'i getirdik.

                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text),true, "delete"));
                    txt_CategoryName.Text = " ";            //temizleme işlemi yaptık.

                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "delete"));
                }

            }
        }
    }
}
