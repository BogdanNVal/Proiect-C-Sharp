using Stocuri;
using System;
using System.Data;
using Produse;


namespace User
{

    public class Client 
    {
        int id;
        String name;
        String role;
        List<Produs_alimentar> pa;
        List<Produs_nealimentar> pna;

        public Client(int id, String name, String role = "user")
        {
            this.id = id;
            this.name = name;
            this.role = role;
            pa=new List<Produs_alimentar>();
            pna=new List<Produs_nealimentar>();
        }
        public int Id
        {
            get
            {

                return id;
            }
            set
            {
                id = value;
            }
        }
        public String Name
        {
            get
            {

                return name;
            }
            set
            {
                name = value;
            }
        }

        public String Role
        {
            get
            {
                return role;
            }
            set
            {
                role = value;
            }
        }

        public bool IsAdmin
        {
            get
            {
                return role != null && role.Equals("admin", StringComparison.OrdinalIgnoreCase);
            }
        }

            public List<Produs_alimentar> Pa
        {
            get
            {

                return pa;
            }
          
        }

        public List<Produs_nealimentar> Pna
        {
            get
            {

                return pna;
            }
         
        }

        


    }
}