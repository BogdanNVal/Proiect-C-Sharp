using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;
using Facturi;
using Produse;
using Stocuri;
using User;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        private Gestionare stoc;
        private Client client;
        private cod_bare CB = new cod_bare();
        private Produs produs = new Produs();
        private String ean = "";

        /// <summary>
        /// Adevarat daca fereastra a fost inchisa printr-un click pe "Iesi din cont"
        /// (nu prin inchiderea normala a aplicatiei). Form1 verifica acest flag ca
        /// sa stie daca trebuie sa redeschida ecranul de login sau sa inchida aplicatia.
        /// </summary>
        public bool LoggedOut { get; private set; } = false;


        public Form2()
        {
            InitializeComponent();
            stoc = Gestionare.getInstance();
            stoc.citire_bd();

            listBox1.Items.Clear();



            comboBox1.Items.Add("EAN-8");
            comboBox1.Items.Add("EAN-13");

            comboBox1.Enabled = false;
            comboBox2.Enabled = false;
            label1.Text = "";
            label2.Text = "";
            label3.Text = "";
            Descriere.Text = "";


            comboBox3.Items.Add("Produse alimentare");
            comboBox3.Items.Add("Produse nealimentare");

        }

        public void setUser(Client client)
        {
            this.client = client;
            label8.Text = "Welcome " + client.Name;

            btnAdaugaProdus.Visible = client.IsAdmin;
            btnStergeProdus.Visible = client.IsAdmin;
        }

        



        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

            listBox1.Items.Clear();
            if (comboBox3.SelectedIndex == 0)
                foreach (Produs produs in stoc.getPa())
                {
                    listBox1.Items.Add(produs.Denumire + " " + produs.Pret.ToString("F2") + " RON");
                }
            else if (comboBox3.SelectedIndex == 1)
                foreach (Produs produs in stoc.getPna())
                {
                    listBox1.Items.Add(produs.Denumire + " " + produs.Pret.ToString("F2") + " RON");
                }

        }

        



        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


            int i = listBox1.SelectedIndex;

            if (comboBox1.SelectedIndex != -1)
            {
                comboBox1_SelectedIndexChanged(comboBox1, EventArgs.Empty);
            }

            if (comboBox3.SelectedIndex == 0)
            {

                if (i != -1)
                {

                    Descriere.Text = "Descriere";
                    label1.Text = stoc.getPa()[i].Descriere;
                    label2.Text = "Valabilitate";
                    label3.Text = stoc.getPa()[i].Valabilitate;
                    comboBox2.Items.Clear();

                    Produs_alimentar p = stoc.getPa()[i];
                    int inCos = CantitateInCos(p.Cod, alimentar: true);
                    int disponibil = p.Stoc - inCos;

                    for (int k = 1; k <= disponibil; k++)
                    {
                        comboBox2.Items.Add(k);
                    }
                    comboBox2.Enabled = disponibil > 0;
                    comboBox1.Enabled = true;
                }
            }
            else if (comboBox3.SelectedIndex == 1)
            {
                if (i != -1)
                {

                    Descriere.Text = "Descriere";
                    label1.Text = stoc.getPna()[i].Descriere;
                    label2.Text = "Garantie";
                    label3.Text = stoc.getPna()[i].Garantie;
                    comboBox2.Items.Clear();

                    Produs_nealimentar p = stoc.getPna()[i];
                    int inCos = CantitateInCos(p.Cod, alimentar: false);
                    int disponibil = p.Stoc - inCos;

                    for (int k = 1; k <= disponibil; k++)
                    {
                        comboBox2.Items.Add(k);
                    }
                    comboBox2.Enabled = disponibil > 0;
                    comboBox1.Enabled = true;
                }
            }




        }

        /// <summary>
        /// Cantitatea deja adaugata in cos pentru produsul cu codul dat (0 daca nu e in cos).
        /// </summary>
        private int CantitateInCos(int cod, bool alimentar)
        {
            if (client == null) return 0;

            if (alimentar)
            {
                foreach (Produs_alimentar produs in client.Pa)
                    if (produs.Cod == cod) return produs.Stoc;
            }
            else
            {
                foreach (Produs_nealimentar produs in client.Pna)
                    if (produs.Cod == cod) return produs.Stoc;
            }

            return 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int a = listBox1.SelectedIndex;
            if (a == -1)
            {
                MessageBox.Show("Alege un produs");
            }
            else
            {
                int b = comboBox2.SelectedIndex + 1;
                if (b == 0)
                {
                    MessageBox.Show("Alege cantitatea" );
                }
                else
                {

                    if (listBox1.SelectedIndex != -1)
                    {
                        if (comboBox3.SelectedIndex == 0)
                        {
                            Produs_alimentar p = stoc.getPa()[listBox1.SelectedIndex];

                            int inCos = CantitateInCos(p.Cod, alimentar: true);
                            if (inCos + b > p.Stoc)
                            {
                                MessageBox.Show($"Nu mai sunt disponibile atatea produse in stoc.\nStoc disponibil: {p.Stoc - inCos}", "Stoc insuficient", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            bool found = false;
                            foreach (Produs_alimentar produs in client.Pa)
                            {
                                if (produs.Cod == p.Cod)
                                {
                                    produs.Stoc += b;
                                    found = true;
                                    break;
                                }
                            }
                            if (!found)
                            {
                                Produs_alimentar produs = new Produs_alimentar(p.Cod, p.Denumire, p.Descriere, p.Pret, b, p.Cod_Bare.Ean8, p.Cod_Bare.Ean13, p.Valabilitate);
                                client.Pa.Add(produs);
                            }
                        }
                        else if (comboBox3.SelectedIndex == 1)
                        {
                            Produs_nealimentar p = stoc.getPna()[listBox1.SelectedIndex];

                            int inCos = CantitateInCos(p.Cod, alimentar: false);
                            if (inCos + b > p.Stoc)
                            {
                                MessageBox.Show($"Nu mai sunt disponibile atatea produse in stoc.\nStoc disponibil: {p.Stoc - inCos}", "Stoc insuficient", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            bool found = false;
                            foreach (Produs_nealimentar produs in client.Pna)
                            {
                                if (produs.Cod == p.Cod)
                                {
                                    produs.Stoc += b;
                                    found = true;
                                    break;
                                }
                            }
                            if (!found)
                            {
                                Produs_nealimentar produs = new Produs_nealimentar(p.Cod, p.Denumire, p.Descriere, p.Pret, b, p.Cod_Bare.Ean8, p.Cod_Bare.Ean13, p.Garantie);
                                client.Pna.Add(produs);
                            }

                        }



                    }


                    RefreshCartDisplay();

                }
            }
        }

        /// <summary>
        /// Redeseneaza listBox2 (cosul de cumparaturi) pe baza produselor curente
        /// din client.Pa si client.Pna, si actualizeaza totalul comenzii.
        /// </summary>
        private void RefreshCartDisplay()
        {
            listBox2.ResetText();
            listBox2.Items.Clear();
            double total = 0;
            foreach (Produs produs in client.Pa)
            {
                total += produs.Pret * produs.Stoc;
                listBox2.Items.Add($"{produs.Denumire} nr= {produs.Stoc}");
            }
            foreach (Produs produs in client.Pna)
            {
                total += produs.Pret * produs.Stoc;
                listBox2.Items.Add($"{produs.Denumire} nr= {produs.Stoc}");
            }

            label6.Text = total.ToString("F2") + " RON";
        }

        /// <summary>
        /// Elimina din cos produsul selectat in listBox2. Primele elemente din lista
        /// corespund produselor alimentare (client.Pa), iar restul celor nealimentare
        /// (client.Pna), in aceeasi ordine in care sunt afisate.
        /// </summary>
        private void btnEliminaCos_Click(object sender, EventArgs e)
        {
            int i = listBox2.SelectedIndex;
            if (i == -1)
            {
                MessageBox.Show("Alege un produs din cos pentru a-l elimina.", "Niciun produs selectat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (i < client.Pa.Count)
            {
                client.Pa.RemoveAt(i);
            }
            else
            {
                client.Pna.RemoveAt(i - client.Pa.Count);
            }

            RefreshCartDisplay();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (client.Pa.Count > 0 || client.Pna.Count > 0)
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "PDF Files|*.pdf";
                    saveFileDialog.Title = "Salveaza Factura";
                    saveFileDialog.FileName = "factura.pdf";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        Factura factura = new Factura(client);
                        factura.Generare(saveFileDialog.FileName);
                        MessageBox.Show("Factura salvata cu succes in format PDF!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                      
                    }
                }
            }
            else
            {
                MessageBox.Show("Cosul este gol!\nSelecteaza produse", "Cos Gol", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int a = listBox1.SelectedIndex;
            if (comboBox3.SelectedIndex != -1)
            {
                if (comboBox1.SelectedIndex == 0)
                {
                    if (comboBox3.SelectedIndex == 0)
                        ean = stoc.getPa()[a].Cod_Bare.ean_8();
                    else
                        ean = stoc.getPna()[a].Cod_Bare.ean_8();

                    pictureBox1.Width = ean.Length * 2;
                    pictureBox1.Paint += new PaintEventHandler(pictureBox1_Paint);
                    pictureBox1.Invalidate();
                }
                else if (comboBox1.SelectedIndex == 1)
                {
                    if (comboBox3.SelectedIndex == 0)
                        ean = stoc.getPa()[a].Cod_Bare.ean_13();
                    else
                        ean = stoc.getPna()[a].Cod_Bare.ean_13();
                    pictureBox1.Width = ean.Length * 2;
                    pictureBox1.Paint += new PaintEventHandler(pictureBox1_Paint);
                    pictureBox1.Invalidate();
                }
            }
        }

        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int x = 0;
            int lineWidth = 2;
            int lineHeight = pictureBox1.Height;

            if (ean != null)
            {
                foreach (char bit in ean)
                {
                    Color color = (bit == '1') ? Color.Black : Color.White;
                    using (Brush brush = new SolidBrush(color))
                    {
                        g.FillRectangle(brush, x, 0, lineWidth, lineHeight);
                    }
                    x += lineWidth;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SavePictureBoxImage(pictureBox1);
        }

        private void SavePictureBoxImage(PictureBox pictureBox)
        {
            using (Bitmap bitmap = new Bitmap(pictureBox.Width, pictureBox.Height))
            {
                pictureBox.DrawToBitmap(bitmap, new Rectangle(0, 0, pictureBox.Width, pictureBox.Height));
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    // PNG implicit: format fara pierderi, esential ca marginile alb/negru
                    // ale codului de bare sa ramana perfect citibile la scanare ulterioara.
                    saveFileDialog.Filter = "PNG Image|*.png|Bitmap Image|*.bmp|Gif Image|*.gif|JPEG Image|*.jpg";
                    saveFileDialog.FilterIndex = 1;
                    saveFileDialog.Title = "Save an Image File";
                    saveFileDialog.FileName = "cod_bare.png";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        System.Drawing.Imaging.ImageFormat format = System.Drawing.Imaging.ImageFormat.Png;
                        switch (Path.GetExtension(saveFileDialog.FileName).ToLower())
                        {
                            case ".bmp":
                                format = System.Drawing.Imaging.ImageFormat.Bmp;
                                break;
                            case ".gif":
                                format = System.Drawing.Imaging.ImageFormat.Gif;
                                break;
                            case ".png":
                                format = System.Drawing.Imaging.ImageFormat.Png;
                                break;
                        }
                        try
                        {
                            bitmap.Save(saveFileDialog.FileName, format);
                            MessageBox.Show("Imaginea salvata cu succes!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Nu am putut salva imaginea.\n\n" + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private string DecodeBarcode(PictureBox pictureBox)
        {
            Bitmap bitmap = new Bitmap(pictureBox.Image);
            int lineWidth = 2;

            StringBuilder barcode = new StringBuilder();


            for (int x = 0; x < bitmap.Width; x += lineWidth)
            {
                Color pixelColor = bitmap.GetPixel(x, bitmap.Height / 2);


                if (IsDark(pixelColor))
                {
                    barcode.Append("1");
                }
                else
                {
                    barcode.Append("0");
                }
            }

            return barcode.ToString();
        }

        private bool IsDark(Color color)
        {

            int threshold = 128;


            int brightness = (color.R + color.G + color.B) / 3;


            return brightness < threshold;
        }


        private void decode_Click(object sender, EventArgs e)
        {
            if (pictureBox3.Image == null)
            {
                MessageBox.Show("Mai intai importa o imagine cu un cod de bare.", "Nicio imagine", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string d = DecodeBarcode(pictureBox3);

            // Scanarea este suportata doar pentru coduri EAN-8 (67 de bare). Codurile
            // EAN-13 pot fi in continuare generate si salvate din tab-ul "Produse", dar
            // nu pot fi citite inapoi din imagine cu functia de scanare.
            if (d.Length >= 90)
            {
                MessageBox.Show("Scanarea este suportata momentan doar pentru coduri EAN-8.\nCodurile EAN-13 nu pot fi citite din imagine.", "EAN-13 nesuportat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            String s = CB.DecodeEan8(d);

            if (string.IsNullOrEmpty(s))
            {
                MessageBox.Show("Nu am putut citi codul de bare din imagine. Incearca alta imagine.", "Cod ilizibil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Produs p = produs.gaseste_produs(s);

            if (string.IsNullOrEmpty(p.Denumire))
            {
                MessageBox.Show($"Nu exista niciun produs cu codul {s}.", "Produs negasit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Produs: " + p.Denumire + " \npret= " + p.Pret.ToString("F2") + " RON\nDescriere: " + p.Descriere, "Informatii produs");


        }

        private void import_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Select an Image File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Citim fisierul intr-un buffer din memorie in loc sa il incarcam
                    // direct cu Image.FromFile: acea metoda tine fisierul "blocat" cat
                    // timp imaginea e afisata, ceea ce impiedica ulterior salvarea unui
                    // cod de bare nou cu acelasi nume (eroare "fisierul e folosit de alt proces").
                    byte[] bytes = File.ReadAllBytes(openFileDialog.FileName);
                    Image imagineIndependenta;
                    using (MemoryStream ms = new MemoryStream(bytes))
                    using (Image imagineTemporara = Image.FromStream(ms))
                    {
                        imagineIndependenta = new Bitmap(imagineTemporara);
                    }

                    pictureBox3.Image?.Dispose();
                    pictureBox3.Image = imagineIndependenta;
                    pictureBox3.Width = imagineIndependenta.Width;
                    pictureBox3.Height = imagineIndependenta.Height;
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (listBox1.Items.Count > 0)
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Text Files|*.txt";
                    saveFileDialog.Title = "Save Product Codes";
                    saveFileDialog.FileName = "products.txt";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        using (StreamWriter writer = new StreamWriter(saveFileDialog.FileName))
                        {
                            writer.WriteLine(client.Id);

                            foreach (Produs_alimentar produs in client.Pa)
                            {
                                writer.WriteLine(produs.Cod + "/" + produs.Stoc);
                                stoc.actualizare_bd(produs.Cod, produs.Stoc);
                            }
                            foreach (Produs_nealimentar produs in client.Pna)
                            {
                                writer.WriteLine(produs.Cod + "/" + produs.Stoc);
                                stoc.actualizare_bd(produs.Cod, produs.Stoc);
                            }
                        }
                        client.Pa.Clear();
                        client.Pna.Clear();
                        listBox2.ResetText();
                        listBox2.Items.Clear();
                        comboBox1.Items.Clear();
                        comboBox2.Items.Clear();
                        comboBox2.Enabled = false;
                        comboBox1.Enabled = false;
                        Descriere.Text = "";
                        label1.Text = "";
                        label2.Text = "";
                        label3.Text = "";
                        RefreshProductList();
                        label6.Text = "";
                        MessageBox.Show("Comanda finalizata! Produsele ramase fara stoc au fost eliminate din lista.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Cosul este gol!\n Selecteaza produse");
            }
        }



        private void RefreshProductList()
        {
            stoc.getPna().Clear();
            stoc.getPa().Clear();
            stoc.citire_bd();
            comboBox3_SelectedIndexChanged(comboBox3, EventArgs.Empty);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (client != null && (client.Pa.Count > 0 || client.Pna.Count > 0))
            {
                DialogResult confirmCos = MessageBox.Show(
                    "Ai produse in cos care nu au fost comandate. Sigur vrei sa iesi din cont?",
                    "Cos nefinalizat",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmCos != DialogResult.Yes)
                    return;
            }

            DialogResult confirm = MessageBox.Show(
                "Sigur vrei sa iesi din cont?",
                "Confirmare",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            LoggedOut = true;
            Close();
        }

        private void btnAdaugaProdus_Click(object sender, EventArgs e)
        {
            if (client == null || !client.IsAdmin)
            {
                MessageBox.Show("Doar administratorul poate adauga produse.", "Acces interzis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (AddProductForm form = new AddProductForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        stoc.adauga_produs(form.Denumire, form.Descriere, form.Pret, form.Cantitate, form.Categorie, form.Specific, form.Ean8, form.Ean13);
                        RefreshProductList();
                        MessageBox.Show("Produs adaugat cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Nu am putut adauga produsul.\n\n" + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnStergeProdus_Click(object sender, EventArgs e)
        {
            if (client == null || !client.IsAdmin)
            {
                MessageBox.Show("Doar administratorul poate sterge produse.", "Acces interzis", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int i = listBox1.SelectedIndex;
            if (i == -1 || comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Alege un produs din lista pentru a-l sterge.", "Niciun produs selectat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Produs produsDeSters = comboBox3.SelectedIndex == 0 ? (Produs)stoc.getPa()[i] : stoc.getPna()[i];

            DialogResult confirm = MessageBox.Show(
                $"Sigur vrei sa stergi produsul \"{produsDeSters.Denumire}\"?",
                "Confirmare stergere",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                stoc.sterge_produs(produsDeSters.Cod);
                RefreshProductList();
                MessageBox.Show("Produs sters cu succes!", "Succes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Nu am putut sterge produsul.\n\n" + ex.Message, "Eroare", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }

}
