using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        // =========================
        // MANAGE FOOD BUTTON
        // =========================
        //private void button1_Click(object sender, EventArgs e)
        //{
        //    FoodManagementForm foodForm = new FoodManagementForm();
        //    foodForm.Show();
        //    this.Hide();
        //}

        // =========================
        // VIEW ORDERS BUTTON
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
           OrdersForm ordersForm = new OrdersForm();
            ordersForm.Show();
            this.Hide();
        }

        // =========================
        // VIEW CUSTOMERS BUTTON
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            CustomersForm customersForm = new CustomersForm();
            customersForm.Show();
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

        private void button6_Click(object sender, EventArgs e)
        {
            UpdateFood food = new UpdateFood();
            food.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            AddFood food = new AddFood();
            food.Show();
            this.Hide();
        }
    }
}
