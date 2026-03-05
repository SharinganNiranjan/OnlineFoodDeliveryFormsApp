using System;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class Form1 : Form
    {
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        public Form1()
        {
            InitializeComponent();
        }

        // =========================
        // LOGIN BUTTON
        // =========================
        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                string email = textBox1.Text.Trim();
                string password = textBox2.Text.Trim();

                if (email == "" || password == "")
                {
                    MessageBox.Show("Please enter Email and Password");
                    return;
                }

                var user = entities.SP_UserLogin(email, password).FirstOrDefault();

                if (user == null)
                {
                    MessageBox.Show("Invalid Email or Password");
                }
                else
                {
                    string role = user.RoleName;
                    int userId = user.UserId;

                    MessageBox.Show("Login Successful");

                    if (role == "Admin")
                    {
                        AdminDashboard ad = new AdminDashboard();
                        ad.Show();
                        this.Hide();
                    }
                    else if (role == "Customer")
                    {
                        CustomerDashboard cd = new CustomerDashboard(userId);
                        cd.Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login Error: " + ex.Message);
            }
        }



        // =========================
        // SHOW / HIDE PASSWORD
        // =========================
        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }
        // =========================
        // REGISTER BUTTON
        // =========================

        private void Button2_Click_1(object sender, EventArgs e)
        {
            Form2 register = new Form2();
            register.Show();
            this.Hide();
        }
    }
}
