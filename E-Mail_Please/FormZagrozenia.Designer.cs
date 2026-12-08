namespace E_Mail_Please
{
    partial class FormZagrozenia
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
            lblPytanie = new Label();
            chkNadawca = new CheckBox();
            chkLink = new CheckBox();
            chkDane = new CheckBox();
            chkCzas = new CheckBox();
            chkZalacznik = new CheckBox();
            chkBledy = new CheckBox();
            btnPotwierdz = new Button();
            SuspendLayout();
            // 
            // lblPytanie
            // 
            lblPytanie.AutoSize = true;
            lblPytanie.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblPytanie.ForeColor = Color.White;
            lblPytanie.Location = new Point(30, 25);
            lblPytanie.Name = "lblPytanie";
            lblPytanie.Size = new Size(341, 30);
            lblPytanie.TabIndex = 0;
            lblPytanie.Text = "Co wzbudziło Twoje podejrzenia?";
            // 
            // chkNadawca
            // 
            chkNadawca.AutoSize = true;
            chkNadawca.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkNadawca.ForeColor = Color.White;
            chkNadawca.Location = new Point(40, 100);
            chkNadawca.Name = "chkNadawca";
            chkNadawca.Size = new Size(170, 25);
            chkNadawca.TabIndex = 1;
            chkNadawca.Text = "Podejrzany nadawca";
            chkNadawca.UseVisualStyleBackColor = true;
            // 
            // chkLink
            // 
            chkLink.AutoSize = true;
            chkLink.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkLink.ForeColor = Color.White;
            chkLink.Location = new Point(40, 150);
            chkLink.Name = "chkLink";
            chkLink.Size = new Size(134, 25);
            chkLink.TabIndex = 2;
            chkLink.Text = "Podejrzany link";
            chkLink.UseVisualStyleBackColor = true;
            // 
            // chkDane
            // 
            chkDane.AutoSize = true;
            chkDane.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkDane.ForeColor = Color.White;
            chkDane.Location = new Point(40, 200);
            chkDane.Name = "chkDane";
            chkDane.Size = new Size(195, 25);
            chkDane.TabIndex = 3;
            chkDane.Text = "Prośba o dane osobowe";
            chkDane.UseVisualStyleBackColor = true;
            // 
            // chkCzas
            // 
            chkCzas.AutoSize = true;
            chkCzas.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkCzas.ForeColor = Color.White;
            chkCzas.Location = new Point(40, 250);
            chkCzas.Name = "chkCzas";
            chkCzas.Size = new Size(113, 25);
            chkCzas.TabIndex = 4;
            chkCzas.Text = "Presja czasu";
            chkCzas.UseVisualStyleBackColor = true;
            // 
            // chkZalacznik
            // 
            chkZalacznik.AutoSize = true;
            chkZalacznik.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkZalacznik.ForeColor = Color.White;
            chkZalacznik.Location = new Point(40, 300);
            chkZalacznik.Name = "chkZalacznik";
            chkZalacznik.Size = new Size(171, 25);
            chkZalacznik.TabIndex = 5;
            chkZalacznik.Text = "Podejrzany załącznik";
            chkZalacznik.UseVisualStyleBackColor = true;
            // 
            // chkBledy
            // 
            chkBledy.AutoSize = true;
            chkBledy.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 238);
            chkBledy.ForeColor = Color.White;
            chkBledy.Location = new Point(40, 350);
            chkBledy.Name = "chkBledy";
            chkBledy.Size = new Size(135, 25);
            chkBledy.TabIndex = 6;
            chkBledy.Text = "Błędy językowe";
            chkBledy.UseVisualStyleBackColor = true;
            // 
            // btnPotwierdz
            // 
            btnPotwierdz.BackColor = Color.Maroon;
            btnPotwierdz.FlatStyle = FlatStyle.Flat;
            btnPotwierdz.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnPotwierdz.ForeColor = Color.White;
            btnPotwierdz.Location = new Point(420, 420);
            btnPotwierdz.Name = "btnPotwierdz";
            btnPotwierdz.Size = new Size(170, 45);
            btnPotwierdz.TabIndex = 7;
            btnPotwierdz.Text = "POTWIERDŹ";
            btnPotwierdz.UseVisualStyleBackColor = false;
            btnPotwierdz.Click += btnPotwierdz_Click;
            // 
            // FormZagrozenia
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 30, 40);
            ClientSize = new Size(634, 501);
            Controls.Add(btnPotwierdz);
            Controls.Add(chkBledy);
            Controls.Add(chkZalacznik);
            Controls.Add(chkCzas);
            Controls.Add(chkDane);
            Controls.Add(chkLink);
            Controls.Add(chkNadawca);
            Controls.Add(lblPytanie);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormZagrozenia";
            StartPosition = FormStartPosition.CenterParent;
            Text = "E-MAIL PLEASE - Analiza zagrożeń";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPytanie;
        private CheckBox chkNadawca;
        private CheckBox chkLink;
        private CheckBox chkDane;
        private CheckBox chkCzas;
        private CheckBox chkZalacznik;
        private CheckBox chkBledy;
        private Button btnPotwierdz;
    }
}