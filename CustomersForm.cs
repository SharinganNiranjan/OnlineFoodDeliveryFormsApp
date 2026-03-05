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
    public partial class CustomersForm : Form
    {
        // EF Context Object
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        public CustomersForm()
        {
            InitializeComponent();
            LoadCustomers();   // Auto load customers on form load
        }

        // =========================
        // LOAD ALL CUSTOMERS
        // =========================
        private void LoadCustomers()
        {
            try
            {
                var customers = entities.Users
                    .Where(u => u.RoleId == 2 && u.IsActive == true)
                    .Select(u => new
                    {
                        u.UserId,
                        u.FullName,
                        u.Email,
                        u.Phone,
                        u.CreatedDate
                    })
                    .ToList();

                dataGridView1.DataSource = customers;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        // =========================
        // REFRESH BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        // =========================
        // BACK BUTTON
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Enter User ID");
                    return;
                }

                int userId = Convert.ToInt32(textBox1.Text);

                var user = entities.Users.FirstOrDefault(u => u.UserId == userId);

                if (user == null)
                {
                    MessageBox.Show("User not found");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to deactivate this customer?",
                    "Confirm Action",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    user.IsActive = false;
                    entities.SaveChanges();

                    MessageBox.Show("Customer Deactivated Successfully");

                    textBox1.Clear();
                    LoadCustomers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Operation Failed : " + ex.Message);
            }
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
