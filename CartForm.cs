using System;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class CartForm : Form
    {
        // EF Context
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        int customerId;
        int cartOrderId;
        int selectedOrderDetailId = 0;

        // Constructor receives Customer Id
        public CartForm(int id)
        {
            InitializeComponent();
            customerId = id;

            LoadCart();
        }

        // =========================
        // LOAD CART
        // =========================
        private void LoadCart()
        {
            try
            {
                // GET CART ID
                var result = entities.SP_GetOrCreateCart(customerId).ToList();

                if (result.Count == 0 || result[0] == null)
                {
                    MessageBox.Show("Cart not created");
                    return;
                }

                var cart = entities.SP_GetOrCreateCart(customerId).ToList();

                if (cart.Count > 0 && cart[0] != null)
                {
                    cartOrderId = Convert.ToInt32(cart[0]);
                }

                // LOAD CART ITEMS
                var items = entities.SP_ViewCart(cartOrderId).ToList();
                MessageBox.Show("Cart ID = " + cartOrderId +
                "\nItems Count = " + items.Count);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = items;

                // GRID SETTINGS
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dataGridView1.MultiSelect = false;
                dataGridView1.ReadOnly = true;
                dataGridView1.AutoGenerateColumns = true;

                // HIDE INTERNAL COLUMN
                if (dataGridView1.Columns.Contains("OrderDetailId"))
                {
                    dataGridView1.Columns["OrderDetailId"].Visible = false;
                }

                selectedOrderDetailId = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cart Load Error : " + ex.Message);
            }
        }

        // =========================
        // PLACE ORDER BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show("Cart is empty");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Confirm place order?",
                    "Place Order",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    entities.SP_PlaceOrder(cartOrderId);

                    MessageBox.Show("Order Placed Successfully");

                    LoadCart();
                }
            }
            catch
            {
                MessageBox.Show("Order Placement Failed");
            }
        }

        // =========================
        // REMOVE ITEM BUTTON
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedOrderDetailId == 0)
                {
                    MessageBox.Show("Please select item to remove");
                    return;
                }

                entities.SP_RemoveFromCart(selectedOrderDetailId, cartOrderId);

                MessageBox.Show("Item Removed From Cart");

                selectedOrderDetailId = 0;

                LoadCart();
            }
            catch
            {
                MessageBox.Show("Item Remove Failed");
            }
        }

        // =========================
        // REFRESH BUTTON
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            LoadCart();
        }

        // =========================
        // BACK BUTTON
        // =========================
        private void button4_Click(object sender, EventArgs e)
        {
            CustomerDashboard cd = new CustomerDashboard(customerId);
            cd.Show();
            this.Hide();
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // PRINT ALL CELL NAMES (DEBUG)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    Console.WriteLine(cell.OwningColumn.Name);
                }

                // READ OrderDetailId SAFELY
                if (row.Cells["OrderDetailId"] != null &&
                    row.Cells["OrderDetailId"].Value != null)
                {
                    selectedOrderDetailId =
                        Convert.ToInt32(row.Cells["OrderDetailId"].Value);

                    MessageBox.Show("Selected Item ID = " + selectedOrderDetailId);
                }
                else
                {
                    MessageBox.Show("OrderDetailId column missing");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Selection Error : " + ex.Message);
            }
        }
    }
}
