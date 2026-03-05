namespace OnlineFoodDelivery
{
    partial class OrdersForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.CancelOrder = new System.Windows.Forms.Button();
            this.button2_Click = new System.Windows.Forms.Button();
            this.button3_Click = new System.Windows.Forms.Button();
            this.btnDeliver = new System.Windows.Forms.Button();
            this.txtEarnings = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.Color.LightCoral;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(523, 13);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(482, 269);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // CancelOrder
            // 
            this.CancelOrder.Location = new System.Drawing.Point(269, 60);
            this.CancelOrder.Margin = new System.Windows.Forms.Padding(4);
            this.CancelOrder.Name = "CancelOrder";
            this.CancelOrder.Size = new System.Drawing.Size(128, 30);
            this.CancelOrder.TabIndex = 1;
            this.CancelOrder.Text = "Cancel Order";
            this.CancelOrder.UseVisualStyleBackColor = true;
            this.CancelOrder.Click += new System.EventHandler(this.CancelOrder_Click);
            // 
            // button2_Click
            // 
            this.button2_Click.Location = new System.Drawing.Point(269, 163);
            this.button2_Click.Margin = new System.Windows.Forms.Padding(4);
            this.button2_Click.Name = "button2_Click";
            this.button2_Click.Size = new System.Drawing.Size(128, 30);
            this.button2_Click.TabIndex = 2;
            this.button2_Click.Text = "Refresh";
            this.button2_Click.UseVisualStyleBackColor = true;
            this.button2_Click.Click += new System.EventHandler(this.button2_Click_Click);
            // 
            // button3_Click
            // 
            this.button3_Click.Location = new System.Drawing.Point(269, 252);
            this.button3_Click.Margin = new System.Windows.Forms.Padding(4);
            this.button3_Click.Name = "button3_Click";
            this.button3_Click.Size = new System.Drawing.Size(128, 30);
            this.button3_Click.TabIndex = 3;
            this.button3_Click.Text = "Back";
            this.button3_Click.UseVisualStyleBackColor = true;
            this.button3_Click.Click += new System.EventHandler(this.button3_Click_Click);
            // 
            // btnDeliver
            // 
            this.btnDeliver.Location = new System.Drawing.Point(269, 113);
            this.btnDeliver.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeliver.Name = "btnDeliver";
            this.btnDeliver.Size = new System.Drawing.Size(128, 30);
            this.btnDeliver.TabIndex = 4;
            this.btnDeliver.Text = "Deliver Order";
            this.btnDeliver.UseVisualStyleBackColor = true;
            this.btnDeliver.Click += new System.EventHandler(this.btnDeliver_Click_1);
            // 
            // txtEarnings
            // 
            this.txtEarnings.Location = new System.Drawing.Point(250, 395);
            this.txtEarnings.Name = "txtEarnings";
            this.txtEarnings.ReadOnly = true;
            this.txtEarnings.Size = new System.Drawing.Size(100, 25);
            this.txtEarnings.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Nirmala UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(97, 395);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 21);
            this.label1.TabIndex = 6;
            this.label1.Text = "Admin Earnings";
            // 
            // OrdersForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::OnlineFoodDelivery.Properties.Resources.pngtree_street_food_market_with_grilled_skewers_bbq_pork_skew_image_165951781;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1067, 588);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtEarnings);
            this.Controls.Add(this.btnDeliver);
            this.Controls.Add(this.button3_Click);
            this.Controls.Add(this.button2_Click);
            this.Controls.Add(this.CancelOrder);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Nirmala UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "OrdersForm";
            this.Text = "OrdersForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button CancelOrder;
        private System.Windows.Forms.Button button2_Click;
        private System.Windows.Forms.Button button3_Click;
        private System.Windows.Forms.Button btnDeliver;
        private System.Windows.Forms.TextBox txtEarnings;
        private System.Windows.Forms.Label label1;
    }
}