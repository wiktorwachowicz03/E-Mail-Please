using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace E_Mail_Please
{
    public partial class FormGra : Form
    {
        private int zycia = 3;
        private int pozostalyCzas = 60;
        private bool wiadomoscOtwarta = false;

        private List<Wiadomosc> wszystkieWiadomosci = new List<Wiadomosc>();
        private int numerWiadomosci = 0;

        public FormGra()
        {
            InitializeComponent();

            wszystkieWiadomosci = BazaWiadomosci.PobierzWiadomosci();

            wszystkieWiadomosci.Sort((a, b) =>
                a.PoziomTrudnosci.CompareTo(b.PoziomTrudnosci));

            lstWiadomosci.Items.Add(wszystkieWiadomosci[0]);

        }

        private void OdejmijZycie()
        {
            zycia--;

            lblZycia.Text = "Życia: " + zycia + "/3";

            if (zycia == 0)
            {
                MessageBox.Show("Koniec gry! Straciłeś wszystkie życia.");
                this.Close();
            }
        }

        private void ZakonczOcene(Wiadomosc mail)
        {
            tmrWiadomosc.Stop();

            wiadomoscOtwarta = false;
            lstWiadomosci.Items.Clear();
            lstWiadomosci.Enabled = true;

            lblTemat.Text = "Temat:";
            lblNadawca.Text = "Od:";
            txtTresc.Clear();
            lblCzas.Text = "01:00";

            numerWiadomosci++;

            if (numerWiadomosci >= wszystkieWiadomosci.Count)
            {
                MessageBox.Show(
                    "Gratulacje! Udało Ci się przeanalizować wszystkie wiadomości!"
                );

                this.Close();
            }
            else
            {
                lstWiadomosci.Items.Add(wszystkieWiadomosci[numerWiadomosci]);
            }
        }

        private string SprawdzElementy(Wiadomosc mail, List<string> wybrane)
        {
            string wynik = "";

            foreach (string element in wybrane)
            {
                if (mail.PrawidloweElementy.Contains(element))
                {
                    wynik += "Dobrze rozpoznano: " + element + "\n";
                }
                else
                {
                    wynik += "Niepotrzebnie zaznaczono: " + element + "\n";
                }
            }

            foreach (string element in mail.PrawidloweElementy)
            {
                if (!wybrane.Contains(element))
                {
                    wynik += "Pominięto: " + element + "\n";
                }
            }

            if (wynik == "")
            {
                wynik = "Nie wskazano żadnych zagrożeń.";
            }

            return wynik;
        }


        private void btnPowrotMenu_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }


        private void lstWiadomosci_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (wiadomoscOtwarta)
                return;

            if (lstWiadomosci.SelectedItem is Wiadomosc mail)
            {
                wiadomoscOtwarta = true;
                lstWiadomosci.Enabled = false;

                lblTemat.Text = "Temat: " + mail.Temat;
                lblNadawca.Text = "Od: " + mail.Nadawca;
                txtTresc.Text = mail.Tresc;

                pozostalyCzas = 60;
                lblCzas.Text = "01:00";
                tmrWiadomosc.Start();
            }
        }



        private void btnAkceptuj_Click(object sender, EventArgs e)
        {
            if (lstWiadomosci.SelectedItem == null)
            {
                MessageBox.Show("Najpierw wybierz wiadomość.");
                return;
            }

            Wiadomosc mail = (Wiadomosc)lstWiadomosci.SelectedItem;
            tmrWiadomosc.Stop();

            if (mail.CzyPhishing)
            {
                MessageBox.Show(
                    "Błędna decyzja! Zaakceptowano wiadomość phishingową." +
                    "\n\nWyjaśnienie:\n" + mail.Wyjasnienie
                );

                OdejmijZycie();
            }
            else
            {
                MessageBox.Show(
                    "Poprawna decyzja! Ta wiadomość była bezpieczna." +
                    "\n\nWyjaśnienie:\n" + mail.Wyjasnienie
                );
            }

            if (zycia > 0)
            {
                ZakonczOcene(mail);
            }
        }



        private void btnZglos_Click(object sender, EventArgs e)
        {
            if (lstWiadomosci.SelectedItem == null)
            {
                MessageBox.Show("Najpierw wybierz wiadomość.");
                return;
            }

            Wiadomosc mail = (Wiadomosc)lstWiadomosci.SelectedItem;

            tmrWiadomosc.Stop();

            FormZagrozenia okno = new FormZagrozenia();

            if (okno.ShowDialog(this) == DialogResult.OK)
            {

                string analiza = SprawdzElementy(mail, okno.ZaznaczoneElementy);

                if (mail.CzyPhishing)
                {
                    MessageBox.Show(
                        "Poprawna decyzja! To była wiadomość phishingowa." +
                        "\n\nAnaliza podejrzanych elementów:\n" + analiza +
                        "\n\nWyjaśnienie:\n" + mail.Wyjasnienie
                    );
                }
                else
                {
                    MessageBox.Show(
                        "Błędna decyzja! Ta wiadomość była bezpieczna." +
                        "\n\nAnaliza podejrzanych elementów:\n" + analiza +
                        "\n\nWyjaśnienie:\n" + mail.Wyjasnienie
                    );

                    OdejmijZycie();
                }

                if (zycia > 0)
                {
                    ZakonczOcene(mail);
                }

            }
            else
            {
                tmrWiadomosc.Start();
            }
        }


        private void tmrWiadomosc_Tick(object sender, EventArgs e)
        {
            pozostalyCzas--;

            lblCzas.Text = "00:" + pozostalyCzas.ToString("00");

            if (pozostalyCzas <= 0)
            {
                tmrWiadomosc.Stop();

                if (lstWiadomosci.SelectedItem is Wiadomosc mail)
                {
                    MessageBox.Show("Czas minął! Tracisz jedno życie.");

                    OdejmijZycie();

                    if (zycia > 0)
                    {
                        ZakonczOcene(mail);
                    }
                }
            }
        }


    }
}
