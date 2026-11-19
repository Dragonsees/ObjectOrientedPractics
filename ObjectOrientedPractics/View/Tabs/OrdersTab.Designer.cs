namespace ObjectOrientedPractics.View.Tabs
{
    partial class OrdersTab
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
            OrdersDataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Created = new DataGridViewTextBoxColumn();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            label1 = new Label();
            panel2 = new Panel();
            TotalLabel = new Label();
            label10 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            panel3 = new Panel();
            label4 = new Label();
            StatusComboBox = new ComboBox();
            label5 = new Label();
            CreatedTextBox = new TextBox();
            label6 = new Label();
            IdTextBox = new TextBox();
            label7 = new Label();
            PanelPriority = new Panel();
            DeliveryTimeComboBox = new ComboBox();
            label8 = new Label();
            label9 = new Label();
            AmountLabel = new Label();
            label3 = new Label();
            OrderItemsListBox = new ListBox();
            label2 = new Label();
            OrderAddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            Column5 = new DataGridViewTextBoxColumn();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).BeginInit();
            panel2.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            panel3.SuspendLayout();
            PanelPriority.SuspendLayout();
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
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(800, 600);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.Controls.Add(OrdersDataGridView);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(314, 594);
            panel1.TabIndex = 0;
            // 
            // OrdersDataGridView
            // 
            OrdersDataGridView.AllowUserToAddRows = false;
            OrdersDataGridView.AllowUserToDeleteRows = false;
            OrdersDataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrdersDataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            OrdersDataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, Created, Column1, Column2, Column3, Column4, Column5 });
            OrdersDataGridView.Location = new Point(3, 30);
            OrdersDataGridView.Name = "OrdersDataGridView";
            OrdersDataGridView.ReadOnly = true;
            OrdersDataGridView.Size = new Size(311, 561);
            OrdersDataGridView.TabIndex = 1;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.Name = "ID";
            ID.ReadOnly = true;
            // 
            // Created
            // 
            Created.HeaderText = "Created";
            Created.Name = "Created";
            Created.ReadOnly = true;
            // 
            // Column1
            // 
            Column1.HeaderText = "Order Status";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.HeaderText = "Customer Fill Name";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.HeaderText = "Address";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            // 
            // Column4
            // 
            Column4.HeaderText = "Amount";
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(13, 18);
            label1.Name = "label1";
            label1.Size = new Size(45, 15);
            label1.TabIndex = 0;
            label1.Text = "Orders";
            // 
            // panel2
            // 
            panel2.Controls.Add(TotalLabel);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(tableLayoutPanel2);
            panel2.Controls.Add(AmountLabel);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(OrderItemsListBox);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(OrderAddressControl);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(323, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(474, 594);
            panel2.TabIndex = 1;
            // 
            // TotalLabel
            // 
            TotalLabel.AutoSize = true;
            TotalLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            TotalLabel.Location = new Point(382, 563);
            TotalLabel.Name = "TotalLabel";
            TotalLabel.Size = new Size(47, 15);
            TotalLabel.TabIndex = 14;
            TotalLabel.Text = "label11";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label10.Location = new Point(389, 540);
            label10.Name = "label10";
            label10.Size = new Size(37, 15);
            label10.TabIndex = 13;
            label10.Text = "Total:";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(panel3, 0, 0);
            tableLayoutPanel2.Controls.Add(PanelPriority, 1, 0);
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel2.Size = new Size(468, 162);
            tableLayoutPanel2.TabIndex = 12;
            // 
            // panel3
            // 
            panel3.Controls.Add(label4);
            panel3.Controls.Add(StatusComboBox);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(CreatedTextBox);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(IdTextBox);
            panel3.Controls.Add(label7);
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(3, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(228, 156);
            panel3.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(3, 3);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 5;
            label4.Text = "Selected Order";
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(60, 98);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(142, 23);
            StatusComboBox.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 24);
            label5.Name = "label5";
            label5.Size = new Size(21, 15);
            label5.TabIndex = 6;
            label5.Text = "ID:";
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(60, 60);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.Size = new Size(142, 23);
            CreatedTextBox.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 60);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 7;
            label6.Text = "Created:";
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(60, 24);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(142, 23);
            IdTextBox.TabIndex = 9;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(9, 106);
            label7.Name = "label7";
            label7.Size = new Size(42, 15);
            label7.TabIndex = 8;
            label7.Text = "Status:";
            // 
            // PanelPriority
            // 
            PanelPriority.Controls.Add(DeliveryTimeComboBox);
            PanelPriority.Controls.Add(label8);
            PanelPriority.Controls.Add(label9);
            PanelPriority.Dock = DockStyle.Fill;
            PanelPriority.Location = new Point(237, 3);
            PanelPriority.Name = "PanelPriority";
            PanelPriority.Size = new Size(228, 156);
            PanelPriority.TabIndex = 1;
            PanelPriority.Visible = false;
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(91, 41);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(131, 23);
            DeliveryTimeComboBox.TabIndex = 32;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(3, 44);
            label8.Name = "label8";
            label8.Size = new Size(82, 15);
            label8.TabIndex = 31;
            label8.Text = "Delivery Time:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label9.Location = new Point(3, 3);
            label9.Name = "label9";
            label9.Size = new Size(94, 15);
            label9.TabIndex = 30;
            label9.Text = "Priority Options";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(300, 564);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(40, 15);
            AmountLabel.TabIndex = 4;
            AmountLabel.Text = "label4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(300, 540);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 3;
            label3.Text = "Amount:";
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(0, 398);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(471, 139);
            OrderItemsListBox.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(3, 380);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 1;
            label2.Text = "Order Items";
            // 
            // OrderAddressControl
            // 
            OrderAddressControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrderAddressControl.Location = new Point(3, 168);
            OrderAddressControl.Name = "OrderAddressControl";
            OrderAddressControl.Size = new Size(468, 196);
            OrderAddressControl.TabIndex = 0;
            // 
            // Column5
            // 
            Column5.HeaderText = "Total";
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // OrdersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "OrdersTab";
            Size = new Size(800, 600);
            tableLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)OrdersDataGridView).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            PanelPriority.ResumeLayout(false);
            PanelPriority.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panel1;
        private Label label1;
        private DataGridView OrdersDataGridView;
        private Panel panel2;
        private Controls.AddressControl OrderAddressControl;
        private Label label2;
        private ListBox OrderItemsListBox;
        private Label label3;
        private Label AmountLabel;
        private Label label5;
        private Label label4;
        private Label label6;
        private Label label7;
        private TextBox IdTextBox;
        private TextBox CreatedTextBox;
        private ComboBox StatusComboBox;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Created;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel3;
        private Panel PanelPriority;
        private ComboBox DeliveryTimeComboBox;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label TotalLabel;
        private DataGridViewTextBoxColumn Column5;
    }
}
