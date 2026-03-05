using System;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class OrdersForm : Form
    {
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        int selectedOrderId = 0;

        public OrdersForm()
        {
            InitializeComponent();
            LoadOrders();
            LoadAdminEarnings();
        }

        // ========================
        // LOAD ORDERS
        // ========================
        private void LoadOrders()
        {
            try
            {
                var orders = entities.SP_GetAllOrders().ToList();

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = orders;

                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.ReadOnly = true;

                selectedOrderId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error : " + ex.Message);
            }
        }

        // ========================
        // GRID CLICK
        // ========================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                selectedOrderId =
                    Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["OrderId"].Value);

                MessageBox.Show("Selected Order : " + selectedOrderId);
            }
        }

        // ========================
        // CANCEL ORDER
        // ========================
        private void CancelOrder_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedOrderId == 0)
                {
                    MessageBox.Show("Select order first");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Cancel this order?",
                    "Confirm",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    entities.SP_CancelOrderByAdmin(selectedOrderId);

                    MessageBox.Show("Order Cancelled");

                    LoadOrders();
                    LoadAdminEarnings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cancel Error : " + ex.Message);
            }
        }

        // ========================
        // DELIVER ORDER
        // ========================
     

        // ========================
        // ADMIN EARNINGS
        // ========================
        private void LoadAdminEarnings()
        {
            try
            {
                var result = entities.SP_GetAdminEarnings().FirstOrDefault();

                if (result != null)
                {
                    txtEarnings.Text = result.ToString();
                }
                else
                {
                    txtEarnings.Text = "0";
                }
            }
            catch
            {
                txtEarnings.Text = "0";
            }
        }

        // ========================
        // REFRESH
        // ========================
        private void button2_Click_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void button3_Click_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Close();
        }

        private void btnDeliver_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (selectedOrderId == 0)
                {
                    MessageBox.Show("Select order first");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Mark this order as Delivered?",
                    "Delivery Confirmation",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    entities.SP_DeliverOrder(selectedOrderId);

                    MessageBox.Show("Order Delivered Successfully");

                    LoadOrders();
                    LoadAdminEarnings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delivery Error : " + ex.Message);
            }
        
    }
    }
}
