namespace HotellBokning_EF
{
    partial class FormHotelBooking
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            comboBoxRoomName = new ComboBox();
            dateTimePickerCheckIn = new DateTimePicker();
            dateTimePickerCheckOut = new DateTimePicker();
            numericUpDownGuests = new NumericUpDown();
            buttonBook = new Button();
            comboBoxCustomerName = new ComboBox();
            label6 = new Label();
            numericUpDownBeds = new NumericUpDown();
            listBoxBooking = new ListBox();
            buttonBookingRemove = new Button();
            buttonUpdate = new Button();
            buttonRegisterPayment = new Button();
            label7 = new Label();
            buttonCancelBooking = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDownGuests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBeds).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(56, 93);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "Kund ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(56, 152);
            label2.Name = "label2";
            label2.Size = new Size(32, 15);
            label2.TabIndex = 1;
            label2.Text = "Rum";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(56, 224);
            label3.Name = "label3";
            label3.Size = new Size(53, 15);
            label3.TabIndex = 2;
            label3.Text = "Check in";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(56, 289);
            label4.Name = "label4";
            label4.Size = new Size(61, 15);
            label4.TabIndex = 3;
            label4.Text = "Check out";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(56, 400);
            label5.Name = "label5";
            label5.Size = new Size(74, 15);
            label5.TabIndex = 4;
            label5.Text = "Antal person";
            // 
            // comboBoxRoomName
            // 
            comboBoxRoomName.FormattingEnabled = true;
            comboBoxRoomName.Location = new Point(190, 155);
            comboBoxRoomName.Name = "comboBoxRoomName";
            comboBoxRoomName.Size = new Size(201, 23);
            comboBoxRoomName.TabIndex = 6;
            comboBoxRoomName.SelectedIndexChanged += comboBoxRoomName_SelectedIndexChanged;
            // 
            // dateTimePickerCheckIn
            // 
            dateTimePickerCheckIn.Location = new Point(191, 228);
            dateTimePickerCheckIn.Name = "dateTimePickerCheckIn";
            dateTimePickerCheckIn.Size = new Size(200, 23);
            dateTimePickerCheckIn.TabIndex = 7;
            // 
            // dateTimePickerCheckOut
            // 
            dateTimePickerCheckOut.Location = new Point(191, 289);
            dateTimePickerCheckOut.Name = "dateTimePickerCheckOut";
            dateTimePickerCheckOut.Size = new Size(200, 23);
            dateTimePickerCheckOut.TabIndex = 8;
            // 
            // numericUpDownGuests
            // 
            numericUpDownGuests.Location = new Point(191, 392);
            numericUpDownGuests.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDownGuests.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownGuests.Name = "numericUpDownGuests";
            numericUpDownGuests.Size = new Size(200, 23);
            numericUpDownGuests.TabIndex = 9;
            numericUpDownGuests.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // buttonBook
            // 
            buttonBook.BackColor = Color.LimeGreen;
            buttonBook.Location = new Point(316, 468);
            buttonBook.Name = "buttonBook";
            buttonBook.Size = new Size(75, 23);
            buttonBook.TabIndex = 10;
            buttonBook.Text = "Boka";
            buttonBook.UseVisualStyleBackColor = false;
            buttonBook.Click += buttonBook_Click;
            // 
            // comboBoxCustomerName
            // 
            comboBoxCustomerName.FormattingEnabled = true;
            comboBoxCustomerName.Location = new Point(190, 90);
            comboBoxCustomerName.Name = "comboBoxCustomerName";
            comboBoxCustomerName.Size = new Size(201, 23);
            comboBoxCustomerName.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(56, 341);
            label6.Name = "label6";
            label6.Size = new Size(60, 15);
            label6.TabIndex = 12;
            label6.Text = "Extra säng";
            // 
            // numericUpDownBeds
            // 
            numericUpDownBeds.Location = new Point(190, 341);
            numericUpDownBeds.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownBeds.Name = "numericUpDownBeds";
            numericUpDownBeds.Size = new Size(200, 23);
            numericUpDownBeds.TabIndex = 13;
            // 
            // listBoxBooking
            // 
            listBoxBooking.FormattingEnabled = true;
            listBoxBooking.Location = new Point(448, 106);
            listBoxBooking.Name = "listBoxBooking";
            listBoxBooking.Size = new Size(674, 304);
            listBoxBooking.TabIndex = 14;
            // 
            // buttonBookingRemove
            // 
            buttonBookingRemove.BackColor = Color.OrangeRed;
            buttonBookingRemove.Location = new Point(1047, 468);
            buttonBookingRemove.Name = "buttonBookingRemove";
            buttonBookingRemove.Size = new Size(75, 23);
            buttonBookingRemove.TabIndex = 15;
            buttonBookingRemove.Text = "Ta bort";
            buttonBookingRemove.UseVisualStyleBackColor = false;
            buttonBookingRemove.Click += buttonBookingRemove_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.BackColor = Color.Orange;
            buttonUpdate.Location = new Point(859, 468);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(75, 23);
            buttonUpdate.TabIndex = 16;
            buttonUpdate.Text = "Uppdatera";
            buttonUpdate.UseVisualStyleBackColor = false;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonRegisterPayment
            // 
            buttonRegisterPayment.BackColor = Color.LimeGreen;
            buttonRegisterPayment.Location = new Point(708, 468);
            buttonRegisterPayment.Name = "buttonRegisterPayment";
            buttonRegisterPayment.Size = new Size(134, 23);
            buttonRegisterPayment.TabIndex = 17;
            buttonRegisterPayment.Text = "Registrera betalning";
            buttonRegisterPayment.UseVisualStyleBackColor = false;
            buttonRegisterPayment.Click += buttonRegisterPayment_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(448, 90);
            label7.Name = "label7";
            label7.Size = new Size(61, 15);
            label7.TabIndex = 18;
            label7.Text = "Bokningar";
            // 
            // buttonCancelBooking
            // 
            buttonCancelBooking.Location = new Point(953, 468);
            buttonCancelBooking.Name = "buttonCancelBooking";
            buttonCancelBooking.Size = new Size(75, 23);
            buttonCancelBooking.TabIndex = 19;
            buttonCancelBooking.Text = "Avboka";
            buttonCancelBooking.UseVisualStyleBackColor = true;
            buttonCancelBooking.Click += buttonCancelBooking_Click;
            // 
            // FormHotelBooking
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 697);
            Controls.Add(buttonCancelBooking);
            Controls.Add(label7);
            Controls.Add(buttonRegisterPayment);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonBookingRemove);
            Controls.Add(listBoxBooking);
            Controls.Add(numericUpDownBeds);
            Controls.Add(label6);
            Controls.Add(comboBoxCustomerName);
            Controls.Add(buttonBook);
            Controls.Add(numericUpDownGuests);
            Controls.Add(dateTimePickerCheckOut);
            Controls.Add(dateTimePickerCheckIn);
            Controls.Add(comboBoxRoomName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormHotelBooking";
            Text = "FormHotelBooking";
            Load += FormHotelBooking_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownGuests).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBeds).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox comboBoxRoomName;
        private DateTimePicker dateTimePickerCheckIn;
        private DateTimePicker dateTimePickerCheckOut;
        private NumericUpDown numericUpDownGuests;
        private Button buttonBook;
        private ComboBox comboBoxCustomerName;
        private Label label6;
        private NumericUpDown numericUpDownBeds;
        private ListBox listBoxBooking;
        private Button buttonBookingRemove;
        private Button buttonUpdate;
        private Button buttonRegisterPayment;
        private Label label7;
        private Button buttonCancelBooking;
    }
}