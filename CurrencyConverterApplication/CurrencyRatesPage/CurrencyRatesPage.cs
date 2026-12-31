using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class CurrencyRatesPage : UserControl
    {
        private readonly ICurrencyRatesArchiveService _ratesService;
        private SortedList<DateTime, CurrencyRate> RatesList;

        private string archivePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"RatesArchive");
        public CurrencyRatesPage()
        {
            InitializeComponent();
            _ratesService = new CurrencyRatesArchiveService(archivePath);
            SetupDataGridView();
            LoadArchive();
        }
        private void LoadArchive()
        {
            RatesList = _ratesService.LoadAll();

            UpdateDatesComboBox();
        }

        private void UpdateDatesComboBox()
        {
            CB_Dates.SelectedIndexChanged -=
                CB_Dates_SelectedIndexChanged;

            CB_Dates.Items.Clear();

            CB_Dates.FormattingEnabled = true;

            CB_Dates.FormatString = "dd-MM-yyyy";

            CB_Dates.DropDownStyle =
                ComboBoxStyle.DropDownList;

            foreach (DateTime date in RatesList.Keys.Reverse())
            {
                CB_Dates.Items.Add(date);
            }

            CB_Dates.SelectedIndexChanged +=
                CB_Dates_SelectedIndexChanged;

            if (CB_Dates.Items.Count > 0)
            {
                CB_Dates.SelectedIndex = 0;
            }
            else
            {
                dataGridView1.DataSource = null;

                L_DateRates.Text = "";

                L_RatesCurrency.Text = "";
            }
        }

        private void SetupDataGridView()
        {
            dataGridView1.AutoGenerateColumns = false;

            dataGridView1.Columns.Clear();

            dataGridView1.RightToLeft = RightToLeft.Yes;

            dataGridView1.ReadOnly = true;

            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.RowHeadersVisible = false;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.RowTemplate.Height = 35;

            dataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Code",
                    HeaderText = "الرمز",
                    DataPropertyName = "Code",
                    FillWeight = 25
                }
            );

            dataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Currency",
                    HeaderText = "العملة",
                    DataPropertyName = "Currency",
                    FillWeight = 35
                }
            );

            dataGridView1.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Rate",
                    HeaderText = "لكل دولار",
                    DataPropertyName = "Rate",
                    FillWeight = 40,

                    DefaultCellStyle = new DataGridViewCellStyle
                    {
                        Format = "N4",

                        Alignment =
                            DataGridViewContentAlignment.MiddleCenter
                    }
                }
            );

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersHeight = 40;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Tahoma", 10, FontStyle.Bold);

            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.DefaultCellStyle.Font =
                new Font("Tahoma", 10);

            dataGridView1.DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                Color.AliceBlue;
        }

        private void B_ImportJSON_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files (*.json)|*.json";

                ofd.Multiselect = true;

                ofd.Title = "اختر ملفات أسعار العملات";

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                int imported =
                 _ratesService.ImportFiles(
                 new List<string>(ofd.FileNames)
                 );

                LoadArchive();

                MessageBox.Show(
                    $"تم استيراد {imported} ملفات بنجاح.",
                    "نتيجة الاستيراد",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void CB_Dates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CB_Dates.SelectedItem == null)
                return;

            DateTime selectedDate =
                (DateTime)CB_Dates.SelectedItem;

            if (!RatesList.TryGetValue(
                selectedDate.Date, out CurrencyRate selectedRate))
            {
                dataGridView1.DataSource = null;

                return;
            }

            List<CurrencyRateRow> rows =
                _ratesService.BuildRows(selectedRate);

            dataGridView1.DataSource = null;

            dataGridView1.DataSource = rows;

            L_DateRates.Text =
                selectedRate.Date.ToString("dd-MM-yyyy");

            L_RatesCurrency.Text =
                selectedRate.Rates.Count.ToString();
        }
    }
}   
