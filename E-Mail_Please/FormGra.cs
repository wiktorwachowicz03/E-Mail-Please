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

            Wiadomosc mail1 = new Wiadomosc();

            mail1.Temat = "Weryfikacja konta";
            mail1.Nadawca = "pomoc@konto-przyklad.example";
            mail1.Tresc = "Twoje konto zostanie zablokowane. " +
                          "Podaj hasło, aby je zweryfikować.";

            mail1.CzyPhishing = true;
            mail1.PoziomTrudnosci = 1;
            mail1.Wyjasnienie =
                "To wiadomość phishingowa. Nadawca próbuje wywołać " +
                "presję czasu, grożąc zablokowaniem konta. " +
                "Dodatkowo prosi o podanie hasła, " +
                "którego nie należy przesyłać w odpowiedzi na e-mail.";

            mail1.PrawidloweElementy.Add("Prośba o dane osobowe");
            mail1.PrawidloweElementy.Add("Presja czasu");


            wszystkieWiadomosci.Add(mail1);

            Wiadomosc mail2 = new Wiadomosc();

            mail2.Temat = "Potwierdzenie zamówienia";
            mail2.Nadawca = "sklep@zakupy.example";
            mail2.Tresc = "Dzień dobry!\r\n\r\n" +
                          "Dziękujemy za złożenie zamówienia. " +
                          "Twoja przesyłka została przygotowana do wysyłki.\r\n\r\n" +
                          "Pozdrawiamy,\r\nZespół sklepu";
            mail2.CzyPhishing = false;
            mail2.PoziomTrudnosci = 1;
            mail2.Wyjasnienie =
                "W naszej grze jest to bezpieczna wiadomość. " +
                "Zawiera zwykłe potwierdzenie zamówienia i nie prosi " +
                "o podanie hasła ani danych płatniczych. " +
                "W prawdziwej poczcie warto jednak sprawdzić, " +
                "czy rzeczywiście składaliśmy takie zamówienie.";


            wszystkieWiadomosci.Add(mail2);


            Wiadomosc mail3 = new Wiadomosc();

            mail3.Temat = "Aktualizacja danych płatniczych";
            mail3.Nadawca = "platnosci@centrum-konta.example";
            mail3.Tresc = "Szanowny Kliencie,\r\n\r\n" +
                          "Nie udało nam się potwierdzić danych " +
                          "płatniczych przypisanych do Twojego konta.\r\n\r\n" +
                          "Prosimy o ponowne wprowadzenie numeru karty " +
                          "oraz kodu zabezpieczającego, aby zachować " +
                          "dostęp do usługi.";

            mail3.CzyPhishing = true;
            mail3.PoziomTrudnosci = 2;
            mail3.Wyjasnienie =
                "To wiadomość phishingowa. Nadawca próbuje wyłudzić " +
                "numer karty płatniczej i kod zabezpieczający. " +
                "Takich danych nie należy podawać na podstawie " +
                "prośby otrzymanej w wiadomości e-mail.";

            mail3.PrawidloweElementy.Add("Prośba o dane osobowe");

            wszystkieWiadomosci.Add(mail3);


            Wiadomosc mail4 = new Wiadomosc();

            mail4.Temat = "Przypomnienie o spotkaniu";
            mail4.Nadawca = "kalendarz@planer.example";
            mail4.Tresc = "Dzień dobry!\r\n\r\n" +
                          "Przypominamy o spotkaniu zaplanowanym " +
                          "na jutro na godzinę 11:00.\r\n\r\n" +
                          "Szczegóły możesz sprawdzić " +
                          "w swojej aplikacji kalendarza.\r\n\r\n" +
                          "Pozdrawiamy,\r\nZespół Planera";

            mail4.CzyPhishing = false;
            mail4.PoziomTrudnosci = 2;

            mail4.Wyjasnienie =
                "W naszej grze jest to bezpieczna wiadomość. " +
                "Nie zawiera prośby o hasło, dane osobowe " +
                "ani podejrzanego linku. " +
                "W rzeczywistej sytuacji warto jednak sprawdzić, " +
                "czy takie spotkanie rzeczywiście zaplanowano.";

            wszystkieWiadomosci.Add(mail4);


            Wiadomosc mail5 = new Wiadomosc();

            mail5.Temat = "Nietypowe logowanie do konta";
            mail5.Nadawca = "pomoc@pocztapro-konto.example";
            mail5.Tresc = "Dzień dobry,\r\n\r\n" +
                          "Wykryliśmy nietypowe logowanie " +
                          "do Twojego konta PocztaPro.\r\n\r\n" +
                          "Aby uniknąć jego zablokowania, " +
                          "potwierdź swoje hasło w ciągu 30 minut.\r\n\r\n" +
                          "Link do weryfikacji:\r\n" +
                          "https://pocztapro-konto.example/sprawdz\r\n\r\n" +
                          "Zespół bezpieczeństwa PocztaPro";

            mail5.CzyPhishing = true;
            mail5.PoziomTrudnosci = 2;

            mail5.Wyjasnienie =
                "To wiadomość phishingowa. Nadawca podszywa się " +
                "pod fikcyjną usługę PocztaPro, której właściwa " +
                "domena w naszej symulacji to pocztapro.example. " +
                "Adres nadawcy i link prowadzą do innej domeny. " +
                "Wiadomość wywołuje presję czasu i próbuje " +
                "nakłonić użytkownika do podania hasła.";

            mail5.PrawidloweElementy.Add("Podejrzany nadawca");
            mail5.PrawidloweElementy.Add("Podejrzany link");
            mail5.PrawidloweElementy.Add("Prośba o dane osobowe");
            mail5.PrawidloweElementy.Add("Presja czasu");

            wszystkieWiadomosci.Add(mail5);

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
