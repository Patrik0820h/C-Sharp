namespace WebShop.WinForms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCategories = new Button();
            btnProducts = new Button();
            btnCustomers = new Button();
            btnOrders = new Button();
            btnOrderItems = new Button();
            txtKereses = new TextBox();
            label1 = new Label();
            dgvAdatok = new DataGridView();
            btnKilepes = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAdatok).BeginInit();
            SuspendLayout();
            // 
            // btnCategories
            // 
            btnCategories.Location = new Point(59, 27);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(93, 38);
            btnCategories.TabIndex = 0;
            btnCategories.Text = "Categories";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnProducts
            // 
            btnProducts.Location = new Point(200, 27);
            btnProducts.Name = "btnProducts";
            btnProducts.Size = new Size(93, 38);
            btnProducts.TabIndex = 1;
            btnProducts.Text = "Products";
            btnProducts.UseVisualStyleBackColor = true;
            btnProducts.Click += btnProducts_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Location = new Point(342, 27);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(93, 38);
            btnCustomers.TabIndex = 2;
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnOrders
            // 
            btnOrders.Location = new Point(486, 27);
            btnOrders.Name = "btnOrders";
            btnOrders.Size = new Size(93, 38);
            btnOrders.TabIndex = 3;
            btnOrders.Text = "Orders";
            btnOrders.UseVisualStyleBackColor = true;
            btnOrders.Click += btnOrders_Click;
            // 
            // btnOrderItems
            // 
            btnOrderItems.Location = new Point(626, 27);
            btnOrderItems.Name = "btnOrderItems";
            btnOrderItems.Size = new Size(93, 38);
            btnOrderItems.TabIndex = 4;
            btnOrderItems.Text = "OrderItems";
            btnOrderItems.UseVisualStyleBackColor = true;
            btnOrderItems.Click += btnOrderItems_Click;
            // 
            // txtKereses
            // 
            txtKereses.Location = new Point(200, 97);
            txtKereses.Name = "txtKereses";
            txtKereses.Size = new Size(519, 23);
            txtKereses.TabIndex = 5;
            txtKereses.TextChanged += txtKereses_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(103, 100);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 6;
            label1.Text = "Kereses:";
            // 
            // dgvAdatok
            // 
            dgvAdatok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAdatok.Location = new Point(59, 141);
            dgvAdatok.Name = "dgvAdatok";
            dgvAdatok.Size = new Size(660, 263);
            dgvAdatok.TabIndex = 7;
            // 
            // btnKilepes
            // 
            btnKilepes.Location = new Point(342, 415);
            btnKilepes.Name = "btnKilepes";
            btnKilepes.Size = new Size(93, 23);
            btnKilepes.TabIndex = 8;
            btnKilepes.Text = "Kilépés";
            btnKilepes.UseVisualStyleBackColor = true;
            btnKilepes.Click += btnKilepes_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnKilepes);
            Controls.Add(dgvAdatok);
            Controls.Add(label1);
            Controls.Add(txtKereses);
            Controls.Add(btnOrderItems);
            Controls.Add(btnOrders);
            Controls.Add(btnCustomers);
            Controls.Add(btnProducts);
            Controls.Add(btnCategories);
            Name = "Form1";
            Text = "WEBSHOP MANAGER";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAdatok).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCategories;
        private Button btnProducts;
        private Button btnCustomers;
        private Button btnOrders;
        private Button btnOrderItems;
        private TextBox txtKereses;
        private Label label1;
        private DataGridView dgvAdatok;
        private Button btnKilepes;
    }
}
