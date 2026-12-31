namespace CurrencyConverterApplication
{
    partial class CurrencyRatesPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CB_Dates = new System.Windows.Forms.ComboBox();
            this.B_ImportJSON = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.L_DateRates = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.L_RatesCurrency = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(284, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(322, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "أسعار العملات اليومية";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label2.Location = new System.Drawing.Point(545, 90);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 24);
            this.label2.TabIndex = 1;
            this.label2.Text = "التاريخ";
            // 
            // CB_Dates
            // 
            this.CB_Dates.FormattingEnabled = true;
            this.CB_Dates.Location = new System.Drawing.Point(341, 90);
            this.CB_Dates.Name = "CB_Dates";
            this.CB_Dates.Size = new System.Drawing.Size(181, 24);
            this.CB_Dates.TabIndex = 2;
            this.CB_Dates.SelectedIndexChanged += new System.EventHandler(this.CB_Dates_SelectedIndexChanged);
            // 
            // B_ImportJSON
            // 
            this.B_ImportJSON.BackColor = System.Drawing.Color.Navy;
            this.B_ImportJSON.FlatAppearance.BorderSize = 0;
            this.B_ImportJSON.Font = new System.Drawing.Font("Tahoma", 12F);
            this.B_ImportJSON.ForeColor = System.Drawing.SystemColors.Control;
            this.B_ImportJSON.Location = new System.Drawing.Point(87, 84);
            this.B_ImportJSON.Name = "B_ImportJSON";
            this.B_ImportJSON.Size = new System.Drawing.Size(203, 41);
            this.B_ImportJSON.TabIndex = 3;
            this.B_ImportJSON.Text = "إستيراد JSON";
            this.B_ImportJSON.UseVisualStyleBackColor = false;
            this.B_ImportJSON.Click += new System.EventHandler(this.B_ImportJSON_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(36, 183);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(746, 414);
            this.dataGridView1.TabIndex = 4;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label3.Location = new System.Drawing.Point(637, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 24);
            this.label3.TabIndex = 1;
            this.label3.Text = "تاريخ الأسعار";
            // 
            // L_DateRates
            // 
            this.L_DateRates.AutoSize = true;
            this.L_DateRates.Font = new System.Drawing.Font("Tahoma", 12F);
            this.L_DateRates.Location = new System.Drawing.Point(526, 135);
            this.L_DateRates.Name = "L_DateRates";
            this.L_DateRates.Size = new System.Drawing.Size(0, 24);
            this.L_DateRates.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F);
            this.label4.Location = new System.Drawing.Point(385, 135);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 24);
            this.label4.TabIndex = 1;
            this.label4.Text = "| عدد العملات";
            // 
            // L_RatesCurrency
            // 
            this.L_RatesCurrency.AutoSize = true;
            this.L_RatesCurrency.Font = new System.Drawing.Font("Tahoma", 12F);
            this.L_RatesCurrency.Location = new System.Drawing.Point(338, 135);
            this.L_RatesCurrency.Name = "L_RatesCurrency";
            this.L_RatesCurrency.Size = new System.Drawing.Size(0, 24);
            this.L_RatesCurrency.TabIndex = 1;
            // 
            // CurrencyRatesPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.B_ImportJSON);
            this.Controls.Add(this.CB_Dates);
            this.Controls.Add(this.L_RatesCurrency);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.L_DateRates);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "CurrencyRatesPage";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(820, 620);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox CB_Dates;
        private System.Windows.Forms.Button B_ImportJSON;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label L_DateRates;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label L_RatesCurrency;
    }
}
