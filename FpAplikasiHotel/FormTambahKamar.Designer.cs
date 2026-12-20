namespace FpAplikasiHotel
{
    partial class FormTambahKamar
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
            this.lblLogin = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.nudJumlahKasur = new System.Windows.Forms.NumericUpDown();
            this.btnBatal = new System.Windows.Forms.Button();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.nudNomorKamar = new System.Windows.Forms.NumericUpDown();
            this.nudHarga = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.nudJumlahKasur)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNomorKamar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHarga)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.Location = new System.Drawing.Point(123, 39);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(139, 24);
            this.lblLogin.TabIndex = 7;
            this.lblLogin.Text = "Tambah Kamar";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(80, 95);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 8;
            this.label1.Text = "Nomor Kamar";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(80, 181);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Harga (per malam)";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(80, 138);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Jumlah Kasur";
            // 
            // nudJumlahKasur
            // 
            this.nudJumlahKasur.Location = new System.Drawing.Point(83, 154);
            this.nudJumlahKasur.Name = "nudJumlahKasur";
            this.nudJumlahKasur.Size = new System.Drawing.Size(221, 20);
            this.nudJumlahKasur.TabIndex = 14;
            // 
            // btnBatal
            // 
            this.btnBatal.Location = new System.Drawing.Point(83, 227);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(78, 24);
            this.btnBatal.TabIndex = 16;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = true;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(226, 227);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(78, 24);
            this.btnSimpan.TabIndex = 17;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // nudNomorKamar
            // 
            this.nudNomorKamar.Location = new System.Drawing.Point(83, 111);
            this.nudNomorKamar.Name = "nudNomorKamar";
            this.nudNomorKamar.Size = new System.Drawing.Size(221, 20);
            this.nudNomorKamar.TabIndex = 18;
            // 
            // nudHarga
            // 
            this.nudHarga.Location = new System.Drawing.Point(83, 197);
            this.nudHarga.Name = "nudHarga";
            this.nudHarga.Size = new System.Drawing.Size(221, 20);
            this.nudHarga.TabIndex = 19;
            // 
            // FormTambahKamar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 291);
            this.Controls.Add(this.nudHarga);
            this.Controls.Add(this.nudNomorKamar);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.nudJumlahKasur);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLogin);
            this.Name = "FormTambahKamar";
            this.Text = "FormTambahKamar";
            ((System.ComponentModel.ISupportInitialize)(this.nudJumlahKasur)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNomorKamar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHarga)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nudJumlahKasur;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.NumericUpDown nudNomorKamar;
        private System.Windows.Forms.NumericUpDown nudHarga;
    }
}