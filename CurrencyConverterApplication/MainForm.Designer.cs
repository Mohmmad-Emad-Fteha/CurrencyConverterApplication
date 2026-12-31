namespace CurrencyConverterApplication
{
    partial class MainForm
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
            this.PanelSideBar = new System.Windows.Forms.Panel();
            this.B_Menu = new System.Windows.Forms.Button();
            this.B_Logout = new System.Windows.Forms.Button();
            this.B_HistoricalAnalysis = new System.Windows.Forms.Button();
            this.B_Favorites = new System.Windows.Forms.Button();
            this.B_CurrencyConverter = new System.Windows.Forms.Button();
            this.B_CurrencyRates = new System.Windows.Forms.Button();
            this.B_Home = new System.Windows.Forms.Button();
            this.ContentPanel = new System.Windows.Forms.Panel();
            this.PanelSideBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelSideBar
            // 
            this.PanelSideBar.BackColor = System.Drawing.Color.MidnightBlue;
            this.PanelSideBar.Controls.Add(this.B_Menu);
            this.PanelSideBar.Controls.Add(this.B_Logout);
            this.PanelSideBar.Controls.Add(this.B_HistoricalAnalysis);
            this.PanelSideBar.Controls.Add(this.B_Favorites);
            this.PanelSideBar.Controls.Add(this.B_CurrencyConverter);
            this.PanelSideBar.Controls.Add(this.B_CurrencyRates);
            this.PanelSideBar.Controls.Add(this.B_Home);
            this.PanelSideBar.Dock = System.Windows.Forms.DockStyle.Right;
            this.PanelSideBar.Location = new System.Drawing.Point(812, 0);
            this.PanelSideBar.Name = "PanelSideBar";
            this.PanelSideBar.Size = new System.Drawing.Size(220, 603);
            this.PanelSideBar.TabIndex = 1;
            // 
            // B_Menu
            // 
            this.B_Menu.FlatAppearance.BorderSize = 0;
            this.B_Menu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_Menu.Font = new System.Drawing.Font("Tahoma", 14F);
            this.B_Menu.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_Menu.Location = new System.Drawing.Point(15, 24);
            this.B_Menu.Name = "B_Menu";
            this.B_Menu.Size = new System.Drawing.Size(180, 77);
            this.B_Menu.TabIndex = 1;
            this.B_Menu.Text = "قائمة";
            this.B_Menu.UseVisualStyleBackColor = false;
            // 
            // B_Logout
            // 
            this.B_Logout.FlatAppearance.BorderSize = 0;
            this.B_Logout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_Logout.Font = new System.Drawing.Font("Tahoma", 13F);
            this.B_Logout.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_Logout.Location = new System.Drawing.Point(15, 408);
            this.B_Logout.Name = "B_Logout";
            this.B_Logout.Size = new System.Drawing.Size(180, 50);
            this.B_Logout.TabIndex = 1;
            this.B_Logout.Text = "تسجيل الخروج";
            this.B_Logout.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.B_Logout.UseVisualStyleBackColor = false;
            this.B_Logout.Click += new System.EventHandler(this.B_Logout_Click);
            // 
            // B_HistoricalAnalysis
            // 
            this.B_HistoricalAnalysis.FlatAppearance.BorderSize = 0;
            this.B_HistoricalAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_HistoricalAnalysis.Font = new System.Drawing.Font("Tahoma", 13F);
            this.B_HistoricalAnalysis.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_HistoricalAnalysis.Location = new System.Drawing.Point(15, 347);
            this.B_HistoricalAnalysis.Name = "B_HistoricalAnalysis";
            this.B_HistoricalAnalysis.Size = new System.Drawing.Size(180, 50);
            this.B_HistoricalAnalysis.TabIndex = 1;
            this.B_HistoricalAnalysis.Text = "التحليل التاريخي";
            this.B_HistoricalAnalysis.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.B_HistoricalAnalysis.UseVisualStyleBackColor = false;
            // 
            // B_Favorites
            // 
            this.B_Favorites.FlatAppearance.BorderSize = 0;
            this.B_Favorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_Favorites.Font = new System.Drawing.Font("Tahoma", 13F);
            this.B_Favorites.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_Favorites.Location = new System.Drawing.Point(15, 291);
            this.B_Favorites.Name = "B_Favorites";
            this.B_Favorites.Size = new System.Drawing.Size(180, 50);
            this.B_Favorites.TabIndex = 1;
            this.B_Favorites.Text = "المفضلة";
            this.B_Favorites.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.B_Favorites.UseVisualStyleBackColor = false;
            this.B_Favorites.Click += new System.EventHandler(this.B_Favorites_Click);
            // 
            // B_CurrencyConverter
            // 
            this.B_CurrencyConverter.FlatAppearance.BorderSize = 0;
            this.B_CurrencyConverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_CurrencyConverter.Font = new System.Drawing.Font("Tahoma", 13F);
            this.B_CurrencyConverter.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_CurrencyConverter.Location = new System.Drawing.Point(15, 235);
            this.B_CurrencyConverter.Name = "B_CurrencyConverter";
            this.B_CurrencyConverter.Size = new System.Drawing.Size(180, 50);
            this.B_CurrencyConverter.TabIndex = 1;
            this.B_CurrencyConverter.Text = "تحويل العملات";
            this.B_CurrencyConverter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.B_CurrencyConverter.UseVisualStyleBackColor = false;
            this.B_CurrencyConverter.Click += new System.EventHandler(this.B_CurrencyConverter_Click);
            // 
            // B_CurrencyRates
            // 
            this.B_CurrencyRates.FlatAppearance.BorderSize = 0;
            this.B_CurrencyRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_CurrencyRates.Font = new System.Drawing.Font("Tahoma", 13F);
            this.B_CurrencyRates.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_CurrencyRates.Location = new System.Drawing.Point(15, 173);
            this.B_CurrencyRates.Name = "B_CurrencyRates";
            this.B_CurrencyRates.Size = new System.Drawing.Size(180, 50);
            this.B_CurrencyRates.TabIndex = 1;
            this.B_CurrencyRates.Text = "اسعار العملات";
            this.B_CurrencyRates.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.B_CurrencyRates.UseVisualStyleBackColor = false;
            this.B_CurrencyRates.Click += new System.EventHandler(this.B_CurrencyRates_Click);
            // 
            // B_Home
            // 
            this.B_Home.FlatAppearance.BorderSize = 0;
            this.B_Home.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.B_Home.Font = new System.Drawing.Font("Tahoma", 13F);
            this.B_Home.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.B_Home.Location = new System.Drawing.Point(15, 115);
            this.B_Home.Name = "B_Home";
            this.B_Home.Size = new System.Drawing.Size(180, 50);
            this.B_Home.TabIndex = 1;
            this.B_Home.Text = "الرئيسية ";
            this.B_Home.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.B_Home.UseVisualStyleBackColor = false;
            this.B_Home.Click += new System.EventHandler(this.B_Home_Click);
            // 
            // ContentPanel
            // 
            this.ContentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ContentPanel.Location = new System.Drawing.Point(0, 0);
            this.ContentPanel.Name = "ContentPanel";
            this.ContentPanel.Size = new System.Drawing.Size(812, 603);
            this.ContentPanel.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1032, 603);
            this.Controls.Add(this.ContentPanel);
            this.Controls.Add(this.PanelSideBar);
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.PanelSideBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PanelSideBar;
        private System.Windows.Forms.Button B_Menu;
        private System.Windows.Forms.Button B_Logout;
        private System.Windows.Forms.Button B_HistoricalAnalysis;
        private System.Windows.Forms.Button B_Favorites;
        private System.Windows.Forms.Button B_CurrencyConverter;
        private System.Windows.Forms.Button B_CurrencyRates;
        private System.Windows.Forms.Button B_Home;
        private System.Windows.Forms.Panel ContentPanel;
    }
}