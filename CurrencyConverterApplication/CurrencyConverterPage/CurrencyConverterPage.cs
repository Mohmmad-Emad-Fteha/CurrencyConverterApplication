using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class CurrencyConverterPage : UserControl
    {

        private readonly ICurrencyRatesArchiveService _ratesService;

        private readonly ICurrencyConversionService _conversionService;
        private CurrencyRate latestRate;

        private string archivePath =
                Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RatesArchive"
                );

        public CurrencyConverterPage()
        {
            InitializeComponent();
            _ratesService =
            new CurrencyRatesArchiveService(archivePath);

            _conversionService =
                new CurrencyConversionService();

            LoadLatestRates();

        }

        public CurrencyConverterPage(string fromCurrency,string toCurrency) : this()
        {
            SetCurrencyPair(fromCurrency, toCurrency);
        }

        public void SetCurrencyPair(string fromCurrency,string toCurrency)
        {
            if (CB_FromCurrency.Items.Contains(fromCurrency) &&
                CB_ToCurrency.Items.Contains(toCurrency))
            {
                CB_FromCurrency.SelectedItem = fromCurrency;

                CB_ToCurrency.SelectedItem = toCurrency;

                ConvertCurrency(out _);
            }
        }

        private void LoadLatestRates()
        {
            try
            {
                SortedList<DateTime, CurrencyRate> ratesList =
                    _ratesService.LoadAll();

                if (ratesList.Count == 0)
                {
                    MessageBox.Show(
                        "لا توجد أسعار عملات صالحة.",
                        "تنبيه",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                latestRate = ratesList.Values.Last();

                LoadCurrencies();

                L_RateDate.Text =
                    latestRate.Date.ToString("dd-MM-yyyy");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل الأسعار: " + ex.Message,
                    "خطأ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void LoadCurrencies()
        {
            CB_FromCurrency.Items.Clear();

            CB_ToCurrency.Items.Clear();

            if (latestRate == null || latestRate.Rates == null)
                return;

            CB_FromCurrency.Items.Add("USD");
            CB_ToCurrency.Items.Add("USD");

            foreach (var currency in latestRate.Rates.Keys)
            {
                if (currency == "USD")
                    continue;

                CB_FromCurrency.Items.Add(currency);

                CB_ToCurrency.Items.Add(currency);
            }

            CB_FromCurrency.SelectedItem = "USD";

            if (CB_ToCurrency.Items.Contains("ILS"))
            {
                CB_ToCurrency.SelectedItem = "ILS";
            }
            else
            {
                CB_ToCurrency.SelectedIndex = 0;
            }

            CB_FromCurrency.RightToLeft = RightToLeft.Yes;

            CB_ToCurrency.RightToLeft = RightToLeft.Yes;

            CB_FromCurrency.DropDownStyle = ComboBoxStyle.DropDownList;

            CB_ToCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private bool ConvertCurrency(out string errorMessage)
        {
            errorMessage = "";

            TB_Result.Text = "";

            if (latestRate == null)
            {
                errorMessage = "لا توجد أسعار عملات متاحة.";

                return false;
            }

            if (!decimal.TryParse(
                TB_Amount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount))
            {
                errorMessage = "يرجى إدخال مبلغ صحيح.";

                return false;
            }

            if (CB_FromCurrency.SelectedItem == null ||
                CB_ToCurrency.SelectedItem == null)
            {
                errorMessage = "يرجى اختيار العملتين.";

                return false;
            }

            string fromCurrency =
                CB_FromCurrency.SelectedItem.ToString();

            string toCurrency =
                CB_ToCurrency.SelectedItem.ToString();

            bool success = _conversionService.TryConvert(
                latestRate,
                amount,
                fromCurrency,
                toCurrency,
                out ConversionResult result,
                out errorMessage
            );

            if (!success)
                return false;

            TB_Result.Text =
                result.ConvertedAmount.ToString("N4");

            L_ExchangeRate.Text =
                $"1 {fromCurrency} = " +
                $"{result.ExchangeRate:N4} {toCurrency}";

            L_RateDate.Text =
                latestRate.Date.ToString("dd-MM-yyyy");

            return true;
        }
        private void TB_Amount_TextChanged(object sender, EventArgs e)
        {
            ConvertCurrency(out _);
        }

        private void CB_FromCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertCurrency(out _);
        }

        private void CB_ToCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConvertCurrency(out _);
        }

        private void B_Convert_Click(object sender, EventArgs e)
        {
            if (!ConvertCurrency(out string errorMessage))
            {
                MessageBox.Show(
                    errorMessage,
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
        private void B_Swap_Click(object sender, EventArgs e)
        {
            if (CB_FromCurrency.SelectedItem == null ||
           CB_ToCurrency.SelectedItem == null)
                return;

            string fromCurrency =
                CB_FromCurrency.SelectedItem.ToString();

            string toCurrency =
                CB_ToCurrency.SelectedItem.ToString();

            CB_FromCurrency.SelectedItem = toCurrency;

            CB_ToCurrency.SelectedItem = fromCurrency;

            ConvertCurrency(out _);
        }

        private void B_Favorite_Click(object sender, EventArgs e)
        {
            if (CB_FromCurrency.SelectedItem == null ||
            CB_ToCurrency.SelectedItem == null)
            {
                MessageBox.Show("اختر العملتين أولاً.");

                return;
            }

            string fromCurrency =
                CB_FromCurrency.SelectedItem.ToString();

            string toCurrency =
                CB_ToCurrency.SelectedItem.ToString();

            bool added = FavoritePairsService.Instance.AddPair(
                fromCurrency,
                toCurrency
            );

            if (!added)
            {
                MessageBox.Show(
                    "هذا الزوج موجود مسبقاً أو أن البيانات غير صالحة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            MessageBox.Show(
                "تمت إضافة زوج العملات إلى المفضلة بنجاح.",
                "نجاح",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

    }
}
