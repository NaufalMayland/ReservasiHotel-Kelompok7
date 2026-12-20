namespace FpAplikasiHotel
{
    partial class FormDataReservasiPetugas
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
            this.dgvReservasi = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnFormDataPelanggan = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnFormDataRiwayat = new System.Windows.Forms.Button();
            this.btnFormDataReservasi = new System.Windows.Forms.Button();
            this.lblMenu = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.btnTambahDataReservasi = new System.Windows.Forms.Button();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCari = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasi)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvReservasi
            // 
            this.dgvReservasi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservasi.Location = new System.Drawing.Point(4, 32);
            this.dgvReservasi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvReservasi.Name = "dgvReservasi";
            this.dgvReservasi.RowHeadersWidth = 51;
            this.dgvReservasi.Size = new System.Drawing.Size(713, 318);
            this.dgvReservasi.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnFormDataPelanggan);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.btnFormDataRiwayat);
            this.panel1.Controls.Add(this.btnFormDataReservasi);
            this.panel1.Controls.Add(this.lblMenu);
            this.panel1.Location = new System.Drawing.Point(9, 1);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(187, 442);
            this.panel1.TabIndex = 6;
            // 
            // btnFormDataPelanggan
            // 
            this.btnFormDataPelanggan.Location = new System.Drawing.Point(0, 128);
            this.btnFormDataPelanggan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFormDataPelanggan.Name = "btnFormDataPelanggan";
            this.btnFormDataPelanggan.Size = new System.Drawing.Size(187, 30);
            this.btnFormDataPelanggan.TabIndex = 8;
            this.btnFormDataPelanggan.TabStop = false;
            this.btnFormDataPelanggan.Text = "Data Pelanggan";
            this.btnFormDataPelanggan.UseVisualStyleBackColor = true;
            this.btnFormDataPelanggan.Click += new System.EventHandler(this.btnFormDataPelanggan_Click);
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
            // btnFormDataRiwayat
            // 
            this.btnFormDataRiwayat.Location = new System.Drawing.Point(0, 90);
            this.btnFormDataRiwayat.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFormDataRiwayat.Name = "btnFormDataRiwayat";
            this.btnFormDataRiwayat.Size = new System.Drawing.Size(187, 30);
            this.btnFormDataRiwayat.TabIndex = 5;
            this.btnFormDataRiwayat.TabStop = false;
            this.btnFormDataRiwayat.Text = "Data Riwayat";
            this.btnFormDataRiwayat.UseVisualStyleBackColor = true;
            this.btnFormDataRiwayat.Click += new System.EventHandler(this.btnFormDataRiwayat_Click);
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
            this.panel2.Controls.Add(this.dgvReservasi);
            this.panel2.Location = new System.Drawing.Point(209, 75);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(721, 354);
            this.panel2.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(208, 16);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 29);
            this.label1.TabIndex = 8;
            this.label1.Text = "Data Reservasi";
            // 
            // btnTambahDataReservasi
            // 
            this.btnTambahDataReservasi.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTambahDataReservasi.Location = new System.Drawing.Point(573, 18);
            this.btnTambahDataReservasi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnTambahDataReservasi.Name = "btnTambahDataReservasi";
            this.btnTambahDataReservasi.Size = new System.Drawing.Size(128, 30);
            this.btnTambahDataReservasi.TabIndex = 10;
            this.btnTambahDataReservasi.Text = "Tambah";
            this.btnTambahDataReservasi.UseVisualStyleBackColor = true;
            this.btnTambahDataReservasi.Click += new System.EventHandler(this.btnTambahDataReservasi_Click);
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckOut.Location = new System.Drawing.Point(820, 18);
            this.btnCheckOut.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(103, 30);
            this.btnCheckOut.TabIndex = 17;
            this.btnCheckOut.Text = "CheckOut";
            this.btnCheckOut.UseVisualStyleBackColor = true;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.Location = new System.Drawing.Point(709, 18);
            this.btnEdit.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(103, 30);
            this.btnEdit.TabIndex = 16;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(3, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Cari";
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(40, 3);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(207, 22);
            this.txtCari.TabIndex = 3;
            // 
            // FormDataReservasiPetugas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(939, 444);
            this.Controls.Add(this.btnCheckOut);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnTambahDataReservasi);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormDataReservasiPetugas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormDataReservasiPetugas";
            this.Load += new System.EventHandler(this.FormDataReservasiPetugas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasi)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReservasi;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnFormDataRiwayat;
        private System.Windows.Forms.Button btnFormDataReservasi;
        private System.Windows.Forms.Label lblMenu;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTambahDataReservasi;
        private System.Windows.Forms.Button btnFormDataPelanggan;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCari;
    }
}