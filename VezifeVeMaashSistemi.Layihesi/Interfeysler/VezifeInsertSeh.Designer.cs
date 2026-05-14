namespace VezifeVeMaashSistemi.Layihesi.Interfeysler
{
    partial class VezifeInsertSeh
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btngeri = new System.Windows.Forms.Button();
            this.btnev = new System.Windows.Forms.Button();
            this.vezifead = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.bazaemekhaqqi = new System.Windows.Forms.TextBox();
            this.btnvezifeelaveet = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.vezifeid = new System.Windows.Forms.TextBox();
            this.btnvezaxtar = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // btngeri
            // 
            this.btngeri.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btngeri.Location = new System.Drawing.Point(12, 11);
            this.btngeri.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btngeri.Name = "btngeri";
            this.btngeri.Size = new System.Drawing.Size(75, 23);
            this.btngeri.TabIndex = 0;
            this.btngeri.Text = "Geri";
            this.btngeri.UseVisualStyleBackColor = false;
            this.btngeri.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnev
            // 
            this.btnev.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnev.Location = new System.Drawing.Point(93, 11);
            this.btnev.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnev.Name = "btnev";
            this.btnev.Size = new System.Drawing.Size(75, 23);
            this.btnev.TabIndex = 2;
            this.btnev.Text = "Ev";
            this.btnev.UseVisualStyleBackColor = false;
            this.btnev.Click += new System.EventHandler(this.button2_Click);
            // 
            // vezifead
            // 
            this.vezifead.Location = new System.Drawing.Point(460, 122);
            this.vezifead.Multiline = true;
            this.vezifead.Name = "vezifead";
            this.vezifead.Size = new System.Drawing.Size(140, 22);
            this.vezifead.TabIndex = 3;
            this.vezifead.TextChanged += new System.EventHandler(this.vezifead_TextChanged);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(361, 125);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(93, 18);
            this.label1.TabIndex = 4;
            this.label1.Text = "vəzifənin adı:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(340, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 16);
            this.label2.TabIndex = 5;
            this.label2.Text = "baza əmək haqqı:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // bazaemekhaqqi
            // 
            this.bazaemekhaqqi.Location = new System.Drawing.Point(460, 147);
            this.bazaemekhaqqi.Multiline = true;
            this.bazaemekhaqqi.Name = "bazaemekhaqqi";
            this.bazaemekhaqqi.Size = new System.Drawing.Size(140, 22);
            this.bazaemekhaqqi.TabIndex = 6;
            this.bazaemekhaqqi.TextChanged += new System.EventHandler(this.bazaemekhaqqi_TextChanged);
            // 
            // btnvezifeelaveet
            // 
            this.btnvezifeelaveet.BackColor = System.Drawing.Color.Lime;
            this.btnvezifeelaveet.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnvezifeelaveet.Location = new System.Drawing.Point(460, 174);
            this.btnvezifeelaveet.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnvezifeelaveet.Name = "btnvezifeelaveet";
            this.btnvezifeelaveet.Size = new System.Drawing.Size(140, 60);
            this.btnvezifeelaveet.TabIndex = 8;
            this.btnvezifeelaveet.Text = "Əlavə et";
            this.btnvezifeelaveet.UseVisualStyleBackColor = false;
            this.btnvezifeelaveet.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(51, 127);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(84, 16);
            this.label4.TabIndex = 13;
            this.label4.Text = "Vəzifənin ID:";
            // 
            // vezifeid
            // 
            this.vezifeid.Location = new System.Drawing.Point(140, 124);
            this.vezifeid.Multiline = true;
            this.vezifeid.Name = "vezifeid";
            this.vezifeid.Size = new System.Drawing.Size(140, 22);
            this.vezifeid.TabIndex = 14;
            // 
            // btnvezaxtar
            // 
            this.btnvezaxtar.BackColor = System.Drawing.Color.Yellow;
            this.btnvezaxtar.Location = new System.Drawing.Point(140, 150);
            this.btnvezaxtar.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            this.btnvezaxtar.Name = "btnvezaxtar";
            this.btnvezaxtar.Size = new System.Drawing.Size(140, 60);
            this.btnvezaxtar.TabIndex = 15;
            this.btnvezaxtar.Text = "Vəzifə axtar";
            this.btnvezaxtar.UseVisualStyleBackColor = false;
            this.btnvezaxtar.Click += new System.EventHandler(this.btnvezaxtar_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(140, 214);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(140, 22);
            this.textBox1.TabIndex = 16;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(140, 242);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(140, 22);
            this.textBox2.TabIndex = 17;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle8;
            this.dataGridView1.Location = new System.Drawing.Point(651, 73);
            this.dataGridView1.Name = "dataGridView1";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(475, 396);
            this.dataGridView1.TabIndex = 3;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(648, 36);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(106, 16);
            this.label5.TabIndex = 18;
            this.label5.Text = "Vəzifələr cədvəli";
            // 
            // VezifeInsertSeh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(1138, 481);
            this.Controls.Add(this.btngeri);
            this.Controls.Add(this.btnev);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.btnvezaxtar);
            this.Controls.Add(this.vezifeid);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnvezifeelaveet);
            this.Controls.Add(this.bazaemekhaqqi);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.vezifead);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "VezifeInsertSeh";
            this.Text = "VezifeInsertSeh";
            this.Load += new System.EventHandler(this.VezifeInsertSeh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btngeri;
        private System.Windows.Forms.Button btnev;
        private System.Windows.Forms.TextBox vezifead;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox bazaemekhaqqi;
        private System.Windows.Forms.Button btnvezifeelaveet;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox vezifeid;
        private System.Windows.Forms.Button btnvezaxtar;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label5;
    }
}