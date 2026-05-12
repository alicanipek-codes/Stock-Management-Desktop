using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KatmanliMimari_NtierDesign.BusinessLayer_Tekrar;
using KatmanliMimari_NtierDesign.TypeLayer_Tekrar;


namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Category
{
    public partial class FrmCategoryCreate : Form
    {
        public FrmCategoryCreate()
        {
            InitializeComponent();
        }
        //global alan
        //Cls_category classına ulaşmak için new ile nesne oluşturdum.
        Cls_Category cls_Category = new Cls_Category();

        private void btn_Save_Click(object sender, EventArgs e)
        {
            //kullanıcıdan aldığımız veriyi propertye gönderdik
            cls_Category.CategoryName = txt_CategoryName.Text;

           //save metodunu tetikledik
            bool answer = cls_Category.Save();

            if (answer == true)
            {
                txt_CategoryName.Text = " ";
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true, "insert"));
            }
            else
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "insert"));
            }

        }

        private void FrmCategoryCreate_Load(object sender, EventArgs e)
        {
          
            btn_Save.Visible = false;

            lbl_Info.Text = Cls_Common_Message.Info;


        }      

        private void txt_CategoryName_TextChanged(object sender, EventArgs e)
        {
            //txt_CategoryName textbox ına her karakter yazıldığında buraya yazılır.

            if (txt_CategoryName.Text.Length > 0)
            {
                //textbox ın içi dolu
                btn_Save.Visible = true;
            }
            else
            {
                //içi boş
                btn_Save.Visible = false;

            }
        }

        private void btn_Save_MouseHover(object sender, EventArgs e)
        {
            btn_Save.BackColor = Color.Red;
            ForeColor = Color.Green;
        }

        private void btn_Save_MouseLeave(object sender, EventArgs e)
        {
            btn_Save.BackColor = Color.Green;
            ForeColor = Color.Red;
        }

    }
}
