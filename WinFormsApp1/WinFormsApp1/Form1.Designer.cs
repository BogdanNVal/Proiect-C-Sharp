 namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            username_tb = new TextBox();
            password_tb = new TextBox();
            login_btn = new Button();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            register_btn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Image = (Image)resources.GetObject("label1.Image");
            label1.Location = new Point(85, 187);
            label1.Name = "label1";
            label1.Size = new Size(36, 37);
            label1.TabIndex = 0;
            // 
            // label2
            // 
            label2.Image = (Image)resources.GetObject("label2.Image");
            label2.Location = new Point(86, 281);
            label2.Name = "label2";
            label2.Size = new Size(35, 40);
            label2.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(190, 44);
            label3.Name = "label3";
            label3.Size = new Size(107, 35);
            label3.TabIndex = 2;
            label3.Text = "LOGIN";
            // 
            // username_tb
            // 
            username_tb.BorderStyle = BorderStyle.FixedSingle;
            username_tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            username_tb.Location = new Point(164, 197);
            username_tb.Name = "username_tb";
            username_tb.Size = new Size(229, 27);
            username_tb.TabIndex = 3;
            // 
            // password_tb
            // 
            password_tb.BorderStyle = BorderStyle.FixedSingle;
            password_tb.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            password_tb.Location = new Point(164, 294);
            password_tb.Name = "password_tb";
            password_tb.Size = new Size(229, 27);
            password_tb.TabIndex = 4;
            // 
            // login_btn
            // 
            login_btn.BackColor = Color.FromArgb(37, 99, 235);
            login_btn.FlatStyle = FlatStyle.Flat;
            login_btn.FlatAppearance.BorderSize = 0;
            login_btn.ForeColor = Color.White;
            login_btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login_btn.Location = new Point(164, 400);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(229, 33);
            login_btn.TabIndex = 5;
            login_btn.Text = "LOGIN";
            login_btn.UseVisualStyleBackColor = false;
            login_btn.Click += login_btn_Click;
            // 
            // register_btn
            // 
            register_btn.BackColor = Color.White;
            register_btn.FlatStyle = FlatStyle.Flat;
            register_btn.FlatAppearance.BorderSize = 1;
            register_btn.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            register_btn.ForeColor = Color.FromArgb(37, 99, 235);
            register_btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            register_btn.Location = new Point(164, 445);
            register_btn.Name = "register_btn";
            register_btn.Size = new Size(229, 34);
            register_btn.TabIndex = 8;
            register_btn.Text = "Creeaza cont nou";
            register_btn.UseVisualStyleBackColor = false;
            register_btn.Click += register_btn_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImageLayout = ImageLayout.None;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(66, 33);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(69, 72);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Red;
            label4.Location = new Point(154, 344);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(484, 495);
            Controls.Add(label4);
            Controls.Add(register_btn);
            Controls.Add(pictureBox1);
            Controls.Add(login_btn);
            Controls.Add(password_tb);
            Controls.Add(username_tb);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "LOGIN";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox username_tb;
        private TextBox password_tb;
        private Button login_btn;
        private PictureBox pictureBox1;
        private Label label4;
        private Button register_btn;
    }
}
