using System;
using System.Collections.Generic;
using System.Drawing;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data;
using Microsoft.VisualBasic.ApplicationServices;
using User;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;




namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Client client;
        public Form1()
        {
            InitializeComponent();
           
            var form2 = new Form2();
            password_tb.UseSystemPasswordChar = true;


        }
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False");

        private void login_btn_Click(object sender, EventArgs e)
        {
            String username, password;

            username = username_tb.Text;
            password = password_tb.Text;

            try
            {
                String querry = "SELECT * FROM users WHERE nume='" + username_tb.Text + "' AND password = '" + password_tb.Text + "' ";
                SqlDataAdapter sda = new SqlDataAdapter(querry, conn);
                DataTable dtable = new DataTable();
                sda.Fill(dtable);
                if (dtable.Rows.Count > 0)
                {   
                    username = username_tb.Text;
                    password = password_tb.Text;
                    DataRow row = dtable.Rows[0];
                    
                        int id = Convert.ToInt32(row["id"]);
                        string rol = row.Table.Columns.Contains("rol") ? row["rol"].ToString() : "user";
                        Client c = new Client(id, username, rol);
                        
                            
                    

                    this.Hide();
                    var form2 = new Form2();
                    form2.setUser(c);
                    form2.Closed += (s, args) =>
                    {
                        if (form2.LoggedOut)
                        {
                            // Utilizatorul a apasat "Iesi din cont": redeschidem ecranul de login.
                            username_tb.Clear();
                            password_tb.Clear();
                            label4.Text = "";
                            this.Show();
                        }
                        else
                        {
                            // Fereastra principala a fost inchisa direct: inchidem toata aplicatia.
                            this.Close();
                        }
                    };
                    form2.Show();




                }
                else
                {
                    
                    password_tb.Clear();
                    label4.Text = "Acest user nu exsta sau parola gresita";

                }
            }
            catch
            {
                MessageBox.Show("Eroare la conectare");

            }
            finally
            {
                conn.Close();
            }

        }

        private void register_btn_Click(object sender, EventArgs e)
        {
            using (RegisterForm form = new RegisterForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    label4.ForeColor = Color.Green;
                    label4.Text = "Cont creat! Te poti autentifica.";
                }
            }
        }
    }
}
