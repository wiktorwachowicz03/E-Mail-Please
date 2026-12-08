using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace E_Mail_Please
{
    public partial class FormZagrozenia : Form
    {
        public FormZagrozenia()
        {
            InitializeComponent();
        }
        public string WybraneElementy { get; private set; } = "";

        public List<string> ZaznaczoneElementy { get; private set; } = new List<string>();


        private void btnPotwierdz_Click(object sender, EventArgs e)
        {
            List<string> wybrane = new List<string>();

            if (chkNadawca.Checked)
                wybrane.Add("Podejrzany nadawca");

            if (chkLink.Checked)
                wybrane.Add("Podejrzany link");

            if (chkDane.Checked)
                wybrane.Add("Prośba o dane osobowe");

            if (chkCzas.Checked)
                wybrane.Add("Presja czasu");

            if (chkZalacznik.Checked)
                wybrane.Add("Podejrzany załącznik");

            if (chkBledy.Checked)
                wybrane.Add("Błędy językowe");

            ZaznaczoneElementy = wybrane;

            if (wybrane.Count == 0)
                WybraneElementy = "Nie zaznaczono żadnego elementu.";
            else
                WybraneElementy = string.Join(", ", wybrane);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
