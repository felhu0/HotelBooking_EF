namespace HotellBokning_EF
{
    partial class FormCreateCustomer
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
            buttonCreateCustomer = new Button();
            label1 = new Label();
            textBoxCustomerName = new TextBox();
            listBoxCustomers = new ListBox();
            buttonCustomerRemove = new Button();
            buttonUpdateCustomer = new Button();
            label2 = new Label();
            textBoxCustomerEmail = new TextBox();
            label3 = new Label();
            textBoxCustomerPhone = new TextBox();
            SuspendLayout();
            // 
            // buttonCreateCustomer
            // 
            buttonCreateCustomer.BackColor = Color.LimeGreen;
            buttonCreateCustomer.Location = new Point(34, 211);
            buttonCreateCustomer.Name = "buttonCreateCustomer";
            buttonCreateCustomer.Size = new Size(89, 23);
            buttonCreateCustomer.TabIndex = 0;
            buttonCreateCustomer.Text = "Skapa kund";
            buttonCreateCustomer.UseVisualStyleBackColor = false;
            buttonCreateCustomer.Click += buttonCreateCustomer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 41);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 1;
            label1.Text = "Kund namn";
            // 
            // textBoxCustomerName
            // 
            textBoxCustomerName.Location = new Point(119, 38);
            textBoxCustomerName.Name = "textBoxCustomerName";
            textBoxCustomerName.Size = new Size(178, 23);
            textBoxCustomerName.TabIndex = 2;
            // 
            // listBoxCustomers
            // 
            listBoxCustomers.FormattingEnabled = true;
            listBoxCustomers.Location = new Point(312, 40);
            listBoxCustomers.Name = "listBoxCustomers";
            listBoxCustomers.Size = new Size(263, 154);
            listBoxCustomers.TabIndex = 3;
            listBoxCustomers.SelectedIndexChanged += listBoxCustomers_SelectedIndexChanged;
            // 
            // buttonCustomerRemove
            // 
            buttonCustomerRemove.BackColor = Color.OrangeRed;
            buttonCustomerRemove.Location = new Point(479, 213);
            buttonCustomerRemove.Name = "buttonCustomerRemove";
            buttonCustomerRemove.Size = new Size(96, 23);
            buttonCustomerRemove.TabIndex = 4;
            buttonCustomerRemove.Text = "Ta bort";
            buttonCustomerRemove.UseVisualStyleBackColor = false;
            buttonCustomerRemove.Click += buttonCustomerRemove_Click;
            // 
            // buttonUpdateCustomer
            // 
            buttonUpdateCustomer.BackColor = Color.Wheat;
            buttonUpdateCustomer.Location = new Point(149, 211);
            buttonUpdateCustomer.Name = "buttonUpdateCustomer";
            buttonUpdateCustomer.Size = new Size(75, 23);
            buttonUpdateCustomer.TabIndex = 5;
            buttonUpdateCustomer.Text = "Uppdatera";
            buttonUpdateCustomer.UseVisualStyleBackColor = false;
            buttonUpdateCustomer.Click += buttonUpdateCustomer_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 98);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 6;
            label2.Text = "Email";
            // 
            // textBoxCustomerEmail
            // 
            textBoxCustomerEmail.Location = new Point(119, 90);
            textBoxCustomerEmail.Name = "textBoxCustomerEmail";
            textBoxCustomerEmail.Size = new Size(178, 23);
            textBoxCustomerEmail.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 151);
            label3.Name = "label3";
            label3.Size = new Size(46, 15);
            label3.TabIndex = 8;
            label3.Text = "Telefon";
            // 
            // textBoxCustomerPhone
            // 
            textBoxCustomerPhone.Location = new Point(119, 148);
            textBoxCustomerPhone.Name = "textBoxCustomerPhone";
            textBoxCustomerPhone.Size = new Size(178, 23);
            textBoxCustomerPhone.TabIndex = 9;
            // 
            // FormCreateCustomer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(596, 326);
            Controls.Add(textBoxCustomerPhone);
            Controls.Add(label3);
            Controls.Add(textBoxCustomerEmail);
            Controls.Add(label2);
            Controls.Add(buttonUpdateCustomer);
            Controls.Add(buttonCustomerRemove);
            Controls.Add(listBoxCustomers);
            Controls.Add(textBoxCustomerName);
            Controls.Add(label1);
            Controls.Add(buttonCreateCustomer);
            Name = "FormCreateCustomer";
            Text = "FormCreateCustomer";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCreateCustomer;
        private Label label1;
        private TextBox textBoxCustomerName;
        private ListBox listBoxCustomers;
        private Button buttonCustomerRemove;
        private Button buttonUpdateCustomer;
        private Label label2;
        private TextBox textBoxCustomerEmail;
        private Label label3;
        private TextBox textBoxCustomerPhone;
    }
}