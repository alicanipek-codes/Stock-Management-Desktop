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

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Employee
{
    public partial class FrmEmployeeCreate : Form
    {
        public FrmEmployeeCreate()
        {
            InitializeComponent();
        }
        
        Cls_Employee cls_Employee = new Cls_Employee();

        private void btn_Save_Click(object sender, EventArgs e)
        {
            cls_Employee.EmployeeName = txt_EmployeeName.Text;

            int answer = cls_Employee.Save();

            if (answer == 1)
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), true,"insert"));
            }
            else
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text),false,"insert"));
            }

        }

        private void FrmEmployeeCreate_Load(object sender, EventArgs e)
        {
            lbl_Info.Text = Cls_Common_Message.Info;

        }
    }
}
