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

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Supplier
{
    public partial class FrmSupplier_RUD : Form
    {
        public FrmSupplier_RUD()
        {
            InitializeComponent();
        }

        Cls_Supplier cls_Supplier = new Cls_Supplier(); //new ile classı tanımladık

        int ListviewID = 0;

        private void FrmSupplier_RUD_Load(object sender, EventArgs e)
        {
            Fill_ListView();

            lbl_Info.Text = Cls_Common_Message.Info;
        }

        void Fill_ListView()
        {   lst_SupplierList.Items.Clear(); 

            SqlDataReader supplierList = cls_Supplier.Select();

            while (supplierList.Read())
            {
                ListViewItem listViewItem = new ListViewItem();

                listViewItem.Text = supplierList[0].ToString();                 //1. kolon
                listViewItem.SubItems.Add(supplierList[1].ToString());          //2. kolon

                lst_SupplierList.Items.Add(listViewItem);

            }

        }

        private void lst_SupplierList_Click(object sender, EventArgs e)
        {
            ListviewID = Convert.ToInt32(lst_SupplierList.FocusedItem.SubItems[0].Text);

            txt_SupplierName.Text = lst_SupplierList.FocusedItem.SubItems[1].Text;
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (ListviewID == 0)
            {
                MessageBox.Show(Cls_Common_Message.Dont_Choose_From_List);
            }
            else
            {
                cls_Supplier.SupplierID = ListviewID;

                cls_Supplier.CompanyName = txt_SupplierName.Text;

                bool result = cls_Supplier.Update();

                if (result == true)
                {
                    txt_SupplierName.Text = " ";        //kayıt atıldıktan sonra temizlesin.

                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text),true,"update"));

                    Fill_ListView();                    //güncelleme yaptıktan sonra listview'i tekrar bassın.
                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false,"update"));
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
                cls_Supplier.SupplierID = ListviewID;

                bool result = cls_Supplier.Delete();

                if (result == true)
                {
                    txt_SupplierName.Text = " ";

                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true,"delete"));

                    Fill_ListView();
                }
                else
                {
                    MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "delete"));
                }
            }
        }
    }
}
