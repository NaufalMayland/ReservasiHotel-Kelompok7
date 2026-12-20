namespace FpAplikasiHotel
{
    partial class FormEditKamar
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
            this.nudHarga = new System.Windows.Forms.NumericUpDown();
            this.nudNomorKamar = new System.Windows.Forms.NumericUpDown();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnBatal = new System.Windows.Forms.Button();
            this.nudJumlahKasur = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudHarga)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNomorKamar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudJumlahKasur)).BeginInit();
            this.SuspendLayout();
            // 
            // nudHarga
            // 
            this.nudHarga.Location = new System.Drawing.Point(111, 242);
            this.nudHarga.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nudHarga.Name = "nudHarga";
            this.nudHarga.Size = new System.Drawing.Size(295, 22);
            this.nudHarga.TabIndex = 28;
            // 
            // nudNomorKamar
            // 
            this.nudNomorKamar.Location = new System.Drawing.Point(111, 137);
            this.nudNomorKamar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nudNomorKamar.Name = "nudNomorKamar";
            this.nudNomorKamar.Size = new System.Drawing.Size(295, 22);
            this.nudNomorKamar.TabIndex = 27;
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(301, 279);
            this.btnSimpan.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(104, 30);
            this.btnSimpan.TabIndex = 26;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnBatal
            // 
            this.btnBatal.Location = new System.Drawing.Point(111, 279);
            this.btnBatal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(104, 30);
            this.btnBatal.TabIndex = 25;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = true;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // nudJumlahKasur
            // 
            this.nudJumlahKasur.Location = new System.Drawing.Point(111, 190);
            this.nudJumlahKasur.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nudJumlahKasur.Name = "nudJumlahKasur";
            this.nudJumlahKasur.Size = new System.Drawing.Size(295, 22);
            this.nudJumlahKasur.TabIndex = 24;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(107, 170);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 23;
            this.label3.Text = "Jumlah Kasur";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(107, 223);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(120, 16);
            this.label2.TabIndex = 22;
            this.label2.Text = "Harga (per malam)";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(107, 117);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 21;
            this.label1.Text = "Nomor Kamar";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogin.Location = new System.Drawing.Point(189, 48);
            this.lblLogin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(131, 29);
            this.lblLogin.TabIndex = 20;
            this.lblLogin.Text = "Edit Kamar";
            // 
            // FormEditKamar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(512, 358);
            this.Controls.Add(this.nudHarga);
            this.Controls.Add(this.nudNomorKamar);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.nudJumlahKasur);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLogin);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "FormEditKamar";
            this.Text = "FormEditKamar";
            this.Load += new System.EventHandler(this.FormEditKamar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudHarga)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudNomorKamar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudJumlahKasur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown nudHarga;
        private System.Windows.Forms.NumericUpDown nudNomorKamar;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.NumericUpDown nudJumlahKasur;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblLogin;
    }
}