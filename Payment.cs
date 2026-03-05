using System;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class Payment : Form
    {
        int orderId;
        decimal amount;
        string paymentMode = "";

        public Payment(int oid, decimal amt)
        {
            InitializeComponent();
            orderId = oid;
            amount = amt;
        }

        // =========================
        // PAY USING UPI
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            paymentMode = "UPI";
            DoPayment();
        }

        // =========================
        // PAY USING CARD
        // =========================
        private void button2_Click(object sender, EventArgs e)
        {
            paymentMode = "Card";
            DoPayment();
        }

        // =========================
        // PAY USING CASH
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            paymentMode = "Cash";
            DoPayment();
        }

        // =========================
        // COMMON PAYMENT LOGIC
        // =========================
        private void DoPayment()
        {
            try
            {
                MessageBox.Show(
                    "Payment Successful ✅\n\nMode : " + paymentMode +
                    "\nAmount : ₹" + amount,
                    "Payment Status",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment Failed : " + ex.Message);
            }
        }
    }
}
