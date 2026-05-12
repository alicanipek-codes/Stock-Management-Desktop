using KatmanliMimari_NtierDesign.TypeLayer_Tekrar;
using KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Category;
using KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Employee;
using KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Order;
using KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Product;
using KatmanliMimari_NtierDesign.UI_Tekrar.Forms.Supplier;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NtierDesign.UI_Tekrar.Forms
{
    public partial class FrmMenus : Form
    {
        public FrmMenus()
        {
            InitializeComponent();
        }

        private void gİRİŞFORMUToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //new ile nesne oluşturduk.
            FrmCategoryCreate frmCategoryCreate = new FrmCategoryCreate ();
            frmCategoryCreate.ShowDialog ();
            //altına küçük harflisi ile formu açacak(showdialog)

        }

        private void gİRİŞFORMUToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmSupplierCreate frmSupplierCreate = new FrmSupplierCreate ();
            frmSupplierCreate.ShowDialog ();
        }

        private void gİRİŞFORMUToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FrmEmployeeCreate frmEmployeeCreate = new FrmEmployeeCreate ();
            frmEmployeeCreate.ShowDialog ();
        }

        private void gİRİŞFORMUToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            FrmOrderCreate frmOrderCreate = new FrmOrderCreate ();
            frmOrderCreate.ShowDialog ();
        }

        private void gİRİŞFORMUToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmProductCreate frmProductCreate = new FrmProductCreate ();
            frmProductCreate.ShowDialog ();
        }

        private void lİSTELEGÜNCELLESİLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmCategory_RUD frmCategory_RUD = new FrmCategory_RUD ();
            frmCategory_RUD.ShowDialog ();
        }

        private void lİSTELEGÜNCELLESİLToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmSupplier_RUD frmSupplier_RUD = new FrmSupplier_RUD ();
            frmSupplier_RUD.ShowDialog ();
        }

        private void lİSTELEGÜNCELLESİLToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            FrmProduct_RUD frmProduct_RUD = new FrmProduct_RUD ();
            frmProduct_RUD.ShowDialog ();
        }

        private void lİSTELEGÜNCELLESİLToolStripMenuItem3_Click(object sender, EventArgs e)
        {
            FrmEmployee_RUD frmEmployee_RUD = new FrmEmployee_RUD ();
            frmEmployee_RUD.ShowDialog ();
        }

        private void lİSTELEGÜNCELLESİLToolStripMenuItem4_Click(object sender, EventArgs e)
        {
            FrmOrder_RUD frmOrder_RUD = new FrmOrder_RUD ();
            frmOrder_RUD.ShowDialog();
        }

        private void FrmMenus_Load(object sender, EventArgs e)
        {
            lbl_Info.Text = Cls_Common_Message.Info;
        }
    }
}
