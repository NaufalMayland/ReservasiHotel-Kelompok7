namespace FpAplikasiHotel
{
    partial class FormDataKamarAdmin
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnFormDataKamar = new System.Windows.Forms.Button();
            this.btnFormDataPetugas = new System.Windows.Forms.Button();
            this.btnFormDataReservasi = new System.Windows.Forms.Button();
            this.lblMenu = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dgvKamar = new System.Windows.Forms.DataGridView();
            this.btnTambahData = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKamar)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnFormDataKamar);
            this.panel1.Controls.Add(this.btnFormDataPetugas);
            this.panel1.Controls.Add(this.btnFormDataReservasi);
            this.panel1.Controls.Add(this.lblMenu);
            this.panel1.Location = new System.Drawing.Point(9, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(187, 442);
            this.panel1.TabIndex = 10;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(13, 399);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(160, 30);
            this.btnLogout.TabIndex = 7;
            this.btnLogout.TabStop = false;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnFormDataKamar
            // 
            this.btnFormDataKamar.Location = new System.Drawing.Point(0, 127);
            this.btnFormDataKamar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFormDataKamar.Name = "btnFormDataKamar";
            this.btnFormDataKamar.Size = new System.Drawing.Size(187, 30);
            this.btnFormDataKamar.TabIndex = 6;
            this.btnFormDataKamar.TabStop = false;
            this.btnFormDataKamar.Text = "Data Kamar";
            this.btnFormDataKamar.UseVisualStyleBackColor = true;
            this.btnFormDataKamar.Click += new System.EventHandler(this.btnFormDataKamar_Click);
            // 
            // btnFormDataPetugas
            // 
            this.btnFormDataPetugas.Location = new System.Drawing.Point(0, 90);
            this.btnFormDataPetugas.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFormDataPetugas.Name = "btnFormDataPetugas";
            this.btnFormDataPetugas.Size = new System.Drawing.Size(187, 30);
            this.btnFormDataPetugas.TabIndex = 5;
            this.btnFormDataPetugas.TabStop = false;
            this.btnFormDataPetugas.Text = "Data Petugas";
            this.btnFormDataPetugas.UseVisualStyleBackColor = true;
            this.btnFormDataPetugas.Click += new System.EventHandler(this.btnFormDataPetugas_Click);
            // 
            // btnFormDataReservasi
            // 
            this.btnFormDataReservasi.Location = new System.Drawing.Point(0, 53);
            this.btnFormDataReservasi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFormDataReservasi.Name = "btnFormDataReservasi";
            this.btnFormDataReservasi.Size = new System.Drawing.Size(187, 30);
            this.btnFormDataReservasi.TabIndex = 4;
            this.btnFormDataReservasi.TabStop = false;
            this.btnFormDataReservasi.Text = "Data Reservasi";
            this.btnFormDataReservasi.UseVisualStyleBackColor = true;
            this.btnFormDataReservasi.Click += new System.EventHandler(this.btnFormDataReservasi_Click);
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMenu.Location = new System.Drawing.Point(15, 15);
            this.lblMenu.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(77, 29);
            this.lblMenu.TabIndex = 4;
            this.lblMenu.Text = "Menu";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.txtCari);
            this.panel2.Controls.Add(this.dgvKamar);
            this.panel2.Location = new System.Drawing.Point(209, 75);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(721, 354);
            this.panel2.TabIndex = 11;
            // 
            // dgvKamar
            // 
            this.dgvKamar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKamar.Location = new System.Drawing.Point(4, 32);
            this.dgvKamar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvKamar.Name = "dgvKamar";
            this.dgvKamar.RowHeadersWidth = 51;
            this.dgvKamar.Size = new System.Drawing.Size(713, 318);
            this.dgvKamar.TabIndex = 0;
            this.dgvKamar.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKamar_CellContentClick);
            // 
            // btnTambahData
            // 
            this.btnTambahData.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTambahData.Location = new System.Drawing.Point(573, 18);
            this.btnTambahData.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTambahData.Name = "btnTambahData";
            this.btnTambahData.Size = new System.Drawing.Size(128, 30);
            this.btnTambahData.TabIndex = 13;
            this.btnTambahData.Text = "Tambah";
            this.btnTambahData.UseVisualStyleBackColor = true;
            this.btnTambahData.Click += new System.EventHandler(this.btnTambahData_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(208, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 29);
            this.label1.TabIndex = 12;
            this.label1.Text = "Data Kamar";
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(709, 18);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(103, 30);
            this.btnEdit.TabIndex = 14;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHapus.Location = new System.Drawing.Point(820, 18);
            this.btnHapus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(103, 30);
            this.btnHapus.TabIndex = 15;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(40, 3);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(207, 22);
            this.txtCari.TabIndex = 1;
            this.txtCari.TextChanged += new System.EventHandler(this.txtCari_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Cari";
            // 
            // FormDataKamarAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(939, 444);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnTambahData);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormDataKamarAdmin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDataKamarAdmin";
            this.Load += new System.EventHandler(this.FormDataKamarAdmin_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKamar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnFormDataKamar;
        private System.Windows.Forms.Button btnFormDataPetugas;
        private System.Windows.Forms.Button btnFormDataReservasi;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvKamar;
        private System.Windows.Forms.Button btnTambahData;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Label label2;
    }
}