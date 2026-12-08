namespace E_Mail_Please
{
    partial class FormGra
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlFoldery = new Panel();
            btnPowrotMenu = new Button();
            lblKosz = new Label();
            lblSpam = new Label();
            lblOferty = new Label();
            btnOdebrane = new Button();
            pnlLista = new Panel();
            lstWiadomosci = new ListBox();
            lblOdebrane = new Label();
            pnlPodglad = new Panel();
            btnZglos = new Button();
            btnAkceptuj = new Button();
            txtTresc = new TextBox();
            lblNadawca = new Label();
            lblTemat = new Label();
            lblNazwaGry = new Label();
            lblZycia = new Label();
            lblCzas = new Label();
            tmrWiadomosc = new System.Windows.Forms.Timer(components);
            pnlFoldery.SuspendLayout();
            pnlLista.SuspendLayout();
            pnlPodglad.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFoldery
            // 
            pnlFoldery.BackColor = Color.FromArgb(35, 42, 55);
            pnlFoldery.Controls.Add(btnPowrotMenu);
            pnlFoldery.Controls.Add(lblKosz);
            pnlFoldery.Controls.Add(lblSpam);
            pnlFoldery.Controls.Add(lblOferty);
            pnlFoldery.Controls.Add(btnOdebrane);
            pnlFoldery.Location = new Point(15, 85);
            pnlFoldery.Name = "pnlFoldery";
            pnlFoldery.Size = new Size(160, 550);
            pnlFoldery.TabIndex = 0;
            // 
            // btnPowrotMenu
            // 
            btnPowrotMenu.BackColor = Color.FromArgb(45, 52, 66);
            btnPowrotMenu.FlatStyle = FlatStyle.Flat;
            btnPowrotMenu.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnPowrotMenu.ForeColor = Color.White;
            btnPowrotMenu.Location = new Point(10, 485);
            btnPowrotMenu.Name = "btnPowrotMenu";
            btnPowrotMenu.Size = new Size(140, 45);
            btnPowrotMenu.TabIndex = 4;
            btnPowrotMenu.Text = "POWRÓT DO MENU";
            btnPowrotMenu.UseVisualStyleBackColor = false;
            btnPowrotMenu.Click += btnPowrotMenu_Click;
            // 
            // lblKosz
            // 
            lblKosz.AutoSize = true;
            lblKosz.BackColor = Color.Transparent;
            lblKosz.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblKosz.ForeColor = Color.White;
            lblKosz.Location = new Point(20, 205);
            lblKosz.Name = "lblKosz";
            lblKosz.Size = new Size(42, 21);
            lblKosz.TabIndex = 3;
            lblKosz.Text = "Kosz";
            // 
            // lblSpam
            // 
            lblSpam.AutoSize = true;
            lblSpam.BackColor = Color.Transparent;
            lblSpam.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblSpam.ForeColor = Color.White;
            lblSpam.Location = new Point(20, 160);
            lblSpam.Name = "lblSpam";
            lblSpam.Size = new Size(50, 21);
            lblSpam.TabIndex = 2;
            lblSpam.Text = "Spam";
            // 
            // lblOferty
            // 
            lblOferty.AutoSize = true;
            lblOferty.BackColor = Color.Transparent;
            lblOferty.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lblOferty.ForeColor = Color.White;
            lblOferty.Location = new Point(20, 115);
            lblOferty.Name = "lblOferty";
            lblOferty.Size = new Size(54, 21);
            lblOferty.TabIndex = 1;
            lblOferty.Text = "Oferty";
            // 
            // btnOdebrane
            // 
            btnOdebrane.BackColor = Color.Maroon;
            btnOdebrane.FlatStyle = FlatStyle.Flat;
            btnOdebrane.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnOdebrane.ForeColor = Color.White;
            btnOdebrane.Location = new Point(10, 45);
            btnOdebrane.Name = "btnOdebrane";
            btnOdebrane.Size = new Size(140, 45);
            btnOdebrane.TabIndex = 0;
            btnOdebrane.Text = "Odebrane";
            btnOdebrane.UseVisualStyleBackColor = false;
            // 
            // pnlLista
            // 
            pnlLista.BackColor = Color.FromArgb(45, 52, 66);
            pnlLista.Controls.Add(lstWiadomosci);
            pnlLista.Controls.Add(lblOdebrane);
            pnlLista.Location = new Point(190, 85);
            pnlLista.Name = "pnlLista";
            pnlLista.Size = new Size(300, 550);
            pnlLista.TabIndex = 1;
            // 
            // lstWiadomosci
            // 
            lstWiadomosci.BackColor = Color.FromArgb(45, 52, 66);
            lstWiadomosci.BorderStyle = BorderStyle.None;
            lstWiadomosci.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 238);
            lstWiadomosci.ForeColor = Color.White;
            lstWiadomosci.FormattingEnabled = true;
            lstWiadomosci.IntegralHeight = false;
            lstWiadomosci.Location = new Point(10, 55);
            lstWiadomosci.Name = "lstWiadomosci";
            lstWiadomosci.Size = new Size(280, 470);
            lstWiadomosci.TabIndex = 1;
            lstWiadomosci.SelectedIndexChanged += lstWiadomosci_SelectedIndexChanged;
            // 
            // lblOdebrane
            // 
            lblOdebrane.AutoSize = true;
            lblOdebrane.BackColor = Color.Transparent;
            lblOdebrane.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblOdebrane.ForeColor = Color.White;
            lblOdebrane.Location = new Point(15, 12);
            lblOdebrane.Name = "lblOdebrane";
            lblOdebrane.Size = new Size(112, 25);
            lblOdebrane.TabIndex = 0;
            lblOdebrane.Text = "ODEBRANE";
            lblOdebrane.Click += label1_Click;
            // 
            // pnlPodglad
            // 
            pnlPodglad.BackColor = Color.WhiteSmoke;
            pnlPodglad.Controls.Add(btnZglos);
            pnlPodglad.Controls.Add(btnAkceptuj);
            pnlPodglad.Controls.Add(txtTresc);
            pnlPodglad.Controls.Add(lblNadawca);
            pnlPodglad.Controls.Add(lblTemat);
            pnlPodglad.Location = new Point(505, 85);
            pnlPodglad.Name = "pnlPodglad";
            pnlPodglad.Size = new Size(565, 550);
            pnlPodglad.TabIndex = 2;
            // 
            // btnZglos
            // 
            btnZglos.BackColor = Color.Firebrick;
            btnZglos.FlatStyle = FlatStyle.Flat;
            btnZglos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnZglos.ForeColor = Color.White;
            btnZglos.Location = new Point(315, 492);
            btnZglos.Name = "btnZglos";
            btnZglos.Size = new Size(210, 40);
            btnZglos.TabIndex = 4;
            btnZglos.Text = "USUŃ I ZGŁOŚ";
            btnZglos.UseVisualStyleBackColor = false;
            btnZglos.Click += btnZglos_Click;
            // 
            // btnAkceptuj
            // 
            btnAkceptuj.BackColor = Color.DarkSlateGray;
            btnAkceptuj.FlatStyle = FlatStyle.Flat;
            btnAkceptuj.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAkceptuj.ForeColor = Color.White;
            btnAkceptuj.Location = new Point(145, 492);
            btnAkceptuj.Name = "btnAkceptuj";
            btnAkceptuj.Size = new Size(160, 40);
            btnAkceptuj.TabIndex = 3;
            btnAkceptuj.Text = "AKCEPTUJ";
            btnAkceptuj.UseVisualStyleBackColor = false;
            btnAkceptuj.Click += btnAkceptuj_Click;
            // 
            // txtTresc
            // 
            txtTresc.BackColor = Color.WhiteSmoke;
            txtTresc.BorderStyle = BorderStyle.None;
            txtTresc.Font = new Font("Segoe UI", 12F);
            txtTresc.ForeColor = Color.Black;
            txtTresc.Location = new Point(20, 125);
            txtTresc.Multiline = true;
            txtTresc.Name = "txtTresc";
            txtTresc.ReadOnly = true;
            txtTresc.ScrollBars = ScrollBars.Vertical;
            txtTresc.Size = new Size(525, 350);
            txtTresc.TabIndex = 2;
            // 
            // lblNadawca
            // 
            lblNadawca.Font = new Font("Segoe UI", 10F);
            lblNadawca.ForeColor = SystemColors.GrayText;
            lblNadawca.Location = new Point(20, 65);
            lblNadawca.Name = "lblNadawca";
            lblNadawca.Size = new Size(525, 35);
            lblNadawca.TabIndex = 1;
            lblNadawca.Text = "Od :";
            // 
            // lblTemat
            // 
            lblTemat.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblTemat.ForeColor = Color.Black;
            lblTemat.Location = new Point(20, 20);
            lblTemat.Name = "lblTemat";
            lblTemat.Size = new Size(525, 40);
            lblTemat.TabIndex = 0;
            lblTemat.Text = "Temat:";
            // 
            // lblNazwaGry
            // 
            lblNazwaGry.AutoSize = true;
            lblNazwaGry.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblNazwaGry.ForeColor = Color.White;
            lblNazwaGry.Location = new Point(25, 20);
            lblNazwaGry.Name = "lblNazwaGry";
            lblNazwaGry.Size = new Size(232, 41);
            lblNazwaGry.TabIndex = 3;
            lblNazwaGry.Text = "E-MAIL PLEASE";
            // 
            // lblZycia
            // 
            lblZycia.AutoSize = true;
            lblZycia.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblZycia.ForeColor = Color.White;
            lblZycia.Location = new Point(930, 30);
            lblZycia.Name = "lblZycia";
            lblZycia.Size = new Size(98, 25);
            lblZycia.TabIndex = 4;
            lblZycia.Text = "Życia: 3/3";
            // 
            // lblCzas
            // 
            lblCzas.AutoSize = true;
            lblCzas.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCzas.ForeColor = Color.White;
            lblCzas.Location = new Point(825, 30);
            lblCzas.Name = "lblCzas";
            lblCzas.Size = new Size(61, 25);
            lblCzas.TabIndex = 5;
            lblCzas.Text = "01:00";
            // 
            // tmrWiadomosc
            // 
            tmrWiadomosc.Interval = 1000;
            tmrWiadomosc.Tick += tmrWiadomosc_Tick;
            // 
            // FormGra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 30, 40);
            ClientSize = new Size(1084, 661);
            Controls.Add(lblCzas);
            Controls.Add(lblZycia);
            Controls.Add(lblNazwaGry);
            Controls.Add(pnlPodglad);
            Controls.Add(pnlLista);
            Controls.Add(pnlFoldery);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormGra";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "E-MAIL PLEASE - Gra";
            pnlFoldery.ResumeLayout(false);
            pnlFoldery.PerformLayout();
            pnlLista.ResumeLayout(false);
            pnlLista.PerformLayout();
            pnlPodglad.ResumeLayout(false);
            pnlPodglad.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlFoldery;
        private Panel pnlLista;
        private Panel pnlPodglad;
        private Label lblNazwaGry;
        private Button btnOdebrane;
        private Label lblOferty;
        private Label lblKosz;
        private Label lblSpam;
        private Button btnPowrotMenu;
        private Label lblOdebrane;
        private ListBox lstWiadomosci;
        private Label lblNadawca;
        private Label lblTemat;
        private TextBox txtTresc;
        private Button btnZglos;
        private Button btnAkceptuj;
        private Label lblZycia;
        private Label lblCzas;
        private System.Windows.Forms.Timer tmrWiadomosc;
    }
}