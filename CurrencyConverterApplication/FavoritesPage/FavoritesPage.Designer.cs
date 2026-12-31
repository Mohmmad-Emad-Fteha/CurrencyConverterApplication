namespace CurrencyConverterApplication
{
    partial class FavoritesPage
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
            this.B_UsePair = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.B_DeleteSelected = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // B_UsePair
            // 
            this.B_UsePair.BackColor = System.Drawing.Color.Navy;
            this.B_UsePair.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B_UsePair.ForeColor = System.Drawing.SystemColors.Control;
            this.B_UsePair.Location = new System.Drawing.Point(440, 129);
            this.B_UsePair.Name = "B_UsePair";
            this.B_UsePair.Size = new System.Drawing.Size(242, 41);
            this.B_UsePair.TabIndex = 5;
            this.B_UsePair.Text = "استخدام الزوج";
            this.B_UsePair.UseVisualStyleBackColor = false;
            this.B_UsePair.Click += new System.EventHandler(this.B_UsePair_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Navy;
            this.label1.Location = new System.Drawing.Point(409, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 36);
            this.label1.TabIndex = 6;
            this.label1.Text = "التحويلات المفضلة";
            // 
            // B_DeleteSelected
            // 
            this.B_DeleteSelected.BackColor = System.Drawing.Color.Navy;
            this.B_DeleteSelected.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B_DeleteSelected.ForeColor = System.Drawing.SystemColors.Control;
            this.B_DeleteSelected.Location = new System.Drawing.Point(160, 129);
            this.B_DeleteSelected.Name = "B_DeleteSelected";
            this.B_DeleteSelected.Size = new System.Drawing.Size(251, 41);
            this.B_DeleteSelected.TabIndex = 5;
            this.B_DeleteSelected.Text = "حذف المحدد";
            this.B_DeleteSelected.UseVisualStyleBackColor = false;
            this.B_DeleteSelected.Click += new System.EventHandler(this.B_DeleteSelected_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(160, 230);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 26;
            this.dataGridView1.Size = new System.Drawing.Size(522, 285);
            this.dataGridView1.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Navy;
            this.label2.Location = new System.Drawing.Point(346, 536);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(378, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "انقر نقراً مزدوجاً على الصنف لاستخدام الصنف";
            // 
            // FavoritesPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.B_DeleteSelected);
            this.Controls.Add(this.B_UsePair);
            this.Name = "FavoritesPage";
            this.Size = new System.Drawing.Size(812, 600);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button B_UsePair;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button B_DeleteSelected;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label2;
    }
}
