namespace WinFormsApp1
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            Descriere = new Label();
            logo = new PictureBox();
            produsBindingSource = new BindingSource(components);
            pictureBox1 = new PictureBox();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            label10 = new Label();
            comboBox3 = new ComboBox();
            label8 = new Label();
            comboBox2 = new ComboBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            button4 = new Button();
            label1 = new Label();
            listBox1 = new ListBox();
            comboBox1 = new ComboBox();
            button3 = new Button();
            tabPage3 = new TabPage();
            pictureBox2 = new PictureBox();
            label7 = new Label();
            label6 = new Label();
            button6 = new Button();
            button5 = new Button();
            label5 = new Label();
            listBox2 = new ListBox();
            tabPage4 = new TabPage();
            pictureBox5 = new PictureBox();
            pictureBox4 = new PictureBox();
            label9 = new Label();
            decode = new Button();
            pictureBox3 = new PictureBox();
            import = new Button();
            contextMenuStrip1 = new ContextMenuStrip(components);
            btnAdaugaProdus = new Button();
            btnStergeProdus = new Button();
            btnEliminaCos = new Button();
            pnlHeader = new Panel();
            btnLogout = new Button();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            ((System.ComponentModel.ISupportInitialize)produsBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // Descriere
            // 
            Descriere.AutoSize = true;
            Descriere.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            Descriere.ForeColor = Color.FromArgb(30, 41, 59);
            Descriere.Location = new Point(394, 188);
            Descriere.Name = "Descriere";
            Descriere.Size = new Size(106, 28);
            Descriere.TabIndex = 0;
            Descriere.Text = "Descriere:";
            // 
            // logo
            // 
            logo.BackgroundImageLayout = ImageLayout.None;
            logo.Image = (Image)resources.GetObject("logo.Image");
            logo.Location = new Point(40, 6);
            logo.Name = "logo";
            logo.Size = new Size(69, 72);
            logo.TabIndex = 7;
            logo.TabStop = false;
            // 
            // produsBindingSource
            // 
            produsBindingSource.DataSource = typeof(Produse.Produs);
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(895, 193);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(234, 145);
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pictureBox1_Paint;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.RightToLeftLayout = true;
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1351, 513);
            tabControl1.TabIndex = 13;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(245, 247, 250);
            tabPage1.Controls.Add(label10);
            tabPage1.Controls.Add(comboBox3);
            tabPage1.Controls.Add(comboBox2);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(button4);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(listBox1);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Controls.Add(logo);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(Descriere);
            tabPage1.Controls.Add(pictureBox1);
            tabPage1.Controls.Add(btnAdaugaProdus);
            tabPage1.Controls.Add(btnStergeProdus);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1343, 480);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Produse";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label10.ForeColor = Color.FromArgb(30, 41, 59);
            label10.Location = new Point(895, 105);
            label10.Name = "label10";
            label10.Size = new Size(201, 28);
            label10.TabIndex = 27;
            label10.Text = "Alege codul de bare";
            // 
            // comboBox3
            // 
            comboBox3.BackColor = Color.White;
            comboBox3.FlatStyle = FlatStyle.Flat;
            comboBox3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.FormattingEnabled = true;
            comboBox3.Location = new Point(18, 105);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(188, 28);
            comboBox3.TabIndex = 26;
            comboBox3.SelectedIndexChanged += comboBox3_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.FromArgb(37, 99, 235);
            label8.Location = new Point(20, 13);
            label8.Name = "label8";
            label8.Size = new Size(78, 28);
            label8.TabIndex = 25;
            label8.Text = "label8";
            // 
            // comboBox2
            // 
            comboBox2.DropDownHeight = 100;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownWidth = 16;
            comboBox2.FormattingEnabled = true;
            comboBox2.IntegralHeight = false;
            comboBox2.Location = new Point(417, 306);
            comboBox2.MaxDropDownItems = 5;
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(197, 28);
            comboBox2.TabIndex = 24;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(30, 41, 59);
            label4.Location = new Point(394, 264);
            label4.Name = "label4";
            label4.Size = new Size(239, 28);
            label4.TabIndex = 23;
            label4.Text = "Alege cantitate produse";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(30, 41, 59);
            label3.Location = new Point(546, 232);
            label3.Name = "label3";
            label3.Size = new Size(55, 23);
            label3.TabIndex = 22;
            label3.Text = "label3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(30, 41, 59);
            label2.Location = new Point(394, 227);
            label2.Name = "label2";
            label2.Size = new Size(146, 28);
            label2.TabIndex = 21;
            label2.Text = "Data expirare:";
            // 
            // button4
            // 
            button4.BackColor = Color.White;
            button4.FlatStyle = FlatStyle.Flat;
            button4.FlatAppearance.BorderSize = 1;
            button4.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            button4.ForeColor = Color.FromArgb(37, 99, 235);
            button4.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.Location = new Point(895, 400);
            button4.Name = "button4";
            button4.Size = new Size(234, 36);
            button4.TabIndex = 20;
            button4.Text = "Salveaza";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(30, 41, 59);
            label1.Location = new Point(529, 193);
            label1.Name = "label1";
            label1.Size = new Size(55, 23);
            label1.TabIndex = 19;
            label1.Text = "label1";
            // 
            // listBox1
            // 
            listBox1.BorderStyle = BorderStyle.FixedSingle;
            listBox1.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(18, 151);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(196, 304);
            listBox1.TabIndex = 18;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(929, 151);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(148, 28);
            comboBox1.TabIndex = 17;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(37, 99, 235);
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;
            button3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.White;
            button3.ImageAlign = ContentAlignment.TopCenter;
            button3.Location = new Point(440, 351);
            button3.Name = "button3";
            button3.Size = new Size(160, 36);
            button3.TabIndex = 16;
            button3.Text = "Adauga in cos";
            button3.TextAlign = ContentAlignment.BottomCenter;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(245, 247, 250);
            tabPage3.BackgroundImageLayout = ImageLayout.None;
            tabPage3.BorderStyle = BorderStyle.None;
            tabPage3.Controls.Add(pictureBox2);
            tabPage3.Controls.Add(label7);
            tabPage3.Controls.Add(label6);
            tabPage3.Controls.Add(button6);
            tabPage3.Controls.Add(button5);
            tabPage3.Controls.Add(label5);
            tabPage3.Controls.Add(listBox2);
            tabPage3.Controls.Add(btnEliminaCos);
            tabPage3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage3.ForeColor = Color.FromArgb(30, 41, 59);
            tabPage3.Location = new Point(4, 29);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(1343, 480);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Cos de cumparuri";
            // 
            // pictureBox2
            // 
            pictureBox2.BackgroundImageLayout = ImageLayout.None;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(38, 6);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(69, 72);
            pictureBox2.TabIndex = 26;
            pictureBox2.TabStop = false;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.FromArgb(30, 41, 59);
            label7.Location = new Point(681, 168);
            label7.Name = "label7";
            label7.Size = new Size(151, 28);
            label7.TabIndex = 24;
            label7.Text = "Total comanda";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.FromArgb(37, 99, 235);
            label6.Location = new Point(710, 207);
            label6.Name = "label6";
            label6.Size = new Size(18, 28);
            label6.TabIndex = 23;
            label6.Text = " ";
            // 
            // button6
            // 
            button6.BackColor = Color.White;
            button6.FlatStyle = FlatStyle.Flat;
            button6.FlatAppearance.BorderSize = 1;
            button6.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            button6.ForeColor = Color.FromArgb(37, 99, 235);
            button6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.Location = new Point(1080, 246);
            button6.Name = "button6";
            button6.Size = new Size(170, 48);
            button6.TabIndex = 22;
            button6.Text = "Salveaza factura";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(37, 99, 235);
            button5.FlatStyle = FlatStyle.Flat;
            button5.FlatAppearance.BorderSize = 0;
            button5.ForeColor = Color.White;
            button5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.Location = new Point(1080, 129);
            button5.Name = "button5";
            button5.Size = new Size(170, 48);
            button5.TabIndex = 21;
            button5.Text = "Plaseaza comanda";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(30, 41, 59);
            label5.Location = new Point(137, 18);
            label5.Name = "label5";
            label5.Size = new Size(178, 28);
            label5.TabIndex = 20;
            label5.Text = "Cos de cuparaturi";
            // 
            // listBox2
            // 
            listBox2.BorderStyle = BorderStyle.FixedSingle;
            listBox2.FormattingEnabled = true;
            listBox2.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox2.ItemHeight = 24;
            listBox2.Location = new Point(38, 87);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(397, 340);
            listBox2.TabIndex = 19;
            // 
            // btnEliminaCos
            // 
            btnEliminaCos.BackColor = Color.FromArgb(220, 38, 38);
            btnEliminaCos.FlatStyle = FlatStyle.Flat;
            btnEliminaCos.FlatAppearance.BorderSize = 0;
            btnEliminaCos.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEliminaCos.ForeColor = Color.White;
            btnEliminaCos.Location = new Point(38, 433);
            btnEliminaCos.Name = "btnEliminaCos";
            btnEliminaCos.Size = new Size(397, 38);
            btnEliminaCos.TabIndex = 27;
            btnEliminaCos.Text = "Elimina din cos";
            btnEliminaCos.UseVisualStyleBackColor = false;
            btnEliminaCos.Click += btnEliminaCos_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(label8);
            pnlHeader.Controls.Add(btnLogout);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1351, 54);
            pnlHeader.TabIndex = 30;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.BackColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(220, 38, 38);
            btnLogout.ForeColor = Color.FromArgb(220, 38, 38);
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.Location = new Point(1181, 9);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 36);
            btnLogout.TabIndex = 31;
            btnLogout.Text = "Iesi din cont";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.FromArgb(245, 247, 250);
            tabPage4.Controls.Add(pictureBox5);
            tabPage4.Controls.Add(pictureBox4);
            tabPage4.Controls.Add(label9);
            tabPage4.Controls.Add(decode);
            tabPage4.Controls.Add(pictureBox3);
            tabPage4.Controls.Add(import);
            tabPage4.Location = new Point(4, 29);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(1343, 480);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Cod bare";
            // 
            // pictureBox5
            // 
            pictureBox5.Image = (Image)resources.GetObject("pictureBox5.Image");
            pictureBox5.Location = new Point(685, 47);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(593, 364);
            pictureBox5.TabIndex = 28;
            pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.BackgroundImageLayout = ImageLayout.None;
            pictureBox4.Image = (Image)resources.GetObject("pictureBox4.Image");
            pictureBox4.Location = new Point(39, 6);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(69, 72);
            pictureBox4.TabIndex = 27;
            pictureBox4.TabStop = false;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label9.ForeColor = Color.FromArgb(30, 41, 59);
            label9.Location = new Point(30, 137);
            label9.Name = "label9";
            label9.Size = new Size(231, 28);
            label9.TabIndex = 21;
            label9.Text = "Adauga un cod de bare";
            // 
            // decode
            // 
            decode.BackColor = Color.FromArgb(37, 99, 235);
            decode.FlatStyle = FlatStyle.Flat;
            decode.FlatAppearance.BorderSize = 0;
            decode.ForeColor = Color.White;
            decode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            decode.Location = new Point(266, 287);
            decode.Name = "decode";
            decode.Size = new Size(150, 38);
            decode.TabIndex = 2;
            decode.Text = "Scaneaza";
            decode.UseVisualStyleBackColor = false;
            decode.Click += decode_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = Color.White;
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            pictureBox3.Location = new Point(30, 206);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(180, 132);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 1;
            pictureBox3.TabStop = false;
            // 
            // import
            // 
            import.BackColor = Color.White;
            import.FlatStyle = FlatStyle.Flat;
            import.FlatAppearance.BorderSize = 1;
            import.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            import.ForeColor = Color.FromArgb(37, 99, 235);
            import.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 0);
            import.Location = new Point(266, 219);
            import.Name = "import";
            import.Size = new Size(150, 38);
            import.TabIndex = 0;
            import.Text = "Adauga";
            import.UseVisualStyleBackColor = false;
            import.Click += import_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // btnAdaugaProdus
            // 
            btnAdaugaProdus.BackColor = Color.FromArgb(22, 163, 74);
            btnAdaugaProdus.FlatStyle = FlatStyle.Flat;
            btnAdaugaProdus.FlatAppearance.BorderSize = 0;
            btnAdaugaProdus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdaugaProdus.ForeColor = Color.White;
            btnAdaugaProdus.Location = new Point(1129, 20);
            btnAdaugaProdus.Name = "btnAdaugaProdus";
            btnAdaugaProdus.Size = new Size(150, 38);
            btnAdaugaProdus.TabIndex = 28;
            btnAdaugaProdus.Text = "Adauga produs";
            btnAdaugaProdus.UseVisualStyleBackColor = false;
            btnAdaugaProdus.Visible = false;
            btnAdaugaProdus.Click += btnAdaugaProdus_Click;
            // 
            // btnStergeProdus
            // 
            btnStergeProdus.BackColor = Color.FromArgb(220, 38, 38);
            btnStergeProdus.FlatStyle = FlatStyle.Flat;
            btnStergeProdus.FlatAppearance.BorderSize = 0;
            btnStergeProdus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStergeProdus.ForeColor = Color.White;
            btnStergeProdus.Location = new Point(1129, 64);
            btnStergeProdus.Name = "btnStergeProdus";
            btnStergeProdus.Size = new Size(150, 38);
            btnStergeProdus.TabIndex = 29;
            btnStergeProdus.Text = "Sterge produs";
            btnStergeProdus.UseVisualStyleBackColor = false;
            btnStergeProdus.Visible = false;
            btnStergeProdus.Click += btnStergeProdus_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1351, 580);
            Controls.Add(tabControl1);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form2";
            Text = "Site";
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            ((System.ComponentModel.ISupportInitialize)produsBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            tabPage4.ResumeLayout(false);
            tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label Descriere;
        private PictureBox logo;
        private BindingSource produsBindingSource;
        private PictureBox pictureBox1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private ContextMenuStrip contextMenuStrip1;
        private Button button3;
        private TabPage tabPage3;
        private ComboBox comboBox1;
        private ListBox listBox1;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button button4;
        private ComboBox comboBox2;
        private Button button5;
        private Label label5;
        private ListBox listBox2;
        private Button button6;
        private Label label7;
        private Label label6;
        private Label label8;
        private TabPage tabPage4;
        private Button import;
        private PictureBox pictureBox3;
        private Button decode;
        private ComboBox comboBox3;
        private PictureBox pictureBox2;
        private Label label9;
        private PictureBox pictureBox4;
        private PictureBox pictureBox5;
        private Label label10;
        private Button btnAdaugaProdus;
        private Button btnStergeProdus;
        private Button btnEliminaCos;
        private Panel pnlHeader;
        private Button btnLogout;
    }
}