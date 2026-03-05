namespace eNepremicnine_GUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNaslov = new TextBox();
            numCena = new NumericUpDown();
            cmbTip = new ComboBox();
            numPosebnost = new NumericUpDown();
            btnDodaj = new Button();
            label5 = new Label();
            lblStevec = new Label();
            btnPrimerjaj = new Button();
            btnCenaDavek = new Button();
            dgvNepremicnine = new DataGridView();
            Naslov = new DataGridViewTextBoxColumn();
            Tip = new DataGridViewTextBoxColumn();
            Posebnost = new DataGridViewTextBoxColumn();
            Cena = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)numCena).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPosebnost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvNepremicnine).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 46);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 0;
            label1.Text = "Naslov";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(297, 46);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 1;
            label2.Text = "Cena";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(153, 46);
            label3.Name = "label3";
            label3.Size = new Size(23, 15);
            label3.TabIndex = 2;
            label3.Text = "Tip";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(418, 46);
            label4.Name = "label4";
            label4.Size = new Size(62, 15);
            label4.TabIndex = 3;
            label4.Text = "Posebnost";
            label4.Click += label4_Click;
            // 
            // txtNaslov
            // 
            txtNaslov.Location = new Point(44, 68);
            txtNaslov.Name = "txtNaslov";
            txtNaslov.Size = new Size(70, 23);
            txtNaslov.TabIndex = 4;
            txtNaslov.TextChanged += txtNaslov_TextChanged;
            // 
            // numCena
            // 
            numCena.Location = new Point(297, 68);
            numCena.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numCena.Name = "numCena";
            numCena.Size = new Size(80, 23);
            numCena.TabIndex = 5;
            numCena.ValueChanged += numCena_ValueChanged;
            // 
            // cmbTip
            // 
            cmbTip.FormattingEnabled = true;
            cmbTip.Items.AddRange(new object[] { "Hisa", "Stanovanje", "Garaža", "Skladišče" });
            cmbTip.Location = new Point(153, 68);
            cmbTip.Name = "cmbTip";
            cmbTip.Size = new Size(104, 23);
            cmbTip.TabIndex = 6;
            cmbTip.SelectedIndexChanged += cmbTip_SelectedIndexChanged;
            // 
            // numPosebnost
            // 
            numPosebnost.Location = new Point(418, 69);
            numPosebnost.Name = "numPosebnost";
            numPosebnost.Size = new Size(120, 23);
            numPosebnost.TabIndex = 7;
            numPosebnost.ValueChanged += numPosebnost_ValueChanged;
            // 
            // btnDodaj
            // 
            btnDodaj.Location = new Point(573, 69);
            btnDodaj.Name = "btnDodaj";
            btnDodaj.Size = new Size(136, 23);
            btnDodaj.TabIndex = 8;
            btnDodaj.Text = "Dodaj Nepremičnino";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(51, 298);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 10;
            label5.Text = "Vseh neprimičnin: ";
            // 
            // lblStevec
            // 
            lblStevec.AutoSize = true;
            lblStevec.Location = new Point(162, 298);
            lblStevec.Name = "lblStevec";
            lblStevec.Size = new Size(0, 15);
            lblStevec.TabIndex = 11;
            lblStevec.Click += label6_Click;
            // 
            // btnPrimerjaj
            // 
            btnPrimerjaj.Location = new Point(54, 327);
            btnPrimerjaj.Name = "btnPrimerjaj";
            btnPrimerjaj.Size = new Size(146, 23);
            btnPrimerjaj.TabIndex = 12;
            btnPrimerjaj.Text = "Primerjaj izbrani";
            btnPrimerjaj.UseVisualStyleBackColor = true;
            btnPrimerjaj.Click += btnPrimerjaj_Click_1;
            // 
            // btnCenaDavek
            // 
            btnCenaDavek.Location = new Point(54, 365);
            btnCenaDavek.Name = "btnCenaDavek";
            btnCenaDavek.Size = new Size(146, 23);
            btnCenaDavek.TabIndex = 13;
            btnCenaDavek.Text = "Prikaži ceno z davkom";
            btnCenaDavek.UseVisualStyleBackColor = true;
            btnCenaDavek.Click += btnCenaDavek_Click_1;
            // 
            // dgvNepremicnine
            // 
            dgvNepremicnine.AllowUserToAddRows = false;
            dgvNepremicnine.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNepremicnine.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNepremicnine.Columns.AddRange(new DataGridViewColumn[] { Naslov, Tip, Posebnost, Cena });
            dgvNepremicnine.Location = new Point(44, 97);
            dgvNepremicnine.Name = "dgvNepremicnine";
            dgvNepremicnine.ReadOnly = true;
            dgvNepremicnine.RowHeadersVisible = false;
            dgvNepremicnine.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNepremicnine.Size = new Size(494, 170);
            dgvNepremicnine.TabIndex = 14;
            // 
            // Naslov
            // 
            Naslov.HeaderText = "Naslov";
            Naslov.Name = "Naslov";
            Naslov.ReadOnly = true;
            // 
            // Tip
            // 
            Tip.HeaderText = "Tip";
            Tip.Name = "Tip";
            Tip.ReadOnly = true;
            // 
            // Posebnost
            // 
            Posebnost.HeaderText = "Zemljišče / Nadstropje";
            Posebnost.Name = "Posebnost";
            Posebnost.ReadOnly = true;
            // 
            // Cena
            // 
            Cena.HeaderText = "Cena (€)";
            Cena.Name = "Cena";
            Cena.ReadOnly = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvNepremicnine);
            Controls.Add(btnCenaDavek);
            Controls.Add(btnPrimerjaj);
            Controls.Add(lblStevec);
            Controls.Add(label5);
            Controls.Add(btnDodaj);
            Controls.Add(numPosebnost);
            Controls.Add(cmbTip);
            Controls.Add(numCena);
            Controls.Add(txtNaslov);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numCena).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPosebnost).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvNepremicnine).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNaslov;
        private NumericUpDown numCena;
        private ComboBox cmbTip;
        private NumericUpDown numPosebnost;
        private Button btnDodaj;
        private Label label5;
        private Label lblStevec;
        private Button btnPrimerjaj;
        private Button btnCenaDavek;
        private DataGridView dgvNepremicnine;
        private DataGridViewTextBoxColumn Naslov;
        private DataGridViewTextBoxColumn Tip;
        private DataGridViewTextBoxColumn Posebnost;
        private DataGridViewTextBoxColumn Cena;
    }
}
