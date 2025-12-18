namespace HotellBokning_EF
{
    partial class FormAddRooms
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
            comboBoxRoomType = new ComboBox();
            numericUpDownBeds = new NumericUpDown();
            numericUpDownMaxGuests = new NumericUpDown();
            numericUpDownPricePerNight = new NumericUpDown();
            buttonAddRoom = new Button();
            listBoxRooms = new ListBox();
            buttonRemoveRoom = new Button();
            label5 = new Label();
            textBoxRoomName = new TextBox();
            ((System.ComponentModel.ISupportInitialize)numericUpDownBeds).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMaxGuests).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPricePerNight).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 93);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 0;
            label1.Text = "Rum typ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(31, 146);
            label2.Name = "label2";
            label2.Size = new Size(60, 15);
            label2.TabIndex = 1;
            label2.Text = "Extra säng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(31, 199);
            label3.Name = "label3";
            label3.Size = new Size(68, 15);
            label3.TabIndex = 2;
            label3.Text = "Max person";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(31, 256);
            label4.Name = "label4";
            label4.Size = new Size(70, 15);
            label4.TabIndex = 3;
            label4.Text = "Pris per natt";
            // 
            // comboBoxRoomType
            // 
            comboBoxRoomType.FormattingEnabled = true;
            comboBoxRoomType.Location = new Point(132, 90);
            comboBoxRoomType.Name = "comboBoxRoomType";
            comboBoxRoomType.Size = new Size(180, 23);
            comboBoxRoomType.TabIndex = 4;
            // 
            // numericUpDownBeds
            // 
            numericUpDownBeds.Location = new Point(132, 146);
            numericUpDownBeds.Maximum = new decimal(new int[] { 2, 0, 0, 0 });
            numericUpDownBeds.Name = "numericUpDownBeds";
            numericUpDownBeds.Size = new Size(179, 23);
            numericUpDownBeds.TabIndex = 5;
            // 
            // numericUpDownMaxGuests
            // 
            numericUpDownMaxGuests.Location = new Point(132, 199);
            numericUpDownMaxGuests.Maximum = new decimal(new int[] { 4, 0, 0, 0 });
            numericUpDownMaxGuests.Name = "numericUpDownMaxGuests";
            numericUpDownMaxGuests.Size = new Size(179, 23);
            numericUpDownMaxGuests.TabIndex = 6;
            // 
            // numericUpDownPricePerNight
            // 
            numericUpDownPricePerNight.Location = new Point(132, 254);
            numericUpDownPricePerNight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numericUpDownPricePerNight.Name = "numericUpDownPricePerNight";
            numericUpDownPricePerNight.Size = new Size(180, 23);
            numericUpDownPricePerNight.TabIndex = 7;
            // 
            // buttonAddRoom
            // 
            buttonAddRoom.BackColor = Color.LimeGreen;
            buttonAddRoom.Location = new Point(218, 321);
            buttonAddRoom.Name = "buttonAddRoom";
            buttonAddRoom.Size = new Size(93, 23);
            buttonAddRoom.TabIndex = 8;
            buttonAddRoom.Text = "Lägg till rum";
            buttonAddRoom.UseVisualStyleBackColor = false;
            buttonAddRoom.Click += buttonAddRoom_Click;
            // 
            // listBoxRooms
            // 
            listBoxRooms.FormattingEnabled = true;
            listBoxRooms.Location = new Point(367, 41);
            listBoxRooms.Name = "listBoxRooms";
            listBoxRooms.Size = new Size(366, 259);
            listBoxRooms.TabIndex = 9;
            // 
            // buttonRemoveRoom
            // 
            buttonRemoveRoom.BackColor = Color.OrangeRed;
            buttonRemoveRoom.Location = new Point(658, 321);
            buttonRemoveRoom.Name = "buttonRemoveRoom";
            buttonRemoveRoom.Size = new Size(75, 23);
            buttonRemoveRoom.TabIndex = 10;
            buttonRemoveRoom.Text = "Ta bort";
            buttonRemoveRoom.UseVisualStyleBackColor = false;
            buttonRemoveRoom.Click += buttonRemoveRoom_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(30, 49);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 11;
            label5.Text = "Rum namn";
            // 
            // textBoxRoomName
            // 
            textBoxRoomName.Location = new Point(132, 41);
            textBoxRoomName.Name = "textBoxRoomName";
            textBoxRoomName.Size = new Size(179, 23);
            textBoxRoomName.TabIndex = 12;
            // 
            // FormAddRooms
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 393);
            Controls.Add(textBoxRoomName);
            Controls.Add(label5);
            Controls.Add(buttonRemoveRoom);
            Controls.Add(listBoxRooms);
            Controls.Add(buttonAddRoom);
            Controls.Add(numericUpDownPricePerNight);
            Controls.Add(numericUpDownMaxGuests);
            Controls.Add(numericUpDownBeds);
            Controls.Add(comboBoxRoomType);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormAddRooms";
            Text = "FormAddRooms";
            Load += FormAddRooms_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownBeds).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMaxGuests).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPricePerNight).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox comboBoxRoomType;
        private NumericUpDown numericUpDownBeds;
        private NumericUpDown numericUpDownMaxGuests;
        private NumericUpDown numericUpDownPricePerNight;
        private Button buttonAddRoom;
        private ListBox listBoxRooms;
        private Button buttonRemoveRoom;
        private Label label5;
        private TextBox textBoxRoomName;
    }
}