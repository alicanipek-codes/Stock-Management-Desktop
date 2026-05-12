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

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Order
{
    public partial class FrmOrderCreate : Form
    {
        public FrmOrderCreate()
        {
            InitializeComponent();
        }

        Cls_Order cls_Order = new Cls_Order();

        Cls_Employee cls_Employee = new Cls_Employee();

        Cls_Product cls_Product = new Cls_Product();

        private void btn_Save_Click(object sender, EventArgs e)
        {

            bool bankresult = Common_Project_Tekrar.Common_Class.CreditCardInfo("2561453", 12, 2029, 167);


            cls_Order.EmployeeID = cls_Employee.FindID(cmb_EmployeeID.SelectedItem.ToString());

            cls_Order.ProductID = cls_Product.FindID(cmb_ProductID.SelectedItem.ToString());

            cls_Order.Quantity = Convert.ToInt32(nud_Quantity.Value);


            byte answer = cls_Order.Save();

            if (answer == 1)
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text),true,"insert"));

                CleanProperty();
            }
            else
            {
                MessageBox.Show(Cls_Common_Message.CRUD_Message(Cls_Common_Message.Find_Formname(label1.Text), false, "insert"));
            }
        }

            //temizleme metodu. save altında if'in oraya yazcam.
        void CleanProperty()
        {
            cmb_EmployeeID.SelectedIndex = -1;
            cmb_ProductID.SelectedIndex = -1;
            nud_Quantity.Value = nud_Quantity.Minimum;

        }

        private void FrmOrderCreate_Load(object sender, EventArgs e)
        {
            lbl_Info.Text = Cls_Common_Message.Info;

            Fill_Employee_Combobox();
            Fill_Product_Combobox();
        }

        void Fill_Employee_Combobox()
        {
            //iakademi46_orders tablosu açtık nortwind de
            cmb_EmployeeID.Items.Clear();

            SqlDataReader employeeList = cls_Employee.Select();

            while (employeeList.Read())
            {
                cmb_EmployeeID.Items.Add(employeeList[2]+ " " + employeeList[1]);   //employeelistte 2. firstname + 1. lastname dir.
            }

        }

        void Fill_Product_Combobox()    
        {
            cmb_ProductID.Items.Clear();

            SqlDataReader productList = cls_Product.Select();

            while (productList.Read())
            {
                cmb_ProductID.Items.Add(productList[1]);        //productList'in 1. kolonunda productname var.
            }
        }
    }
}
