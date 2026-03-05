using System;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class CustomerDashboard : Form
    {
        // Store Logged In Customer Id
        int customerId;

        // Constructor receives Customer Id
        public CustomerDashboard(int id)
        {
            InitializeComponent();
            customerId = id;
        }

        // =========================
        // VIEW FOOD BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            FoodListForm foodForm = new FoodListForm(customerId);
            foodForm.Show();
            this.Hide();
        }

        // =========================
        // MY CART BUTTON
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            CartForm cartForm = new CartForm(customerId);
            cartForm.Show();
            this.Hide();
        }

        // =========================
        // MY ORDERS BUTTON
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            MyOrdersForm ordersForm = new MyOrdersForm(customerId);
            ordersForm.Show();
            this.Hide();
        }

        // =========================
        // LOGOUT BUTTON
        // =========================
        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Form1 login = new Form1();
                login.Show();
                this.Hide();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            CustomerDetails details = new CustomerDetails(customerId);
            details.Show();
            this.Hide();
        }

    }
}
