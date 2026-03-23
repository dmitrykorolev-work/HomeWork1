using System.Xml.Linq;

namespace DMKDZ1
{
    partial class UserPanel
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox_pp = new PictureBox();
            label_name = new Label();
            label_nickname = new Label();
            label_age = new Label();
            button_delete = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox_pp).BeginInit();
            SuspendLayout();
            // 
            // pictureBox_pp
            // 
            pictureBox_pp.BackgroundImageLayout = ImageLayout.None;
            pictureBox_pp.Location = new Point(3, 3);
            pictureBox_pp.Name = "pictureBox_pp";
            pictureBox_pp.Size = new Size(96, 96);
            pictureBox_pp.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox_pp.TabIndex = 0;
            pictureBox_pp.TabStop = false;
            // 
            // label_name
            // 
            label_name.AutoEllipsis = true;
            label_name.Font = new Font("Segoe UI", 16F);
            label_name.Location = new Point(105, 3);
            label_name.Name = "label_name";
            label_name.Size = new Size(308, 45);
            label_name.TabIndex = 1;
            label_name.Text = "Name";
            // 
            // label_nickname
            // 
            label_nickname.AutoEllipsis = true;
            label_nickname.ForeColor = Color.DodgerBlue;
            label_nickname.Location = new Point(105, 48);
            label_nickname.Name = "label_nickname";
            label_nickname.Size = new Size(308, 25);
            label_nickname.TabIndex = 2;
            label_nickname.Text = "username";
            // 
            // label_age
            // 
            label_age.AutoSize = true;
            label_age.ForeColor = Color.Green;
            label_age.Location = new Point(3, 116);
            label_age.Name = "label_age";
            label_age.Size = new Size(44, 25);
            label_age.TabIndex = 3;
            label_age.Text = "Age";
            // 
            // button_delete
            // 
            button_delete.Location = new Point(301, 107);
            button_delete.Name = "button_delete";
            button_delete.Size = new Size(112, 34);
            button_delete.TabIndex = 4;
            button_delete.Text = "Delete";
            button_delete.UseVisualStyleBackColor = true;
            button_delete.Click += button_delete_Click;
            // 
            // UserPanel
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button_delete);
            Controls.Add(label_age);
            Controls.Add(label_nickname);
            Controls.Add(label_name);
            Controls.Add(pictureBox_pp);
            Name = "UserPanel";
            Size = new Size(416, 144);
            ((System.ComponentModel.ISupportInitialize)pictureBox_pp).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox_pp;
        private Label label_name;
        private Label label_nickname;
        private Label label_age;
        private Button button_delete;
    }
}
