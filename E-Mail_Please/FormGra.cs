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

            lstWiadomosci.Items.Add(mail1);

            Wiadomosc mail2 = new Wiadomosc();

            mail2.Temat = "Potwierdzenie zamówienia";
            mail2.Nadawca = "sklep@zakupy.example";
            mail2.Tresc = "Dzień dobry!\r\n\r\n" +
                          "Dziękujemy za złożenie zamówienia. " +
                          "Twoja przesyłka została przygotowana do wysyłki.\r\n\r\n" +
                          "Pozdrawiamy,\r\nZespół sklepu";
            mail2.CzyPhishing = false;
            mail2.PoziomTrudnosci = 1;

            lstWiadomosci.Items.Add(mail2);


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

            lstWiadomosci.Items.Add(mail3);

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
            if (lstWiadomosci.SelectedItem is Wiadomosc mail)
            {
                lblTemat.Text = "Temat: " + mail.Temat;
                lblNadawca.Text = "Od: " + mail.Nadawca;
                txtTresc.Text = mail.Tresc;
            }
        }

        private void btnAkceptuj_Click(object sender, EventArgs e)
        {
            if (lstWiadomosci.SelectedItem == null)
            {
                MessageBox.Show("Najpierw wybierz wiadomość.");
                return;
            }

            MessageBox.Show("Wybrano: AKCEPTUJ");
        }

        private void btnZglos_Click(object sender, EventArgs e)
        {
            if (lstWiadomosci.SelectedItem == null)
            {
                MessageBox.Show("Najpierw wybierz wiadomość.");
                return;
            }

            MessageBox.Show("Wybrano: USUŃ I ZGŁOŚ");
        }

    }
}
