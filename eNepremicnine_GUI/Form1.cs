using System;
using System.Collections.Generic;
using System.Windows.Forms;
using NepremicnineLogika;

namespace eNepremicnine_GUI
{
    public partial class Form1 : Form
    {
 
        private List<Nepremicnina> seznamNepremicnin = new List<Nepremicnina>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
       
            if (cmbTip.Items.Count > 0)
                cmbTip.SelectedIndex = 0;

            lblStevec.Text = "0";
        }


        private void btnDodaj_Click_1(object sender, EventArgs e)
        {
            try
            {
                string naslov = txtNaslov.Text;
                double cena = (double)numCena.Value;
                double posebnost = (double)numPosebnost.Value;

                if (string.IsNullOrWhiteSpace(naslov))
                {
                    MessageBox.Show("Vnesite naslov nepremičnine!");
                    return;
                }

                Nepremicnina nova;

                // Logika za ustvarjanje različnih tipov
                switch (cmbTip.SelectedItem.ToString())
                {
                    case "Hisa":
                        nova = new Hisa(naslov, cena, posebnost);
                        break;
                    case "Stanovanje":
                        nova = new Stanovanje(naslov, cena, (int)posebnost);
                        break;
                    case "Garaža":
                        nova = new Garaza(naslov, cena, posebnost > 0);
                        break;
                    case "Skladišče":
                        nova = new Skladisce(naslov, cena, posebnost);
                        break;
                    default:
                        return;
                }

                seznamNepremicnin.Add(nova);

                // Uporabi CompareTo za razvrščanje po ceni
                seznamNepremicnin.Sort();

                OsveziSeznam();
                lblStevec.Text = Nepremicnina.SteviloVsehNepremicnin.ToString();

                txtNaslov.Clear();
                numCena.Value = 0;
                numPosebnost.Value = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Napaka: " + ex.Message);
            }
        }

        private void btnCenaDavek_Click_1(object sender, EventArgs e)
        {
    
            if (dgvNepremicnine.CurrentRow != null)
            {
  
                int indeks = dgvNepremicnine.CurrentRow.Index;

      
                if (indeks >= 0 && indeks < seznamNepremicnin.Count)
                {
                    Nepremicnina izbrana = seznamNepremicnin[indeks];

   
                    double koncna = izbrana.IzracunajSkupnoCeno();

        
                    string formatirano = Nepremicnina.FormatirajCeno(koncna);

                    MessageBox.Show($"Nepremičnina: {izbrana.Naslov}\nKončna cena: {formatirano}", "Izračun");
                }
            }
            else
            {
                MessageBox.Show("Prosim, izberite nepremičnino v tabeli.");
            }
        }


        private void btnPrimerjaj_Click_1(object sender, EventArgs e)
        {
            // Preveri, če sta v DataGridView izbrani točno dve vrstici
            if (dgvNepremicnine.SelectedRows.Count == 2)
            {
                int idx1 = dgvNepremicnine.SelectedRows[0].Index;
                int idx2 = dgvNepremicnine.SelectedRows[1].Index;

                Nepremicnina n1 = seznamNepremicnin[idx1];
                Nepremicnina n2 = seznamNepremicnin[idx2];

                // Uporaba preobloženih operatorjev > in <
                string msg = (n1 > n2) ? $"{n1.Naslov} je DRAŽJA od {n2.Naslov}."
                                       : (n1 < n2) ? $"{n2.Naslov} je DRAŽJA od {n1.Naslov}."
                                                   : "Ceni sta enaki.";

                // Uporaba operatorja + za seštevek cene
                double skupaj = n1 + n2;

                MessageBox.Show(msg + "\nSkupaj: " + Nepremicnina.FormatirajCeno(skupaj), "Primerjava");
            }
            else
            {
                MessageBox.Show("V tabeli izberite dve vrstici (Ctrl + klik).");
            }
        }


        private void OsveziSeznam()
        {
            dgvNepremicnine.Rows.Clear();

            foreach (var n in seznamNepremicnin)
            {
                string tip = n.GetType().Name; // Avtomatsko dobi ime razreda
                string specificno = "";

                // Preverjanje tipov in izpis unikatnih lastnosti
                if (n is Hisa h)
                    specificno = h.VelikostZemljisca + " m2";
                else if (n is Stanovanje s)
                    specificno = s.Nadstropje + ". nadstropje";
                else if (n is Garaza g)
                    specificno = g.ImaElektriko ? "Z elektriko" : "Brez elektrike";
                else if (n is Skladisce sk)
                    specificno = "Višina: " + sk.VisinaStropa + " m";

                // Dodajanje vrstice v tabelo
                dgvNepremicnine.Rows.Add(n.Naslov, tip, specificno, Nepremicnina.FormatirajCeno(n.Cena));
            }
        }


        private void label6_Click(object sender, EventArgs e) 
        { 

        }
        private void txtNaslov_TextChanged(object sender, EventArgs e)
        {

        }
        private void numCena_ValueChanged(object sender, EventArgs e)
        { 

        }
        private void cmbTip_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void numPosebnost_ValueChanged(object sender, EventArgs e)
        {

        }
        private void lstNepremicnine_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}