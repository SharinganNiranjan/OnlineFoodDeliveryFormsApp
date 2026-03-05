using System;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class CustomerDetails : Form
    {
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        int userId;

        // =========================
        // CONSTRUCTOR
        // =========================
        public CustomerDetails(int id)
        {
            InitializeComponent();
            userId = id;

            LoadCustomerDetails();
        }

        // =========================
        // LOAD USER DATA
        // =========================
        private void LoadCustomerDetails()
        {
            try
            {
                var user = entities.Users
                                   .Where(x => x.UserId == userId)
                                   .FirstOrDefault();

                if (user != null)
                {
                    textBox1.Text = user.FullName;
                    textBox2.Text = user.Email;
                    textBox3.Text = user.Phone;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load failed : " + ex.Message);
            }
        }

        // =========================
        // UPDATE PASSWORD BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string newPassword = textBoxPassword.Text.Trim();
                string confirmPassword = textBoxConfirmPassword.Text.Trim();

                // VALIDATION
                if (newPassword == "" || confirmPassword == "")
                {
                    MessageBox.Show("Enter password and confirm password");
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match");
                    return;
                }

                if (newPassword.Length < 6)
                {
                    MessageBox.Show("Password must be minimum 6 characters");
                    return;
                }

                // FIND USER
                var user = entities.Users
                                   .Where(x => x.UserId == userId)
                                   .FirstOrDefault();

                if (user == null)
                {
                    MessageBox.Show("User not found");
                    return;
                }

                // UPDATE PASSWORD (NO HASH)
                user.PasswordHash = newPassword;

                entities.SaveChanges();

                MessageBox.Show("Password Updated Successfully");

                textBoxPassword.Clear();
                textBoxConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Failed : " + ex.Message);
            }
        }

        // =========================
        // BACK BUTTON
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            CustomerDashboard dashboard = new CustomerDashboard(userId);
            dashboard.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
