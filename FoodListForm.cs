using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class FoodListForm : Form
    {
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        int customerId;
        int selectedFoodId = 0;
        int cartOrderId = 0;

        // CACHE FOOD LIST
        List<SP_GetFoodForCustomer_Result> allFoods;

        // SEARCH TIMER
        Timer searchTimer = new Timer();

        // =========================
        // CONSTRUCTOR
        // =========================
        public FoodListForm(int id)
        {
            InitializeComponent();
            customerId = id;

            // Disable place order initially
            Button4.Enabled = false;

            // CART
            cartOrderId = Convert.ToInt32(
                entities.SP_GetOrCreateCart(customerId).FirstOrDefault()
            );

            // PRICE FILTER
            cmbPrice.Items.Clear();
            cmbPrice.Items.AddRange(new string[]
            {
                "All",
                "Below 100",
                "100 - 300",
                "Above 300"
            });
            cmbPrice.SelectedIndex = 0;



            // SEARCH TIMER
            searchTimer.Interval = 300;
            searchTimer.Tick += SearchTimer_Tick;

            LoadFoodItems();
            LoadCartPreview();
        }

        // =========================
        // LOAD FOOD LIST
        // =========================
        private void LoadFoodItems()
        {
            try
            {
                allFoods = entities.SP_GetFoodForCustomer().ToList();

                // SAFE VEG FILTER LOAD
                var vegTypes = allFoods
                    .Where(x => !string.IsNullOrEmpty(x.Category))
                    .Select(x => x.Category)
                    .Distinct()
                    .ToList();



 

                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Food load error : " + ex.Message);
            }
        }


        // =========================
        // APPLY FILTERS
        // =========================
        private void ApplyFilters()
        {
            try
            {
                // SAFETY CHECK
                if (allFoods == null || allFoods.Count == 0)
                    return;

                var filtered = allFoods.AsEnumerable();

                // =========================
                // SEARCH FILTER
                // =========================
                if (SearchTextbox != null &&
                    !string.IsNullOrWhiteSpace(SearchTextbox.Text))
                {
                    filtered = filtered.Where(f =>
                        f.FoodName != null &&
                        f.FoodName.ToLower().Contains(SearchTextbox.Text.ToLower()));
                }

       
                // =========================
                // PRICE FILTER
                // =========================
                if (cmbPrice.SelectedItem != null)
                {
                    switch (cmbPrice.SelectedItem.ToString())
                    {
                        case "Below 100":
                            filtered = filtered.Where(f => f.Price < 100);
                            break;

                        case "100 - 300":
                            filtered = filtered.Where(f => f.Price >= 100 && f.Price <= 300);
                            break;

                        case "Above 300":
                            filtered = filtered.Where(f => f.Price > 300);
                            break;
                    }
                }

                dataGridViewFood.DataSource = filtered.ToList();

                if (dataGridViewFood.Columns.Contains("FoodId"))
                {
                    dataGridViewFood.Columns["FoodId"].Visible = false;
                }

                if (dataGridViewFood.Columns.Contains("Category"))
                {
                    dataGridViewFood.Columns["Category"].HeaderText = "Category";
                    dataGridViewFood.Columns["Category"].Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filter error : " + ex.Message);
            }
        }

        // =========================
        // SEARCH EVENT
        // =========================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            searchTimer.Stop();
            searchTimer.Start();
        }

        private void SearchTimer_Tick(object sender, EventArgs e)
        {
            searchTimer.Stop();
            ApplyFilters();
        }

        private void CmbVegType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbPrice_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        // =========================
        // FOOD GRID CLICK
        // =========================
        private void dataGridViewFood_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    selectedFoodId = Convert.ToInt32(
                        dataGridViewFood.Rows[e.RowIndex].Cells["FoodId"].Value);

                    textBox1.Focus();
                }
            }
            catch
            {
                MessageBox.Show("Select valid food item");
            }
        }

        // =========================
        // ADD TO CART
        // =========================
        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedFoodId <= 0)
                {
                    MessageBox.Show("Select food item");
                    return;
                }

                if (textBox1.Text == "")
                {
                    MessageBox.Show("Enter quantity");
                    return;
                }

                int quantity = Convert.ToInt32(textBox1.Text);

                if (quantity <= 0)
                {
                    MessageBox.Show("Quantity must be greater than zero");
                    return;
                }

                entities.SP_AddToCart(cartOrderId, selectedFoodId, quantity);

                MessageBox.Show("Added To Cart");

                selectedFoodId = 0;
                textBox1.Clear();

                LoadCartPreview();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Cart Error : " + ex.Message);
            }
        }

        // =========================
        // LOAD CART + TOTAL
        // =========================
        private void LoadCartPreview()
        {
            try
            {
                var cartItems = entities.SP_ViewCart(cartOrderId).ToList();

                dataGridViewCart.DataSource = cartItems;

                if (dataGridViewCart.Columns.Contains("OrderDetailId"))
                {
                    dataGridViewCart.Columns["OrderDetailId"].Visible = false;
                }

                decimal grandTotal = 0;

                foreach (var item in cartItems)
                {
                    grandTotal += Convert.ToDecimal(item.Price) *
                                  Convert.ToInt32(item.Quantity);
                }

                txtGrandTotal.Text = grandTotal.ToString("0.00");

                // ENABLE PLACE ORDER
                Button4.Enabled = grandTotal > 0;
                Button4.BackColor = Button4.Enabled ? Color.Green : Color.Gray;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cart load error : " + ex.Message);
            }
        }

        // =========================
        // PLACE ORDER
        // =========================
        private void Button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (txtGrandTotal.Text == "0.00")
                {
                    MessageBox.Show("Cart is empty");
                    return;
                }

                if (MessageBox.Show("Confirm Place Order?",
                    "Order Confirmation",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    entities.SP_PlaceOrder(cartOrderId);

                    MessageBox.Show("Order Placed Successfully");

                    LoadFoodItems();
                    LoadCartPreview();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Order Failed : " + ex.Message);
            }
            try
            {
                if (txtGrandTotal.Text == "" || txtGrandTotal.Text == "0.00")
                {
                    MessageBox.Show("Cart is empty");
                    return;
                }

                decimal amount = Convert.ToDecimal(txtGrandTotal.Text);

                // OPEN PAYMENT FORM
                Payment pay = new Payment(cartOrderId, amount);

                if (pay.ShowDialog() == DialogResult.OK)
                {
                    // AFTER PAYMENT SUCCESS PLACE ORDER
                    entities.SP_PlaceOrder(cartOrderId);

                    MessageBox.Show("Order Confirmed Successfully ✅");

                    LoadFoodItems();
                    LoadCartPreview();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment Error : " + ex.Message);
            }
        }

        // =========================
        // REFRESH
        // =========================
        private void Button2_Click(object sender, EventArgs e)
        {
            LoadFoodItems();
            LoadCartPreview();
        }

        // =========================
        // BACK
        // =========================
        private void Button3_Click(object sender, EventArgs e)
        {
            CustomerDashboard cd = new CustomerDashboard(customerId);
            cd.Show();
            this.Hide();
        }

       


    }
}
