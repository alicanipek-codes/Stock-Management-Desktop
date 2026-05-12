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
    public partial class FrmProductDetails : Form
    {
        public FrmProductDetails()
        {
            InitializeComponent();
        }
        Cls_Supplier cls_Supplier = new Cls_Supplier();

        int ListViewID = 0;

        //ctor + tab +tab
        //amaç formdan forma veri transferi yapmak
        public FrmProductDetails(int ListViewID) :this()
        {
            this.ListViewID = ListViewID;
        }

        private void FrmProductDetails_Load(object sender, EventArgs e)
        {
            SqlDataReader productDetails = Cls_Product.ProductDetail(ListViewID);   //Companyname ve categoryname yakalaması için sql de VW_ProductDetails oluşturup buradan çekiyorum

            while (productDetails.Read())
            {
                lbl_ProductID.Text = productDetails[0].ToString();
                lbl_ProductName.Text = productDetails[1].ToString();
                lbl_SupplierName.Text = productDetails[2].ToString();
                lbl_CategoryName.Text = productDetails[3].ToString();
                lbl_QuantityPerUnit.Text = productDetails[4].ToString();
                lbl_UnitPrice.Text = (productDetails[5]).ToString();
                lbl_UnitsInStock.Text = productDetails[6].ToString();
                lbl_UnitsInOrder.Text = productDetails[7].ToString();
                lbl_ReOrderLevel.Text = productDetails[8].ToString();
                lbl_Discount.Text = productDetails[9].ToString();

                
            }

            lbl_Info.Text = Cls_Common_Message.Info;
        }
    }
}
