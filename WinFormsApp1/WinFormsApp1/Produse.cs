using System;
using System.Collections.Specialized;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Produse
{
    public class Produs
    {
        int cod;
        String denumire;
        String descriere;
        double pret;
        int stoc;
        cod_bare cod_Bare;
        
        public Produs()
        {

        }
        public Produs(int cod, String denumire, String descriere, double pret, int stoc, String ean8, String ean13)
        {
            this.cod = cod;
            this.denumire = denumire;
            this.descriere = descriere;
            this.pret = pret;
            this.stoc = stoc;
            this.cod_Bare = new cod_bare();
            this.cod_Bare.Ean8 = ean8;
            this.cod_Bare.Ean13 = ean13;

        }

        public int Cod
        {
            get
            {
                return cod;
            }
            set
            {
                this.cod = value;
            }
        }
        public String Denumire
        {
            get
            {
                return denumire;
            }
            set
            {
                this.denumire = value;
            }
        }
        public String Descriere
        {
            get
            {
                return descriere;
            }
            set
            {
                this.descriere = value;
            }
        }
        public double Pret
        {
            get
            {
                return pret;
            }
            set
            {
                this.pret = value;
            }
        }
        public int Stoc
        {
            get
            {
                return stoc;
            }
            set
            {
                this.stoc = value;
            }
        }
        public cod_bare Cod_Bare
        {
            get
            {
                return cod_Bare;
            }
            set
            {
                this.cod_Bare = value;
            }
        }


        public Produs gaseste_produs(String ean)
        {
            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string query = "SELECT * FROM produse WHERE ean_8 = @ean OR ean_13 = @ean";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    sda.SelectCommand.Parameters.AddWithValue("@ean", ean); 

                    DataTable dtable = new DataTable();
                    sda.Fill(dtable);

                    if (dtable.Rows.Count > 0)
                    {
                        DataRow row = dtable.Rows[0];

                        int id = Convert.ToInt32(row["id"]);
                        string nume = row["denumire"].ToString();
                        string descriere = row["descriere"].ToString();
                        double pret = Convert.ToDouble(row["pret"]);
                        string categorie = row["categorie"].ToString();
                        string specific = row["specific"].ToString();
                        int stoc = Convert.ToInt32(row["cantitate"]);
                        String ean8 = row["ean_8"].ToString();
                        String ean13 = row["ean_13"].ToString();

                        return new Produs(id, nume, descriere, pret, stoc, ean8, ean13);
                    }
                }
                catch (SqlException ex)
                {
                   
                    MessageBox.Show($"Database error: {ex.Message}");
                }
                
                return new Produs();
            }
        }

    }

    public class Produs_alimentar: Produs
        {
            String valabilitate;

            public Produs_alimentar(int cod, String denumire, String descriere, double pret, int stoc,String ean8,String ean13,String valabilitate)     

                :base(cod,denumire,descriere,pret, stoc,ean8,ean13)
            {
                this.valabilitate = valabilitate;
            }

        public string Valabilitate
        {
            get
            {
                return valabilitate;
            }
            set
            {
                this.valabilitate = value;
            }
        }

    }

    public class Produs_nealimentar : Produs
    {
        String garantie;

        public Produs_nealimentar(int cod, String denumire, String descriere, double pret, int stoc, String ean8, String ean13, String garantie)

           : base(cod, denumire, descriere, pret, stoc, ean8, ean13)
        {
            this.garantie = garantie;
        }
        public string Garantie
        {
            get { return garantie; }


        }
    }

    public class cod_bare
    {
        String ean8;
        String ean13;


        public cod_bare()
        {

        }
        public String  Ean8
        {
            get
            {
                return ean8;
            }
            set
            {
                this.ean8 = value;
            }
        }

        public String Ean13
        {
            get
            {
                return ean13;
            }
            set 
            {
                this.ean13 = value;
            }
        }

        
        bool verificare_ean_8()
        {
            String sp = "", si = "";
            for (int i = 0;i<7;i++)
            {
                if (i % 2 == 1)
                    sp += ean8.ElementAt(i);

                else
                    si += ean8.ElementAt(i); 
            }

            int a=3* int.Parse(si)+ int.Parse(sp);
            int b = a;
            while (b % 10 != 0)
            {
                b++;
            }
          
            
            if (b - a == (int)char.GetNumericValue(ean8.Last()))
                return true;

                return false;

        }

        public String ean_8()
        { int i=0;
            
            String l =  Ean8.Substring(0, 4);
            
            String r = Ean8.Substring(Ean8.Length - 4);
            
            String sir="";

            sir += "101";

           foreach (char c in l)
            {
                switch ((int)char.GetNumericValue(c))

                {
                    case 0:
                        sir+="0001101";
                        break;
                    case 1:
                        sir += "0011001";
                        break;
                    case 2:
                        sir += "0010011";
                        break;
                    case 3:
                        sir += "0111101";
                        break;
                    case 4:
                        sir += "0100011";
                        break;
                    case 5:
                        sir += "0110001";
                        break;
                    case 6:
                        sir += "0101111";
                        break;
                    case 7:
                        sir += "0111011";
                        break;
                    case 8:
                        sir += "0110111";
                        break;
                    case 9:
                        sir += "0001011";
                        break;

                }
              

            }

            sir += "01010";

            foreach (char c in r)
            {
               
                switch ((int)char.GetNumericValue(c))
                {
                    case 0:
                        sir += "1110010";
                        break;
                    case 1:
                        sir += "1100110";
                        break;
                    case 2:
                        sir += "1101100";
                        break;
                    case 3:
                        sir += "1000010";
                        break;
                    case 4:
                        sir += "1011100";
                        break;
                    case 5:
                        sir += "1001110";
                        break;
                    case 6:
                        sir += "1010000";
                        break;
                    case 7:
                        sir += "1000100";
                        break;
                    case 8:
                        sir += "1001000";
                        break;
                    case 9:
                        sir += "1110100";
                        break;

                }
               

            }
            sir += "101";
         





            return sir;

        }


        public String ean_13()
        {
            int i = 0;
           
            String l = Ean13.Substring(1, 6);
           
            String r = Ean13.Substring(Ean13.Length - 6);
           
            String sir = "",v="";

            sir += "101";

            Ean13.First();


            switch ((int)char.GetNumericValue(Ean13.First()))
            {
                case 0:
                   v += "LLLLLL";
                    break;
                case 1:
                    v += "LLLLLL";
                    break;
                case 2:
                    v += "LLGLGG" ;
                    break;
                case 3:
                    v += "LLGGLG";
                    break;
                case 4:
                    v += "LGLLGG";
                    break;
                case 5:
                    v += "LGGLLG";
                    break;
                case 6:
                    v += "LGGGLL";
                    break;
                case 7:
                    v += "LGLGLG";
                    break;
                case 8:
                    v += "LGLGGL";
                    break;
                case 9:
                    v += "LGGLGL";
                    break;

            }


            foreach (char c in l)
            {
                
                switch ((int)char.GetNumericValue(c))

                {
                    case 0:
                        if (v[i] =='L')
                        sir += "0001101";
                        else
                            sir += "0100111";

                        break;
                    case 1:
                        if (v[i] == 'L') 
                        sir += "0011001";
                        else
                            sir += "0110011";

                        break;
                    case 2:
                        if (v[i] == 'L') 
                        sir += "0010011";
                        else
                            sir += "0011011";
                        break;
                    case 3:
                        if (v[i] == 'L') 
                            sir += "0111101";
                        else
                            sir += "0100001";
                        break;
                    case 4:
                        if (v[i] == 'L')
                            sir += "0100011";
                        else
                            sir += "0011101";
                        break;
                    case 5:
                        if (v[i] == 'L')
                            sir += "0110001";
                        else
                            sir += "0111001";

                        break;
                    case 6:
                        if (v[i] == 'L')
                            sir += "0101111";
                        else
                            sir += "0000101";

                        break;
                    case 7:
                        if (v[i] == 'L')
                            sir += "0111011";
                        else
                            sir += "0010001";

                        break;
                    case 8:
                        if (v[i] == 'L')

                            sir += "0110111";
                        else
                            sir += "0001001";


                        break;
                    case 9:
                        if (v[i] == 'L')

                            sir += "0001011";
                        else
                            sir += "0010111";


                        break;

                }
                i++;


            }

            sir += "01010";

            foreach (char c in r)
            {

                switch ((int)char.GetNumericValue(c))
                {
                    case 0:
                        sir += "1110010";
                        break;
                    case 1:
                        sir += "1100110";
                        break;
                    case 2:
                        sir += "1101100";
                        break;
                    case 3:
                        sir += "1000010";
                        break;
                    case 4:
                        sir += "1011100";
                        break;
                    case 5:
                        sir += "1001110";
                        break;
                    case 6:
                        sir += "1010000";
                        break;
                    case 7:
                        sir += "1000100";
                        break;
                    case 8:
                        sir += "1001000";
                        break;
                    case 9:
                        sir += "1110100";
                        break;

                }


            }
            sir += "101";
            





            return sir;

        }

        /// <summary>
        /// Decodeaza un cod de bare EAN-13 (sirul de 0/1 obtinut din imagine) inapoi
        /// in cele 13 cifre. Foloseste exact aceleasi tabele ca metoda ean_13() de mai
        /// sus, ca sa fie garantat ca orice cod generat de aplicatie poate fi decodat.
        /// Returneaza "" daca sirul nu are lungimea/structura unui cod EAN-13 valid.
        /// </summary>
        public String DecodeEan13(string barcode)
        {
            if (string.IsNullOrEmpty(barcode) || barcode.Length < 95)
                return "";

            var codL = new Dictionary<string, int>
            {
                {"0001101",0},{"0011001",1},{"0010011",2},{"0111101",3},{"0100011",4},
                {"0110001",5},{"0101111",6},{"0111011",7},{"0110111",8},{"0001011",9}
            };
            var codG = new Dictionary<string, int>
            {
                {"0100111",0},{"0110011",1},{"0011011",2},{"0100001",3},{"0011101",4},
                {"0111001",5},{"0000101",6},{"0010001",7},{"0001001",8},{"0010111",9}
            };
            var codR = new Dictionary<string, int>
            {
                {"1110010",0},{"1100110",1},{"1101100",2},{"1000010",3},{"1011100",4},
                {"1001110",5},{"1010000",6},{"1000100",7},{"1001000",8},{"1110100",9}
            };

            // Aceleasi patternuri de paritate folosite la generarea codului (ean_13),
            // folosite aici invers ca sa aflam prima cifra din cod.
            string[] patternPrimaCifra =
            {
                "LLLLLL", "LLLLLL", "LLGLGG", "LLGGLG", "LGLLGG",
                "LGGLLG", "LGGGLL", "LGLGLG", "LGLGGL", "LGGLGL"
            };

            StringBuilder paritati = new StringBuilder();
            StringBuilder cifreStanga = new StringBuilder();

            // 6 cifre din stanga: incep dupa garda de start (primele 3 caractere).
            for (int idx = 0; idx < 6; idx++)
            {
                string segment = barcode.Substring(3 + idx * 7, 7);
                if (codL.TryGetValue(segment, out int digitL))
                {
                    cifreStanga.Append(digitL);
                    paritati.Append('L');
                }
                else if (codG.TryGetValue(segment, out int digitG))
                {
                    cifreStanga.Append(digitG);
                    paritati.Append('G');
                }
                else
                {
                    return "";
                }
            }

            int primaCifra = Array.IndexOf(patternPrimaCifra, paritati.ToString());
            if (primaCifra == -1)
                return "";

            // 6 cifre din dreapta: dupa garda de mijloc (5 caractere), la pozitia 3+42+5=50.
            StringBuilder cifreDreapta = new StringBuilder();
            for (int idx = 0; idx < 6; idx++)
            {
                string segment = barcode.Substring(50 + idx * 7, 7);
                if (codR.TryGetValue(segment, out int digitR))
                {
                    cifreDreapta.Append(digitR);
                }
                else
                {
                    return "";
                }
            }

            return primaCifra.ToString() + cifreStanga.ToString() + cifreDreapta.ToString();
        }

        public String DecodeEan8(string barcode)
        {
            

            String ean = "";

          
            for (int i = 3; i < 27; i += 7)
            {
                string digit = barcode.Substring(i, 7);
                switch (digit)
                {
                    case "0001101":
                        ean += "0";
                        break;
                    case "0011001":
                        ean += "1";
                        break;
                    case "0010011":
                        ean += "2";
                        break;
                    case "0111101":
                        ean += "3";
                        break;
                    case "0100011":
                        ean += "4";
                        break;
                    case "0110001":
                        ean += "5";
                        break;
                    case "0101111":
                        ean += "6";
                        break;
                    case "0111011":
                        ean += "7";
                        break;
                    case "0110111":
                        ean += "8";
                        break;
                    case "0001011":
                        ean += "9";
                        break;
                }
            }


               
                for (int i = 36; i < 60; i += 7)
                {
                    string digit = barcode.Substring(i, 7);
              




                


                
                switch (digit)
                {
                    case "1110010":
                        ean += "0";
                        break;
                    case "1100110":
                        ean += "1";
                        break;
                    case "1101100":
                        ean += "2";
                        break;
                    case "1000010":
                        ean += "3";
                        break;
                    case "1011100":
                        ean += "4";
                        break;
                    case "1001110":
                        ean += "5";
                        break;
                    case "1010000":
                        ean += "6";
                        break;
                    case "1000100":
                        ean += "7";
                        break;
                    case "1001000":
                        ean += "8";
                        break;
                    case "1110100":
                        ean += "9";
                        break;

                }
                }
            
          
            return ean;
        }

       



    }
}