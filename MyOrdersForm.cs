using System;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class MyOrdersForm : Form
    {
        // EF Context
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        // Logged-in Customer Id
        int customerId;

        // Constructor receives Customer Id
        public MyOrdersForm(int id)
        {
            InitializeComponent();
            customerId = id;

            LoadMyOrders();   // Auto load orders
        }

        // =========================
        // LOAD CUSTOMER ORDERS
        // =========================
        private void LoadMyOrders()
        {
            try
            {
                var orders = entities.SP_GetCustomerOrders(customerId).ToList();
                dataGridView1.DataSource = orders;

                // =========================
                // GRAND TOTAL USING TotalAmount
                // =========================

                decimal grandTotal = 0;

                foreach (var item in orders)
                {
                    grandTotal += Convert.ToDecimal(item.TotalAmount);
                }

                //txtGrandTotal.Text = grandTotal.ToString("0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading orders : " + ex.Message);
            }
        }




        // =========================
        // CANCEL ORDER BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int orderId = Convert.ToInt32(textBox1.Text);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to cancel this order?",
                    "Cancel Order",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    // Cancel only this customer's order
                    entities.SP_CancelOrderByCustomer(orderId, customerId);

                    MessageBox.Show("Order Cancelled Successfully");

                    LoadMyOrders();
                    textBox1.Clear();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Please select valid Order");
            }
            catch
            {
                MessageBox.Show("Order Cancel Failed");
            }
        }

        // =========================
        // REFRESH BUTTON
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            LoadMyOrders();
        }

        // =========================
        // BACK BUTTON
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            CustomerDashboard cd = new CustomerDashboard(customerId);
            cd.Show();
            this.Hide();
        }

        // =========================
        // GRID ROW CLICK -> AUTO FILL ORDER ID
        // =========================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    textBox1.Text =
                        dataGridView1.Rows[e.RowIndex]
                        .Cells["OrderId"].Value.ToString();
                }
            }
            catch
            {
                MessageBox.Show("Please select valid row");
            }
        }
    }
}
