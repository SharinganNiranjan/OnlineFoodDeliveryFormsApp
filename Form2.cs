using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class Form2 : Form
    {
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        public Form2()
        {
            InitializeComponent();
        }

        // =========================
        // REGISTER BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string fullname = textBox1.Text.Trim();
                string email = textBox2.Text.Trim();
                string phone = textBox3.Text.Trim();
                string password = textBox4.Text.Trim();
                string confirmPassword = textBox5.Text.Trim();

                // EMPTY CHECK
                if (fullname == "" || email == "" || phone == "" ||
                    password == "" || confirmPassword == "")
                {
                    MessageBox.Show("All fields are required");
                    return;
                }

                // EMAIL VALIDATION
                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Enter valid email address");
                    return;
                }

                // PHONE VALIDATION
                if (phone.Length != 10 || !phone.All(char.IsDigit))
                {
                    MessageBox.Show("Enter valid 10 digit phone number");
                    return;
                }

                // PASSWORD MATCH
                if (password != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match");
                    return;
                }

                // SAVE DIRECT PASSWORD (NO HASH)
                entities.SP_RegisterCustomer(fullname, email, password, phone);

                MessageBox.Show("Registration Successful");

                ClearFields();

                // Go back to Login
                Form1 login = new Form1();
                login.Show();
                this.Hide();
            }
            catch
            {
                MessageBox.Show("Registration Failed (Email or Phone already exists)");
            }
        }

        // =========================
        // EMAIL VALIDATION
        // =========================
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        // =========================
        // CLEAR FIELDS
        // =========================
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
        }

        // =========================
        // SHOW / HIDE PASSWORD
        // =========================
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox4.PasswordChar = '\0';
                textBox5.PasswordChar = '\0';
            }
            else
            {
                textBox4.PasswordChar = '*';
                textBox5.PasswordChar = '*';
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                textBox4.PasswordChar = '\0';
                textBox5.PasswordChar = '\0';
            }
            else
            {
                textBox4.PasswordChar = '*';
                textBox5.PasswordChar = '*';
            }
        }
    }
}
