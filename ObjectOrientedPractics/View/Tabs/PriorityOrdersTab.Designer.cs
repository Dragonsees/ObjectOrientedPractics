namespace ObjectOrientedPractics.View.Tabs
{
    partial class PriorityOrdersTab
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
            StatusComboBox = new ComboBox();
            CreatedTextBox = new TextBox();
            IdTextBox = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            AmountLabel = new Label();
            label3 = new Label();
            OrderItemsListBox = new ListBox();
            label2 = new Label();
            OrderAddressControl = new ObjectOrientedPractics.View.Controls.AddressControl();
            AddBItemButton = new Button();
            RemoveItemButton = new Button();
            ClearOrderButton = new Button();
            label1 = new Label();
            label8 = new Label();
            DeliveryTimeComboBox = new ComboBox();
            SuspendLayout();
            // 
            // StatusComboBox
            // 
            StatusComboBox.FormattingEnabled = true;
            StatusComboBox.Location = new Point(96, 101);
            StatusComboBox.Name = "StatusComboBox";
            StatusComboBox.Size = new Size(142, 23);
            StatusComboBox.TabIndex = 23;
            // 
            // CreatedTextBox
            // 
            CreatedTextBox.Location = new Point(96, 72);
            CreatedTextBox.Name = "CreatedTextBox";
            CreatedTextBox.Size = new Size(142, 23);
            CreatedTextBox.TabIndex = 22;
            // 
            // IdTextBox
            // 
            IdTextBox.Location = new Point(96, 44);
            IdTextBox.Name = "IdTextBox";
            IdTextBox.ReadOnly = true;
            IdTextBox.Size = new Size(142, 23);
            IdTextBox.TabIndex = 21;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(25, 109);
            label7.Name = "label7";
            label7.Size = new Size(42, 15);
            label7.TabIndex = 20;
            label7.Text = "Status:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(25, 76);
            label6.Name = "label6";
            label6.Size = new Size(51, 15);
            label6.TabIndex = 19;
            label6.Text = "Created:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(25, 47);
            label5.Name = "label5";
            label5.Size = new Size(21, 15);
            label5.TabIndex = 18;
            label5.Text = "ID:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.Location = new Point(25, 20);
            label4.Name = "label4";
            label4.Size = new Size(92, 15);
            label4.TabIndex = 17;
            label4.Text = "Selected Order";
            // 
            // AmountLabel
            // 
            AmountLabel.AutoSize = true;
            AmountLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AmountLabel.Location = new Point(400, 562);
            AmountLabel.Name = "AmountLabel";
            AmountLabel.Size = new Size(40, 15);
            AmountLabel.TabIndex = 16;
            AmountLabel.Text = "label4";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.Location = new Point(400, 536);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 15;
            label3.Text = "Amount:";
            // 
            // OrderItemsListBox
            // 
            OrderItemsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            OrderItemsListBox.FormattingEnabled = true;
            OrderItemsListBox.Location = new Point(10, 385);
            OrderItemsListBox.Name = "OrderItemsListBox";
            OrderItemsListBox.Size = new Size(471, 139);
            OrderItemsListBox.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.Location = new Point(25, 356);
            label2.Name = "label2";
            label2.Size = new Size(75, 15);
            label2.TabIndex = 13;
            label2.Text = "Order Items";
            // 
            // OrderAddressControl
            // 
            OrderAddressControl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            OrderAddressControl.Location = new Point(16, 145);
            OrderAddressControl.Name = "OrderAddressControl";
            OrderAddressControl.Size = new Size(468, 208);
            OrderAddressControl.TabIndex = 12;
            // 
            // AddBItemButton
            // 
            AddBItemButton.Location = new Point(10, 564);
            AddBItemButton.Name = "AddBItemButton";
            AddBItemButton.Size = new Size(90, 31);
            AddBItemButton.TabIndex = 24;
            AddBItemButton.Text = "Add Item";
            AddBItemButton.UseVisualStyleBackColor = true;
            // 
            // RemoveItemButton
            // 
            RemoveItemButton.Location = new Point(106, 564);
            RemoveItemButton.Name = "RemoveItemButton";
            RemoveItemButton.Size = new Size(113, 31);
            RemoveItemButton.TabIndex = 25;
            RemoveItemButton.Text = "Remove Item";
            RemoveItemButton.UseVisualStyleBackColor = true;
            // 
            // ClearOrderButton
            // 
            ClearOrderButton.Location = new Point(225, 564);
            ClearOrderButton.Name = "ClearOrderButton";
            ClearOrderButton.Size = new Size(89, 33);
            ClearOrderButton.TabIndex = 26;
            ClearOrderButton.Text = "Clear Order";
            ClearOrderButton.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(337, 28);
            label1.Name = "label1";
            label1.Size = new Size(94, 15);
            label1.TabIndex = 27;
            label1.Text = "Priority Options";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(348, 64);
            label8.Name = "label8";
            label8.Size = new Size(82, 15);
            label8.TabIndex = 28;
            label8.Text = "Delivery Time:";
            // 
            // DeliveryTimeComboBox
            // 
            DeliveryTimeComboBox.FormattingEnabled = true;
            DeliveryTimeComboBox.Location = new Point(436, 61);
            DeliveryTimeComboBox.Name = "DeliveryTimeComboBox";
            DeliveryTimeComboBox.Size = new Size(178, 23);
            DeliveryTimeComboBox.TabIndex = 29;
            // 
            // PriorityOrdersTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(DeliveryTimeComboBox);
            Controls.Add(label8);
            Controls.Add(label1);
            Controls.Add(ClearOrderButton);
            Controls.Add(RemoveItemButton);
            Controls.Add(AddBItemButton);
            Controls.Add(StatusComboBox);
            Controls.Add(CreatedTextBox);
            Controls.Add(IdTextBox);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(AmountLabel);
            Controls.Add(label3);
            Controls.Add(OrderItemsListBox);
            Controls.Add(label2);
            Controls.Add(OrderAddressControl);
            Name = "PriorityOrdersTab";
            Size = new Size(800, 600);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox StatusComboBox;
        private TextBox CreatedTextBox;
        private TextBox IdTextBox;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label AmountLabel;
        private Label label3;
        private ListBox OrderItemsListBox;
        private Label label2;
        private Controls.AddressControl OrderAddressControl;
        private Button AddBItemButton;
        private Button RemoveItemButton;
        private Button ClearOrderButton;
        private Label label1;
        private Label label8;
        private ComboBox DeliveryTimeComboBox;
    }
}
