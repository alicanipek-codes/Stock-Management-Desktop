using KatmanliMimari_NtierDesign.BusinessLayer_Tekrar;
using KatmanliMimari_NtierDesign.TypeLayer_Tekrar;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Supplier
{
    public partial class FrmSupplierCreate : Form
    {
        public FrmSupplierCreate()
        {
            InitializeComponent();
        }


        Cls_Supplier cls_Supplier = new BusinessLayer_Tekrar.Cls_Supplier();


        private void btn_Save_Click(object sender, EventArgs e)
        {
            //companyname property sini cls.supplier dan çağırdık. 

            cls_Supplier.CompanyName = txt_SupplierName.Text;

            bool answer = cls_Supplier.Save();

            if (answer == true)
            {
                txt_SupplierName.Text = " ";        //kayıt yaptıktan sonra temizlesin.
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "insert"));
            }
            else
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "insert"));
            }
        }

        private void FrmSupplierCreate_Load(object sender, EventArgs e)
        {
            btn_Save.Visible = false;

            lbl_Info.Text = Cls_Common_Message.Info;
        }

        private void txt_SupplierName_TextChanged(object sender, EventArgs e)
        {
            if (txt_SupplierName.Text.Length > 0)
            {
                btn_Save.Visible = true;
            }
            else
            {
                btn_Save.Visible = false;
            }
        }
    }
}
