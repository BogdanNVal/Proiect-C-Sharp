using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    /// <summary>
    /// Formular pentru crearea unui cont nou. Contul creat aici are mereu
    /// rolul "user" (nu se poate crea un admin din aceasta fereastra).
    /// </summary>
    public class RegisterForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private Label lblMesaj;
        private Button btnCreeaza;
        private Button btnAnuleaza;

        public RegisterForm()
        {
            Text = "Creeaza cont nou";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(340, 260);
            BackColor = Color.LightSeaGreen;

            int y = 20;
            const int gap = 40;

            Label lblUsername = new Label { Text = "Utilizator:", Location = new Point(15, y), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(130, y - 3), Width = 180 };
            y += gap;

            Label lblPassword = new Label { Text = "Parola:", Location = new Point(15, y), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(130, y - 3), Width = 180, UseSystemPasswordChar = true };
            y += gap;

            Label lblConfirm = new Label { Text = "Confirma parola:", Location = new Point(15, y), AutoSize = true };
            txtConfirmPassword = new TextBox { Location = new Point(130, y - 3), Width = 180, UseSystemPasswordChar = true };
            y += gap;

            lblMesaj = new Label
            {
                Text = "",
                ForeColor = Color.DarkRed,
                Location = new Point(15, y),
                Size = new Size(300, 40),
            };
            y += 45;

            btnCreeaza = new Button
            {
                Text = "Creeaza cont",
                Location = new Point(30, y),
                Width = 140,
                Height = 34,
                BackColor = Color.FromArgb(37, 99, 235),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnCreeaza.FlatAppearance.BorderSize = 0;
            btnCreeaza.Click += BtnCreeaza_Click;

            btnAnuleaza = new Button
            {
                Text = "Anuleaza",
                Location = new Point(180, y),
                Width = 130,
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
                lblUsername, txtUsername,
                lblPassword, txtPassword,
                lblConfirm, txtConfirmPassword,
                lblMesaj,
                btnCreeaza, btnAnuleaza
            });
        }

        private void BtnCreeaza_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                lblMesaj.Text = "Completeaza utilizator si parola.";
                return;
            }

            if (password != confirm)
            {
                lblMesaj.Text = "Parolele nu coincid.";
                return;
            }

            using (SqlConnection conn = new SqlConnection(DbInitializer.ConnectionString))
            {
                try
                {
                    conn.Open();

                    string checkQuery = "SELECT COUNT(*) FROM users WHERE nume = @nume";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@nume", username);
                        int exists = (int)checkCmd.ExecuteScalar();
                        if (exists > 0)
                        {
                            lblMesaj.Text = "Acest utilizator exista deja.";
                            return;
                        }
                    }

                    // Rolul este mereu 'user' - nu se poate crea un admin din acest formular.
                    string insertQuery = "INSERT INTO users (nume, password, rol) VALUES (@nume, @parola, 'user')";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@nume", username);
                        insertCmd.Parameters.AddWithValue("@parola", password);
                        insertCmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Cont creat cu succes! Te poti autentifica acum.", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Nu am putut crea contul.\n\n" + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
