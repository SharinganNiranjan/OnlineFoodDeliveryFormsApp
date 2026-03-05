using System;
using System.Linq;
using System.Windows.Forms;

namespace OnlineFoodDelivery
{
    public partial class UpdateFood : Form
    {
        OnlineFoodDeliveryDBEntities entities = new OnlineFoodDeliveryDBEntities();

        public UpdateFood()
        {
            InitializeComponent();
        }

        // =========================
        // FORM LOAD
        // =========================
        private void UpdateFood_Load(object sender, EventArgs e)
        {
            LoadVegType();
            LoadCategory();
            LoadFoodGrid();
        }

        // =========================
        // LOAD VEG TYPES
        // =========================
        private void LoadVegType()
        {
            var data = entities.VegTypes.ToList();

            comboBox1.DataSource = null;
            comboBox1.DataSource = data;
            comboBox1.DisplayMember = "VegTypeName";
            comboBox1.ValueMember = "VegTypeId";
            comboBox1.SelectedIndex = 0;
        }

        // =========================
        // LOAD CATEGORIES
        // =========================
        private void LoadCategory()
        {
            var data = entities.FoodCategories.ToList();

            comboBox2.DataSource = null;
            comboBox2.DataSource = data;
            comboBox2.DisplayMember = "CategoryName";
            comboBox2.ValueMember = "CategoryId";
            comboBox2.SelectedIndex = 0;
        }

        // =========================
        // LOAD FOOD GRID
        // =========================
        private void LoadFoodGrid()
        {
            try
            {
                var list = (from f in entities.FoodItems
                            join c in entities.FoodCategories
                            on f.CategoryId equals c.CategoryId
                            where f.IsAvailable == true
                            select new
                            {
                                f.FoodId,
                                f.FoodName,
                                f.Description,
                                f.Price,
                                Category = c.CategoryName,   // SHOW NAME
                                f.VegTypeId,
                                f.CategoryId                // KEEP ID FOR UPDATE
                            }).ToList();

                dataGridViewFood.DataSource = list;

                // Hide internal IDs
                if (dataGridViewFood.Columns.Contains("FoodId"))
                    dataGridViewFood.Columns["FoodId"].Visible = false;

                if (dataGridViewFood.Columns.Contains("CategoryId"))
                    dataGridViewFood.Columns["CategoryId"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error : " + ex.Message);
            }
        }

        // =========================
        // GRID CELL CLICK
        // =========================
        private void dataGridViewFood_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewFood.Rows[e.RowIndex];

                textBox1.Text = row.Cells["FoodId"].Value.ToString();
                textBox2.Text = row.Cells["FoodName"].Value.ToString();
                textBox3.Text = row.Cells["Description"].Value.ToString();
                textBox4.Text = row.Cells["Price"].Value.ToString();

                comboBox2.SelectedValue = row.Cells["CategoryId"].Value;
                comboBox1.SelectedValue = row.Cells["VegTypeId"].Value;
            }
        }

        // =========================
        // UPDATE FOOD
        // =========================
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int foodId = Convert.ToInt32(textBox1.Text);

                var food = entities.FoodItems.FirstOrDefault(f => f.FoodId == foodId);

                if (food == null)
                {
                    MessageBox.Show("Food not found");
                    return;
                }

                food.FoodName = textBox2.Text.Trim();
                food.Description = textBox3.Text.Trim();
                food.Price = Convert.ToDecimal(textBox4.Text);
                food.CategoryId = Convert.ToInt32(comboBox2.SelectedValue);
                food.VegTypeId = Convert.ToInt32(comboBox1.SelectedValue);

                entities.SaveChanges();

                MessageBox.Show("Food Updated Successfully");
                ClearFields();
                LoadFoodGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Failed : " + ex.Message);
            }
        }

        // =========================
        // CLEAR
        // =========================
        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;
        }

        // =========================
        // BACK
        // =========================
        private void button3_Click(object sender, EventArgs e)
        {
            AdminDashboard ad = new AdminDashboard();
            ad.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewFood.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select food row to delete");
                    return;
                }

                int foodId =
                    Convert.ToInt32(
                    dataGridViewFood.SelectedRows[0].Cells["FoodId"].Value);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this food item?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (result == DialogResult.Yes)
                {
                    var food = entities.FoodItems.FirstOrDefault(f => f.FoodId == foodId);

                    if (food == null)
                    {
                        MessageBox.Show("Food not found");
                        return;
                    }

                    // SOFT DELETE
                    food.IsAvailable = false;

                    entities.SaveChanges();

                    MessageBox.Show("Food Deleted Successfully");

                    ClearFields();
                    LoadFoodGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete Failed : " + ex.Message);
            }
        }

    }
}

