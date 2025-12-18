namespace HotellBokning_EF
{
    partial class FormHotelSearch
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
            dateTimePickerCheckIn = new DateTimePicker();
            dateTimePickerCheckOut = new DateTimePicker();
            buttonSearch = new Button();
            comboBoxRoomType = new ComboBox();
            buttonAddRooms = new Button();
            listBoxRooms = new ListBox();
            comboBoxRoomName = new ComboBox();
            buttonBooking = new Button();
            buttonCreateCustomer = new Button();
            label1 = new Label();
            numericUpDownGuests = new NumericUpDown();
            label2 = new Label();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            labelExtraBeds = new Label();
            labelRoomGuests = new Label();
            labelRoomPrice = new Label();
            labelRoomType = new Label();
            labelRoomName = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGuests).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dateTimePickerCheckIn
            // 
            dateTimePickerCheckIn.Location = new Point(47, 37);
            dateTimePickerCheckIn.Name = "dateTimePickerCheckIn";
            dateTimePickerCheckIn.Size = new Size(158, 23);
            dateTimePickerCheckIn.TabIndex = 1;
            // 
            // dateTimePickerCheckOut
            // 
            dateTimePickerCheckOut.Location = new Point(47, 66);
            dateTimePickerCheckOut.Name = "dateTimePickerCheckOut";
            dateTimePickerCheckOut.Size = new Size(158, 23);
            dateTimePickerCheckOut.TabIndex = 2;
            // 
            // buttonSearch
            // 
            buttonSearch.BackColor = Color.LimeGreen;
            buttonSearch.Location = new Point(411, 66);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(75, 23);
            buttonSearch.TabIndex = 3;
            buttonSearch.Text = "Sök";
            buttonSearch.UseVisualStyleBackColor = false;
            buttonSearch.Click += buttonSearch_Click;
            // 
            // comboBoxRoomType
            // 
            comboBoxRoomType.FormattingEnabled = true;
            comboBoxRoomType.Location = new Point(397, 37);
            comboBoxRoomType.Name = "comboBoxRoomType";
            comboBoxRoomType.Size = new Size(89, 23);
            comboBoxRoomType.TabIndex = 4;
            // 
            // buttonAddRooms
            // 
            buttonAddRooms.BackColor = Color.Turquoise;
            buttonAddRooms.Location = new Point(782, 64);
            buttonAddRooms.Name = "buttonAddRooms";
            buttonAddRooms.Size = new Size(119, 23);
            buttonAddRooms.TabIndex = 5;
            buttonAddRooms.Text = "Lägg till rum";
            buttonAddRooms.UseVisualStyleBackColor = false;
            buttonAddRooms.Click += buttonAddRooms_Click;
            // 
            // listBoxRooms
            // 
            listBoxRooms.FormattingEnabled = true;
            listBoxRooms.Location = new Point(45, 127);
            listBoxRooms.Name = "listBoxRooms";
            listBoxRooms.Size = new Size(441, 274);
            listBoxRooms.TabIndex = 6;
            listBoxRooms.SelectedIndexChanged += listBoxRooms_SelectedIndexChanged;
            // 
            // comboBoxRoomName
            // 
            comboBoxRoomName.FormattingEnabled = true;
            comboBoxRoomName.Location = new Point(221, 37);
            comboBoxRoomName.Name = "comboBoxRoomName";
            comboBoxRoomName.Size = new Size(170, 23);
            comboBoxRoomName.TabIndex = 7;
            // 
            // buttonBooking
            // 
            buttonBooking.BackColor = Color.LimeGreen;
            buttonBooking.Location = new Point(45, 420);
            buttonBooking.Name = "buttonBooking";
            buttonBooking.Size = new Size(116, 23);
            buttonBooking.TabIndex = 8;
            buttonBooking.Text = "Boka rum ";
            buttonBooking.UseVisualStyleBackColor = false;
            buttonBooking.Click += buttonBooking_Click;
            // 
            // buttonCreateCustomer
            // 
            buttonCreateCustomer.BackColor = Color.Turquoise;
            buttonCreateCustomer.Location = new Point(781, 36);
            buttonCreateCustomer.Name = "buttonCreateCustomer";
            buttonCreateCustomer.Size = new Size(120, 23);
            buttonCreateCustomer.TabIndex = 9;
            buttonCreateCustomer.Text = "Skapa kund";
            buttonCreateCustomer.UseVisualStyleBackColor = false;
            buttonCreateCustomer.Click += buttonCreateCustomer_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 109);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 11;
            label1.Text = "Lediga rum";
            label1.Click += label1_Click;
            // 
            // numericUpDownGuests
            // 
            numericUpDownGuests.Location = new Point(312, 66);
            numericUpDownGuests.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDownGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownGuests.Name = "numericUpDownGuests";
            numericUpDownGuests.Size = new Size(79, 23);
            numericUpDownGuests.TabIndex = 12;
            numericUpDownGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(221, 70);
            label2.Name = "label2";
            label2.Size = new Size(74, 15);
            label2.TabIndex = 13;
            label2.Text = "Antal person";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ButtonHighlight;
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(labelExtraBeds);
            groupBox1.Controls.Add(labelRoomGuests);
            groupBox1.Controls.Add(labelRoomPrice);
            groupBox1.Controls.Add(labelRoomType);
            groupBox1.Controls.Add(labelRoomName);
            groupBox1.Location = new Point(518, 129);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(383, 272);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Rum detalj";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(37, 204);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 9;
            label3.Text = "Extra bäddar:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 160);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 8;
            label4.Text = "Max gäster:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 122);
            label5.Name = "label5";
            label5.Size = new Size(73, 15);
            label5.TabIndex = 7;
            label5.Text = "Pris per natt:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(37, 81);
            label6.Name = "label6";
            label6.Size = new Size(29, 15);
            label6.TabIndex = 6;
            label6.Text = "Typ:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(37, 40);
            label7.Name = "label7";
            label7.Size = new Size(71, 15);
            label7.TabIndex = 5;
            label7.Text = "Rumsnamn:";
            // 
            // labelExtraBeds
            // 
            labelExtraBeds.AutoSize = true;
            labelExtraBeds.Location = new Point(168, 204);
            labelExtraBeds.Name = "labelExtraBeds";
            labelExtraBeds.Size = new Size(0, 15);
            labelExtraBeds.TabIndex = 4;
            // 
            // labelRoomGuests
            // 
            labelRoomGuests.AutoSize = true;
            labelRoomGuests.Location = new Point(168, 160);
            labelRoomGuests.Name = "labelRoomGuests";
            labelRoomGuests.Size = new Size(0, 15);
            labelRoomGuests.TabIndex = 3;
            // 
            // labelRoomPrice
            // 
            labelRoomPrice.AutoSize = true;
            labelRoomPrice.Location = new Point(168, 122);
            labelRoomPrice.Name = "labelRoomPrice";
            labelRoomPrice.Size = new Size(0, 15);
            labelRoomPrice.TabIndex = 2;
            // 
            // labelRoomType
            // 
            labelRoomType.AutoSize = true;
            labelRoomType.Location = new Point(168, 81);
            labelRoomType.Name = "labelRoomType";
            labelRoomType.Size = new Size(0, 15);
            labelRoomType.TabIndex = 1;
            // 
            // labelRoomName
            // 
            labelRoomName.AutoSize = true;
            labelRoomName.Location = new Point(168, 40);
            labelRoomName.Name = "labelRoomName";
            labelRoomName.Size = new Size(0, 15);
            labelRoomName.TabIndex = 0;
            // 
            // FormHotelSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(959, 495);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(numericUpDownGuests);
            Controls.Add(label1);
            Controls.Add(buttonCreateCustomer);
            Controls.Add(buttonBooking);
            Controls.Add(comboBoxRoomName);
            Controls.Add(listBoxRooms);
            Controls.Add(buttonAddRooms);
            Controls.Add(comboBoxRoomType);
            Controls.Add(buttonSearch);
            Controls.Add(dateTimePickerCheckOut);
            Controls.Add(dateTimePickerCheckIn);
            Name = "FormHotelSearch";
            Text = "Form1";
            Load += FormHotelSearch_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownGuests).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DateTimePicker dateTimePickerCheckIn;
        private DateTimePicker dateTimePickerCheckOut;
        private Button buttonSearch;
        private ComboBox comboBoxRoomType;
        private Button buttonAddRooms;
        private ListBox listBoxRooms;
        private ComboBox comboBoxRoomName;
        private Button buttonBooking;
        private Button buttonCreateCustomer;
        private Label label1;
        private NumericUpDown numericUpDownGuests;
        private Label label2;
        private GroupBox groupBox1;
        private Label labelExtraBeds;
        private Label labelRoomGuests;
        private Label labelRoomPrice;
        private Label labelRoomType;
        private Label labelRoomName;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}
