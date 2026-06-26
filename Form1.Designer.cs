namespace Eş_Kart_Bulmaca
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.button16 = new System.Windows.Forms.Button();
            this.button15 = new System.Windows.Forms.Button();
            this.button14 = new System.Windows.Forms.Button();
            this.button13 = new System.Windows.Forms.Button();
            this.button12 = new System.Windows.Forms.Button();
            this.button11 = new System.Windows.Forms.Button();
            this.button10 = new System.Windows.Forms.Button();
            this.button9 = new System.Windows.Forms.Button();
            this.button8 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.sureSayaci = new System.Windows.Forms.Timer(this.components);
            this.lblSure = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lstSkorlar = new System.Windows.Forms.ListBox();
            this.btnSkoruKaydet = new System.Windows.Forms.Button();
            this.btnYenidenBaslat = new System.Windows.Forms.Button();
            this.btnOyunuKapat = new System.Windows.Forms.Button();
            this.tableLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.button16, 3, 3);
            this.tableLayoutPanel1.Controls.Add(this.button15, 2, 3);
            this.tableLayoutPanel1.Controls.Add(this.button14, 1, 3);
            this.tableLayoutPanel1.Controls.Add(this.button13, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.button12, 3, 2);
            this.tableLayoutPanel1.Controls.Add(this.button11, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.button10, 1, 2);
            this.tableLayoutPanel1.Controls.Add(this.button9, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.button8, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.button7, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.button6, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.button4, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.button3, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.button2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.button5, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.button1, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 4;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25.09294F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 24.72119F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(740, 539);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // button16
            // 
            this.button16.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button16.Location = new System.Drawing.Point(556, 423);
            this.button16.Name = "button16";
            this.button16.Size = new System.Drawing.Size(180, 94);
            this.button16.TabIndex = 15;
            this.button16.Text = "?";
            this.button16.UseVisualStyleBackColor = true;
            this.button16.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button15
            // 
            this.button15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button15.Location = new System.Drawing.Point(372, 423);
            this.button15.Name = "button15";
            this.button15.Size = new System.Drawing.Size(177, 94);
            this.button15.TabIndex = 14;
            this.button15.Text = "?";
            this.button15.UseVisualStyleBackColor = true;
            this.button15.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button14
            // 
            this.button14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button14.Location = new System.Drawing.Point(188, 423);
            this.button14.Name = "button14";
            this.button14.Size = new System.Drawing.Size(177, 94);
            this.button14.TabIndex = 13;
            this.button14.Text = "?";
            this.button14.UseVisualStyleBackColor = true;
            this.button14.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button13
            // 
            this.button13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button13.Location = new System.Drawing.Point(4, 423);
            this.button13.Name = "button13";
            this.button13.Size = new System.Drawing.Size(177, 94);
            this.button13.TabIndex = 12;
            this.button13.Text = "?";
            this.button13.UseVisualStyleBackColor = true;
            this.button13.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button12
            // 
            this.button12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button12.Location = new System.Drawing.Point(556, 289);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(180, 93);
            this.button12.TabIndex = 11;
            this.button12.Text = "?";
            this.button12.UseVisualStyleBackColor = true;
            this.button12.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button11
            // 
            this.button11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button11.Location = new System.Drawing.Point(372, 289);
            this.button11.Name = "button11";
            this.button11.Size = new System.Drawing.Size(177, 93);
            this.button11.TabIndex = 10;
            this.button11.Text = "?";
            this.button11.UseVisualStyleBackColor = true;
            this.button11.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button10
            // 
            this.button10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button10.Location = new System.Drawing.Point(188, 289);
            this.button10.Name = "button10";
            this.button10.Size = new System.Drawing.Size(177, 93);
            this.button10.TabIndex = 9;
            this.button10.Text = "?";
            this.button10.UseVisualStyleBackColor = true;
            this.button10.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button9
            // 
            this.button9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button9.Location = new System.Drawing.Point(4, 289);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(177, 93);
            this.button9.TabIndex = 8;
            this.button9.Text = "?";
            this.button9.UseVisualStyleBackColor = true;
            this.button9.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button8
            // 
            this.button8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button8.Location = new System.Drawing.Point(556, 155);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(180, 93);
            this.button8.TabIndex = 7;
            this.button8.Text = "?";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button7
            // 
            this.button7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button7.Location = new System.Drawing.Point(372, 155);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(177, 93);
            this.button7.TabIndex = 6;
            this.button7.Text = "?";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button6
            // 
            this.button6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button6.Location = new System.Drawing.Point(188, 155);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(177, 93);
            this.button6.TabIndex = 5;
            this.button6.Text = "?";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button4
            // 
            this.button4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button4.Location = new System.Drawing.Point(556, 21);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(180, 93);
            this.button4.TabIndex = 3;
            this.button4.Text = "?";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button3
            // 
            this.button3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button3.Location = new System.Drawing.Point(372, 21);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(177, 93);
            this.button3.TabIndex = 2;
            this.button3.Text = "?";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button2
            // 
            this.button2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button2.Location = new System.Drawing.Point(188, 21);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(177, 93);
            this.button2.TabIndex = 1;
            this.button2.Text = "?";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button5
            // 
            this.button5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button5.Location = new System.Drawing.Point(4, 155);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(177, 93);
            this.button5.TabIndex = 4;
            this.button5.Text = "?";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // button1
            // 
            this.button1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.button1.Location = new System.Drawing.Point(4, 21);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 93);
            this.button1.TabIndex = 0;
            this.button1.Text = "?";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.KartTiklandi);
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Location = new System.Drawing.Point(46, 33);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(70, 16);
            this.lblSure.TabIndex = 1;
            this.lblSure.Text = "süre = 0 sn";
            this.lblSure.Click += new System.EventHandler(this.lblSure_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnOyunuKapat);
            this.panel1.Controls.Add(this.btnYenidenBaslat);
            this.panel1.Controls.Add(this.btnSkoruKaydet);
            this.panel1.Controls.Add(this.lstSkorlar);
            this.panel1.Controls.Add(this.lblSure);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 539);
            this.panel1.TabIndex = 2;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.tableLayoutPanel1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(200, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(740, 539);
            this.panel2.TabIndex = 3;
            // 
            // lstSkorlar
            // 
            this.lstSkorlar.FormattingEnabled = true;
            this.lstSkorlar.ItemHeight = 16;
            this.lstSkorlar.Location = new System.Drawing.Point(23, 90);
            this.lstSkorlar.Name = "lstSkorlar";
            this.lstSkorlar.Size = new System.Drawing.Size(120, 180);
            this.lstSkorlar.TabIndex = 2;
            // 
            // btnSkoruKaydet
            // 
            this.btnSkoruKaydet.BackColor = System.Drawing.Color.Lime;
            this.btnSkoruKaydet.Enabled = false;
            this.btnSkoruKaydet.Location = new System.Drawing.Point(23, 304);
            this.btnSkoruKaydet.Name = "btnSkoruKaydet";
            this.btnSkoruKaydet.Size = new System.Drawing.Size(138, 26);
            this.btnSkoruKaydet.TabIndex = 3;
            this.btnSkoruKaydet.Text = "skor kaydet";
            this.btnSkoruKaydet.UseVisualStyleBackColor = false;
            this.btnSkoruKaydet.Click += new System.EventHandler(this.btnSkoruKaydet_Click);
            // 
            // btnYenidenBaslat
            // 
            this.btnYenidenBaslat.BackColor = System.Drawing.SystemColors.HotTrack;
            this.btnYenidenBaslat.Location = new System.Drawing.Point(23, 345);
            this.btnYenidenBaslat.Name = "btnYenidenBaslat";
            this.btnYenidenBaslat.Size = new System.Drawing.Size(138, 28);
            this.btnYenidenBaslat.TabIndex = 4;
            this.btnYenidenBaslat.Text = "yeniden başlat";
            this.btnYenidenBaslat.UseVisualStyleBackColor = false;
            this.btnYenidenBaslat.Click += new System.EventHandler(this.btnYenidenBaslat_Click);
            // 
            // btnOyunuKapat
            // 
            this.btnOyunuKapat.BackColor = System.Drawing.Color.Red;
            this.btnOyunuKapat.Location = new System.Drawing.Point(23, 400);
            this.btnOyunuKapat.Name = "btnOyunuKapat";
            this.btnOyunuKapat.Size = new System.Drawing.Size(138, 27);
            this.btnOyunuKapat.TabIndex = 5;
            this.btnOyunuKapat.Text = "Oyunu kapat";
            this.btnOyunuKapat.UseVisualStyleBackColor = false;
            this.btnOyunuKapat.Click += new System.EventHandler(this.btnOyunuKapat_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 539);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button16;
        private System.Windows.Forms.Button button15;
        private System.Windows.Forms.Button button14;
        private System.Windows.Forms.Button button13;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.Button button11;
        private System.Windows.Forms.Button button10;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Timer sureSayaci;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnYenidenBaslat;
        private System.Windows.Forms.Button btnSkoruKaydet;
        private System.Windows.Forms.ListBox lstSkorlar;
        private System.Windows.Forms.Button btnOyunuKapat;
    }
}

