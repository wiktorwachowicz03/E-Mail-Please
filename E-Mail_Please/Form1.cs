namespace E_Mail_Please
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormGra gra = new FormGra();
            gra.ShowDialog();
        }

        private void btnWyjscie_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnInstrukcja_Click(object sender, EventArgs e)
        {
            FormInstrukcja instrukcja = new FormInstrukcja();
            instrukcja.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
