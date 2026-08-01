using System;
using System.Windows.Forms;
using System.Drawing;

namespace WinFormsApp1
{
    /// <summary>
    /// Formular simplu pentru adaugarea unui produs nou in catalog.
    /// Accesibil doar administratorilor, din Form2.
    /// </summary>
    public class AddProductForm : Form
    {
        private TextBox txtDenumire;
        private TextBox txtDescriere;
        private TextBox txtPret;
        private TextBox txtCantitate;
        private ComboBox cmbCategorie;
        private TextBox txtSpecific;
        private Label lblSpecific;
        private TextBox txtEan8;
        private TextBox txtEan13;
        private Button btnSalveaza;
        private Button btnAnuleaza;

        public string Denumire => txtDenumire.Text.Trim();
        public string Descriere => txtDescriere.Text.Trim();
        public double Pret { get; private set; }
        public int Cantitate { get; private set; }
        public string Categorie => cmbCategorie.SelectedIndex == 0 ? "produs_alimentar" : "produs_nealimentar";
        public string Specific => txtSpecific.Text.Trim();
        public string Ean8 => txtEan8.Text.Trim();
        public string Ean13 => txtEan13.Text.Trim();

        public AddProductForm()
        {
            Text = "Adauga produs";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(360, 400);
            BackColor = Color.LightSeaGreen;

            int y = 15;
            const int gap = 40;

            Label lblDenumire = new Label { Text = "Denumire:", Location = new Point(15, y), AutoSize = true };
            txtDenumire = new TextBox { Location = new Point(140, y - 3), Width = 200 };
            y += gap;

            Label lblDescriere = new Label { Text = "Descriere:", Location = new Point(15, y), AutoSize = true };
            txtDescriere = new TextBox { Location = new Point(140, y - 3), Width = 200 };
            y += gap;

            Label lblPret = new Label { Text = "Pret (RON):", Location = new Point(15, y), AutoSize = true };
            txtPret = new TextBox { Location = new Point(140, y - 3), Width = 200 };
            y += gap;

            Label lblCantitate = new Label { Text = "Cantitate:", Location = new Point(15, y), AutoSize = true };
            txtCantitate = new TextBox { Location = new Point(140, y - 3), Width = 200 };
            y += gap;

            Label lblCategorie = new Label { Text = "Categorie:", Location = new Point(15, y), AutoSize = true };
            cmbCategorie = new ComboBox { Location = new Point(140, y - 3), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategorie.Items.Add("Produs alimentar");
            cmbCategorie.Items.Add("Produs nealimentar");
            cmbCategorie.SelectedIndex = 0;
            cmbCategorie.SelectedIndexChanged += (s, e) => UpdateSpecificLabel();
            y += gap;

            lblSpecific = new Label { Text = "Valabilitate:", Location = new Point(15, y), AutoSize = true };
            txtSpecific = new TextBox { Location = new Point(140, y - 3), Width = 200 };
            y += gap;

            Label lblEan8 = new Label { Text = "EAN-8:", Location = new Point(15, y), AutoSize = true };
            txtEan8 = new TextBox { Location = new Point(140, y - 3), Width = 200, MaxLength = 8 };
            y += gap;

            Label lblEan13 = new Label { Text = "EAN-13:", Location = new Point(15, y), AutoSize = true };
            txtEan13 = new TextBox { Location = new Point(140, y - 3), Width = 200, MaxLength = 13 };
            y += gap;

            btnSalveaza = new Button
            {
                Text = "Salveaza",
                Location = new Point(140, y),
                Width = 100,
                Height = 34,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnSalveaza.FlatAppearance.BorderSize = 0;
            btnSalveaza.Click += BtnSalveaza_Click;

            btnAnuleaza = new Button
            {
                Text = "Anuleaza",
                Location = new Point(250, y),
                Width = 100,
                Height = 34,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(37, 99, 235),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnAnuleaza.FlatAppearance.BorderSize = 1;
            btnAnuleaza.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnAnuleaza.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.AddRange(new Control[]
            {
                lblDenumire, txtDenumire,
                lblDescriere, txtDescriere,
                lblPret, txtPret,
                lblCantitate, txtCantitate,
                lblCategorie, cmbCategorie,
                lblSpecific, txtSpecific,
                lblEan8, txtEan8,
                lblEan13, txtEan13,
                btnSalveaza, btnAnuleaza
            });
        }

        private void UpdateSpecificLabel()
        {
            lblSpecific.Text = cmbCategorie.SelectedIndex == 0 ? "Valabilitate:" : "Garantie:";
        }

        private void BtnSalveaza_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDenumire.Text))
            {
                MessageBox.Show("Introdu denumirea produsului.", "Date lipsa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtPret.Text, out double pret) || pret < 0)
            {
                MessageBox.Show("Pretul trebuie sa fie un numar valid.", "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCantitate.Text, out int cantitate) || cantitate < 0)
            {
                MessageBox.Show("Cantitatea trebuie sa fie un numar intreg valid.", "Date invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Pret = pret;
            Cantitate = cantitate;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
