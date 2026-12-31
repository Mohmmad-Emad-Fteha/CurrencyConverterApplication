namespace CurrencyConverterApplication
{
    partial class CurrencyConverterPage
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
            this.L_RateDate = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CB_FromCurrency = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TB_Amount = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.CB_ToCurrency = new System.Windows.Forms.ComboBox();
            this.TB_Result = new System.Windows.Forms.TextBox();
            this.B_Swap = new System.Windows.Forms.Button();
            this.B_Convert = new System.Windows.Forms.Button();
            this.B_Favorite = new System.Windows.Forms.Button();
            this.L_ExchangeRate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(434, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(216, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "تحويل العملات";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(557, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(193, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "أحدث تاريخ للأسعار";
            // 
            // L_RateDate
            // 
            this.L_RateDate.AutoSize = true;
            this.L_RateDate.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_RateDate.ForeColor = System.Drawing.Color.Navy;
            this.L_RateDate.Location = new System.Drawing.Point(425, 100);
            this.L_RateDate.Name = "L_RateDate";
            this.L_RateDate.Size = new System.Drawing.Size(0, 28);
            this.L_RateDate.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Navy;
            this.label4.Location = new System.Drawing.Point(490, 172);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 28);
            this.label4.TabIndex = 1;
            this.label4.Text = "من عملة";
            // 
            // CB_FromCurrency
            // 
            this.CB_FromCurrency.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_FromCurrency.FormattingEnabled = true;
            this.CB_FromCurrency.Location = new System.Drawing.Point(124, 172);
            this.CB_FromCurrency.Name = "CB_FromCurrency";
            this.CB_FromCurrency.Size = new System.Drawing.Size(330, 36);
            this.CB_FromCurrency.TabIndex = 2;
            this.CB_FromCurrency.SelectedIndexChanged += new System.EventHandler(this.CB_FromCurrency_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Navy;
            this.label5.Location = new System.Drawing.Point(490, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 28);
            this.label5.TabIndex = 1;
            this.label5.Text = "المبلغ";
            // 
            // TB_Amount
            // 
            this.TB_Amount.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Amount.Location = new System.Drawing.Point(124, 218);
            this.TB_Amount.Name = "TB_Amount";
            this.TB_Amount.Size = new System.Drawing.Size(330, 35);
            this.TB_Amount.TabIndex = 3;
            this.TB_Amount.TextChanged += new System.EventHandler(this.TB_Amount_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Navy;
            this.label6.Location = new System.Drawing.Point(490, 335);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(103, 28);
            this.label6.TabIndex = 1;
            this.label6.Text = "إلى عملة";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Navy;
            this.label7.Location = new System.Drawing.Point(490, 382);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(180, 28);
            this.label7.TabIndex = 1;
            this.label7.Text = "المبلغ بعد التحويل";
            // 
            // CB_ToCurrency
            // 
            this.CB_ToCurrency.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CB_ToCurrency.FormattingEnabled = true;
            this.CB_ToCurrency.Location = new System.Drawing.Point(124, 335);
            this.CB_ToCurrency.Name = "CB_ToCurrency";
            this.CB_ToCurrency.Size = new System.Drawing.Size(330, 36);
            this.CB_ToCurrency.TabIndex = 2;
            this.CB_ToCurrency.SelectedIndexChanged += new System.EventHandler(this.CB_ToCurrency_SelectedIndexChanged);
            // 
            // TB_Result
            // 
            this.TB_Result.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TB_Result.Location = new System.Drawing.Point(124, 381);
            this.TB_Result.Name = "TB_Result";
            this.TB_Result.Size = new System.Drawing.Size(330, 35);
            this.TB_Result.TabIndex = 3;
            // 
            // B_Swap
            // 
            this.B_Swap.BackColor = System.Drawing.Color.Navy;
            this.B_Swap.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B_Swap.ForeColor = System.Drawing.SystemColors.Control;
            this.B_Swap.Location = new System.Drawing.Point(124, 272);
            this.B_Swap.Name = "B_Swap";
            this.B_Swap.Size = new System.Drawing.Size(330, 41);
            this.B_Swap.TabIndex = 4;
            this.B_Swap.Text = "تبديل العملات";
            this.B_Swap.UseVisualStyleBackColor = false;
            this.B_Swap.Click += new System.EventHandler(this.B_Swap_Click);
            // 
            // B_Convert
            // 
            this.B_Convert.BackColor = System.Drawing.Color.Navy;
            this.B_Convert.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B_Convert.ForeColor = System.Drawing.SystemColors.Control;
            this.B_Convert.Location = new System.Drawing.Point(309, 436);
            this.B_Convert.Name = "B_Convert";
            this.B_Convert.Size = new System.Drawing.Size(145, 41);
            this.B_Convert.TabIndex = 4;
            this.B_Convert.Text = "تحويل";
            this.B_Convert.UseVisualStyleBackColor = false;
            this.B_Convert.Click += new System.EventHandler(this.B_Convert_Click);
            // 
            // B_Favorite
            // 
            this.B_Favorite.BackColor = System.Drawing.Color.Navy;
            this.B_Favorite.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B_Favorite.ForeColor = System.Drawing.SystemColors.Control;
            this.B_Favorite.Location = new System.Drawing.Point(124, 436);
            this.B_Favorite.Name = "B_Favorite";
            this.B_Favorite.Size = new System.Drawing.Size(179, 41);
            this.B_Favorite.TabIndex = 4;
            this.B_Favorite.Text = "إضافة للمفضلة";
            this.B_Favorite.UseVisualStyleBackColor = false;
            this.B_Favorite.Click += new System.EventHandler(this.B_Favorite_Click);
            // 
            // L_ExchangeRate
            // 
            this.L_ExchangeRate.AutoSize = true;
            this.L_ExchangeRate.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_ExchangeRate.ForeColor = System.Drawing.Color.Navy;
            this.L_ExchangeRate.Location = new System.Drawing.Point(516, 520);
            this.L_ExchangeRate.Name = "L_ExchangeRate";
            this.L_ExchangeRate.Size = new System.Drawing.Size(0, 28);
            this.L_ExchangeRate.TabIndex = 1;
            // 
            // CurrencyConverterPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.B_Favorite);
            this.Controls.Add(this.B_Convert);
            this.Controls.Add(this.B_Swap);
            this.Controls.Add(this.TB_Result);
            this.Controls.Add(this.CB_ToCurrency);
            this.Controls.Add(this.TB_Amount);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.CB_FromCurrency);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.L_ExchangeRate);
            this.Controls.Add(this.L_RateDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "CurrencyConverterPage";
            this.Size = new System.Drawing.Size(812, 600);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label L_RateDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox CB_FromCurrency;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TB_Amount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox CB_ToCurrency;
        private System.Windows.Forms.TextBox TB_Result;
        private System.Windows.Forms.Button B_Swap;
        private System.Windows.Forms.Button B_Convert;
        private System.Windows.Forms.Button B_Favorite;
        private System.Windows.Forms.Label L_ExchangeRate;
    }
}
