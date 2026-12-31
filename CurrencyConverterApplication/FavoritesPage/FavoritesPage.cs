using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class FavoritesPage : UserControl
    {
        public FavoritesPage()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadFavorites(); 
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
        }

        private readonly IFavoritePairsService _favoritesService =
        FavoritePairsService.Instance;

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns.Clear();

            dataGridView1.RightToLeft = RightToLeft.Yes;

            // منع التعديل
            dataGridView1.ReadOnly = true;

            // منع الإضافة والحذف المباشر
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AllowUserToDeleteRows = false;

            // إخفاء رؤوس الصفوف
            dataGridView1.RowHeadersVisible = false;

            // تحديد صف كامل
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 40;

            // العملة المصدر
            dataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "FromCurrency",
                    HeaderText = "من عملة",
                    DataPropertyName = "Item1",
                    FillWeight = 50
                }
            );

            // العملة المستهدفة
            dataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "ToCurrency",
                    HeaderText = "إلى عملة",
                    DataPropertyName = "Item2",
                    FillWeight = 50
                }
            );

            // تنسيق رؤوس الأعمدة
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 10, FontStyle.Bold);

            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // تنسيق الصفوف
            dataGridView1.DefaultCellStyle.Font =
                new Font("Tahoma", 11);

            dataGridView1.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.AliceBlue;

            // خلفية الجدول
            dataGridView1.BackgroundColor = Color.White;

            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.GridColor = Color.LightGray;

            // رؤوس الأعمدة
            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersHeight = 45;

            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(25, 25, 112);

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            // الصفوف
            dataGridView1.RowTemplate.Height = 45;

            dataGridView1.DefaultCellStyle.BackColor = Color.White;

            dataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(0, 120, 215);

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.White;

            // الصفوف المتناوبة
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.AliceBlue;
        }

        private Tuple<string, string> GetSelectedPair()
        {
            if (dataGridView1.SelectedRows.Count == 0)
                return null;

            return dataGridView1.SelectedRows[0].DataBoundItem
                as Tuple<string, string>;
        }

        private void LoadFavorites()
        {
            dataGridView1.DataSource = null;

            dataGridView1.DataSource =
                _favoritesService.GetAllPairs();
        }

        private void UseSelectedPair()
        {
            Tuple<string, string> selectedPair =
                GetSelectedPair();

            if (selectedPair == null)
            {
                MessageBox.Show(
                    "يرجى تحديد زوج العملات أولاً.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MainForm mainForm = FindForm() as MainForm;

            if (mainForm == null)
                return;

            mainForm.OpenConverter(
                selectedPair.Item1,
                selectedPair.Item2
            );
        }

        private void B_UsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void dataGridView1_CellDoubleClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            Tuple<string, string> selectedPair =
                dataGridView1.Rows[e.RowIndex].DataBoundItem
                as Tuple<string, string>;

            if (selectedPair == null)
                return;

            MainForm mainForm = FindForm() as MainForm;

            if (mainForm == null)
                return;

            mainForm.OpenConverter(
                selectedPair.Item1,
                selectedPair.Item2
            );
        }

        private void B_DeleteSelected_Click(object sender, EventArgs e)
        {
            Tuple<string, string> selectedPair =
           GetSelectedPair();

            if (selectedPair == null)
            {
                MessageBox.Show(
                    "يرجى تحديد الزوج الذي تريد حذفه.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكد من حذف زوج العملات المحدد؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            bool deleted = _favoritesService.RemovePair(
                selectedPair.Item1,
                selectedPair.Item2
            );

            if (deleted)
            {
                LoadFavorites();

                MessageBox.Show(
                    "تم حذف زوج العملات بنجاح.",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}
