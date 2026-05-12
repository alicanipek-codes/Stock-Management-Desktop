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
    public partial class FrmOrder_RUD : Form
    {
        public FrmOrder_RUD()
        {
            InitializeComponent();
        }

        Cls_Order cls_Order = new Cls_Order();

        int ListviewID = 0;  //global değişken bu formdaki her yer buraya erişebilir.

        private void FrmOrder_RUD_Load(object sender, EventArgs e)
        {
            Fill_Listview();

            lbl_Info.Text = Cls_Common_Message.Info;
        }

        //önce formun loadına ulaşıcam. Daha sonra void ile listwiew i yazıcaz.
        //Daha sonra formun load ına bu listview i çekicez. Bunu çekmesi için de Select metodua yazcam class a.

        void Fill_Listview()
        {
            lst_OrderList.Items.Clear();

            SqlDataReader orderList = cls_Order.Select();

            while (orderList.Read())
            {
                ListViewItem listViewItem = new ListViewItem();

                listViewItem.Text = orderList[0].ToString();
                listViewItem.SubItems.Add(orderList[1].ToString());
                listViewItem.SubItems.Add(orderList[2].ToString());
                listViewItem.SubItems.Add(orderList[3].ToString());

                lst_OrderList.Items.Add(listViewItem);

            }
        }



    }
}
