namespace ObjectOrientedPractics.View.Tabs
{
    partial class CartsTab
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            panel1 = new Panel();
            AddToCartButton = new Button();
            ItemsListBox = new ListBox();
            label1 = new Label();
            panel2 = new Panel();
            TotalLabel = new Label();
            label7 = new Label();
            DiscountAmountLabel = new Label();
            label6 = new Label();
            label5 = new Label();
            DiscountsCheckedListBox = new CheckedListBox();
            AmountLabel = new Label();
            label4 = new Label();
            ClearCartButton = new Button();
            CreateOrderButton = new Button();
            RemoveItemButton = new Button();
            CartListBox = new ListBox();
            label3 = new Label();
            CustomersComboBox = new ComboBox();
            label2 = new Label();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Controls.Add(panel2, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(700, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(AddToCartButton);
            panel1.Controls.Add(ItemsListBox);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 2);
            panel1.Margin = new Padding(3, 2, 3, 2);
            panel1.Name = "panel1";
            panel1.Size = new Size(274, 446);
            panel1.TabIndex = 0;
            // 
            // AddToCartButton
            // 
            AddToCartButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            AddToCartButton.Location = new Point(3, 406);
            AddToCartButton.Margin = new Padding(3, 2, 3, 2);
            AddToCartButton.Name = "AddToCartButton";
            AddToCartButton.Size = new Size(96, 30);
            AddToCartButton.TabIndex = 2;
            AddToCartButton.Text = "Add To Cart";
            AddToCartButton.UseVisualStyleBackColor = true;
            // 
            // ItemsListBox
            // 
            ItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ItemsListBox.FormattingEnabled = true;
            ItemsListBox.Location = new Point(3, 50);
            ItemsListBox.Margin = new Padding(3, 2, 3, 2);
            ItemsListBox.Name = "ItemsListBox";
            ItemsListBox.Size = new Size(269, 349);
            ItemsListBox.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(3, 23);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Items";
            // 
            // panel2
            // 
            panel2.Controls.Add(TotalLabel);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(DiscountAmountLabel);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(DiscountsCheckedListBox);
            panel2.Controls.Add(AmountLabel);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(ClearCartButton);
            panel2.Controls.Add(CreateOrderButton);
            panel2.Controls.Add(RemoveItemButton);
            panel2.Controls.Add(CartListBox);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(CustomersComboBox);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(283, 2);
            panel2.Margin = new Padding(3, 2, 3, 2);
            panel2.Name = "panel2";
            panel2.Size = new Size(414, 446);
            panel2.TabIndex = 1;
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalLabel.Location = new Point(307, 391);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(31, 15);
            TotalLabel.TabIndex = 15;
            TotalLabel.Text = "0,00";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label7.Location = new Point(307, 368);
            label7.Name = "label7";
            label7.Size = new Size(46, 15);
            label7.TabIndex = 14;
            label7.Text = "TOTAL:";
            // 
            // DiscountAmountLabel
            // 
            DiscountAmountLabel.AutoSize = true;
            DiscountAmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            DiscountAmountLabel.Location = new Point(312, 338);
            DiscountAmountLabel.Name = "DiscountAmountLabel";
            DiscountAmountLabel.Size = new Size(31, 15);
            DiscountAmountLabel.TabIndex = 13;
            DiscountAmountLabel.Text = "0,00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.Location = new Point(284, 314);
            label6.Name = "label6";
            label6.Size = new Size(107, 15);
            label6.TabIndex = 12;
            label6.Text = "Discount Amount:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.Location = new Point(15, 311);
            label5.Name = "label5";
            label5.Size = new Size(64, 15);
            label5.TabIndex = 11;
            label5.Text = "Discounts:";
            // 
            // DiscountsCheckedListBox
            // 
            DiscountsCheckedListBox.FormattingEnabled = true;
            DiscountsCheckedListBox.Location = new Point(3, 328);
            DiscountsCheckedListBox.Margin = new Padding(3, 2, 3, 2);
            DiscountsCheckedListBox.Name = "DiscountsCheckedListBox";
            DiscountsCheckedListBox.Size = new Size(238, 112);
            DiscountsCheckedListBox.TabIndex = 10;
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(342, 248);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(31, 15);
            AmountLabel.TabIndex = 9;
            AmountLabel.Text = "0,00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(335, 227);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 8;
            label4.Text = "Amount:";
            // 
            // ClearCartButton
            // 
            ClearCartButton.Location = new Point(317, 266);
            ClearCartButton.Margin = new Padding(3, 2, 3, 2);
            ClearCartButton.Name = "ClearCartButton";
            ClearCartButton.Size = new Size(83, 30);
            ClearCartButton.TabIndex = 7;
            ClearCartButton.Text = "Clear Cart";
            ClearCartButton.UseVisualStyleBackColor = true;
            // 
            // CreateOrderButton
            // 
            CreateOrderButton.Location = new Point(24, 266);
            CreateOrderButton.Margin = new Padding(3, 2, 3, 2);
            CreateOrderButton.Name = "CreateOrderButton";
            CreateOrderButton.Size = new Size(111, 30);
            CreateOrderButton.TabIndex = 6;
            CreateOrderButton.Text = "Create Order";
            CreateOrderButton.UseVisualStyleBackColor = true;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(205, 266);
            RemoveItemButton.Margin = new Padding(3, 2, 3, 2);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(97, 30);
            RemoveItemButton.TabIndex = 5;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            // 
            // CartListBox
            // 
            CartListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            CartListBox.FormattingEnabled = true;
            CartListBox.Location = new Point(3, 74);
            CartListBox.Margin = new Padding(3, 2, 3, 2);
            CartListBox.Name = "CartListBox";
            CartListBox.Size = new Size(409, 139);
            CartListBox.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 60);
            label3.Name = "label3";
            label3.Size = new Size(32, 15);
            label3.TabIndex = 2;
            label3.Text = "Cart:";
            // 
            // CustomersComboBox
            // 
            CustomersComboBox.FormattingEnabled = true;
            CustomersComboBox.Location = new Point(76, 14);
            CustomersComboBox.Margin = new Padding(3, 2, 3, 2);
            CustomersComboBox.Name = "CustomersComboBox";
            CustomersComboBox.Size = new Size(336, 23);
            CustomersComboBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(15, 16);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 0;
            label2.Text = "Customer:";
            // 
            // CartsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "CartsTab";
            Size = new Size(700, 450);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListBox ItemsListBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button AddToCartButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CustomersComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox CartListBox;
        private System.Windows.Forms.Button RemoveItemButton;
        private System.Windows.Forms.Button CreateOrderButton;
        private System.Windows.Forms.Button ClearCartButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label AmountLabel;
        private System.Windows.Forms.CheckedListBox DiscountsCheckedListBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label DiscountAmountLabel;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label TotalLabel;
    }
}