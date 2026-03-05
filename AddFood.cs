using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class AddFood : Form
    {
        // EF Context
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        public AddFood()
        {
            InitializeComponent();
        }

        // =========================
        // FORM LOAD
        // =========================
        private void AddFood_Load(object sender, EventArgs e)
        {
            LoadVegType();
            LoadCategory();
            LoadFoodGrid();

        }

        // =========================
        // LOAD VEG TYPES FROM DB
        // =========================
        private void LoadVegType()
        {
            var data = entities.SP_GetVegTypes().ToList();

            comboBox1.DataSource = null;
            comboBox1.DataSource = data;

            comboBox1.DisplayMember = "VegTypeName";
            comboBox1.ValueMember = "VegTypeId";

            comboBox1.SelectedIndex = 0;
        }

        // =========================
        // LOAD CATEGORIES FROM DB
        // =========================
        private void LoadCategory()
        {
            var data = entities.SP_GetCategories().ToList();

            comboBox2.DataSource = null;   // IMPORTANT
            comboBox2.DataSource = data;

            comboBox2.DisplayMember = "CategoryName";
            comboBox2.ValueMember = "CategoryId";

            comboBox2.SelectedIndex = 0;   // IMPORTANT
        }

        // =========================
        // ADD FOOD BUTTON
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string foodName = textBox1.Text.Trim();
                string description = textBox2.Text.Trim();
                string priceText = textBox3.Text.Trim();

                // VALIDATION
                if (foodName == "" || description == "" || priceText == "")
                {
                    MessageBox.Show("All fields are required");
                    return;
                }

                decimal price;

                if (!decimal.TryParse(priceText, out price))
                {
                    MessageBox.Show("Enter valid price");
                    return;
                }

                // GET IDS (IMPORTANT)
                int vegTypeId = Convert.ToInt32(comboBox1.SelectedValue);
                int categoryId = Convert.ToInt32(comboBox2.SelectedValue);

                // CALL STORED PROCEDURE
                entities.SP_AddFood(foodName, description, price, categoryId, vegTypeId);

                MessageBox.Show(
                "VegTypeId = " + comboBox1.SelectedValue +
                "\nCategoryId = " + comboBox2.SelectedValue
                );

                MessageBox.Show("Food Added Successfully");
                LoadFoodGrid(); 
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }

        // =========================
        // CLEAR METHOD
        // =========================
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        // =========================
        // PRICE VALIDATION
        // =========================
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }
        private void LoadFoodGrid()
        {
            try
            {
                var list = entities.FoodItems
                            .Where(f => f.IsAvailable == true)
                            .Select(f => new
                            {
                                f.FoodId,
                                f.FoodName,
                                f.Description,
                                f.Price,
                                f.Category,
                                f.VegType
                            })
                            .ToList();

                dataGridViewFood.DataSource = list;
                dataGridViewFood.Columns["FoodId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AdminDashboard admin = new AdminDashboard();
            admin.Show();
            this.Close();

            // admin.Close();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
