namespace DMKDZ1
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
            panel1 = new Panel();
            button_add = new Button();
            textBox_profilePictureUrl = new TextBox();
            label_textBox_profilePictureUrl = new Label();
            numericUpDown_age = new NumericUpDown();
            label_numericUpDown_age = new Label();
            textBox_nickname = new TextBox();
            label_textBox_nickname = new Label();
            textBox_name = new TextBox();
            label_textBox_name = new Label();
            flowLayoutPanel_users = new FlowLayoutPanel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_age).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(button_add);
            panel1.Controls.Add(textBox_profilePictureUrl);
            panel1.Controls.Add(label_textBox_profilePictureUrl);
            panel1.Controls.Add(numericUpDown_age);
            panel1.Controls.Add(label_numericUpDown_age);
            panel1.Controls.Add(textBox_nickname);
            panel1.Controls.Add(label_textBox_nickname);
            panel1.Controls.Add(textBox_name);
            panel1.Controls.Add(label_textBox_name);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(278, 293);
            panel1.TabIndex = 0;
            // 
            // button_add
            // 
            button_add.Location = new Point(3, 251);
            button_add.Name = "button_add";
            button_add.Size = new Size(272, 34);
            button_add.TabIndex = 8;
            button_add.Text = "Додати";
            button_add.UseVisualStyleBackColor = true;
            button_add.Click += button_add_Click;
            // 
            // textBox_profilePictureUrl
            // 
            textBox_profilePictureUrl.Location = new Point(3, 214);
            textBox_profilePictureUrl.Name = "textBox_profilePictureUrl";
            textBox_profilePictureUrl.Size = new Size(272, 31);
            textBox_profilePictureUrl.TabIndex = 7;
            // 
            // label_textBox_profilePictureUrl
            // 
            label_textBox_profilePictureUrl.AutoSize = true;
            label_textBox_profilePictureUrl.Location = new Point(3, 186);
            label_textBox_profilePictureUrl.Name = "label_textBox_profilePictureUrl";
            label_textBox_profilePictureUrl.Size = new Size(171, 25);
            label_textBox_profilePictureUrl.TabIndex = 6;
            label_textBox_profilePictureUrl.Text = "Посилання на фото";
            // 
            // numericUpDown_age
            // 
            numericUpDown_age.Location = new Point(3, 152);
            numericUpDown_age.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_age.Name = "numericUpDown_age";
            numericUpDown_age.Size = new Size(272, 31);
            numericUpDown_age.TabIndex = 5;
            numericUpDown_age.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label_numericUpDown_age
            // 
            label_numericUpDown_age.AutoSize = true;
            label_numericUpDown_age.Location = new Point(3, 124);
            label_numericUpDown_age.Name = "label_numericUpDown_age";
            label_numericUpDown_age.Size = new Size(99, 25);
            label_numericUpDown_age.TabIndex = 4;
            label_numericUpDown_age.Text = "Введіть вік";
            // 
            // textBox_nickname
            // 
            textBox_nickname.Location = new Point(3, 90);
            textBox_nickname.Name = "textBox_nickname";
            textBox_nickname.Size = new Size(272, 31);
            textBox_nickname.TabIndex = 3;
            // 
            // label_textBox_nickname
            // 
            label_textBox_nickname.AutoSize = true;
            label_textBox_nickname.Location = new Point(3, 62);
            label_textBox_nickname.Name = "label_textBox_nickname";
            label_textBox_nickname.Size = new Size(141, 25);
            label_textBox_nickname.TabIndex = 2;
            label_textBox_nickname.Text = "Введіть нікнейм";
            // 
            // textBox_name
            // 
            textBox_name.Location = new Point(3, 28);
            textBox_name.Name = "textBox_name";
            textBox_name.Size = new Size(272, 31);
            textBox_name.TabIndex = 1;
            // 
            // label_textBox_name
            // 
            label_textBox_name.AutoSize = true;
            label_textBox_name.Location = new Point(3, 0);
            label_textBox_name.Name = "label_textBox_name";
            label_textBox_name.Size = new Size(102, 25);
            label_textBox_name.TabIndex = 0;
            label_textBox_name.Text = "Введіть імя";
            // 
            // flowLayoutPanel_users
            // 
            flowLayoutPanel_users.AccessibleRole = AccessibleRole.None;
            flowLayoutPanel_users.AutoScroll = true;
            flowLayoutPanel_users.Location = new Point(296, 12);
            flowLayoutPanel_users.Name = "flowLayoutPanel_users";
            flowLayoutPanel_users.Size = new Size(448, 537);
            flowLayoutPanel_users.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(754, 561);
            Controls.Add(flowLayoutPanel_users);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_age).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label_textBox_name;
        private TextBox textBox_nickname;
        private Label label_textBox_nickname;
        private TextBox textBox_name;
        private NumericUpDown numericUpDown_age;
        private Label label_numericUpDown_age;
        private TextBox textBox_profilePictureUrl;
        private Label label_textBox_profilePictureUrl;
        private Button button_add;
        private FlowLayoutPanel flowLayoutPanel_users;
    }
}
