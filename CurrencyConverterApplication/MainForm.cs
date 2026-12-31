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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            HomePage home = new HomePage();
            home.Show();
        }

        public void LoadPage(UserControl page)
        {
            ContentPanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            ContentPanel.Controls.Add(page);
        }

        private void B_Home_Click(object sender, EventArgs e)
        {
            LoadPage(new HomePage());
        }

        private void B_CurrencyRates_Click(object sender, EventArgs e)
        {
            LoadPage(new CurrencyRatesPage());
        }

        private void B_CurrencyConverter_Click(object sender, EventArgs e)
        {
            LoadPage(new CurrencyConverterPage());
        }

        private void B_Favorites_Click(object sender, EventArgs e)
        {
            LoadPage(new FavoritesPage());
        }

        public void OpenConverter(string fromCurrency, string toCurrency)
        {
            CurrencyConverterPage converter =
                new CurrencyConverterPage();

            LoadPage(converter);

            converter.SetCurrencyPair(
                fromCurrency,
                toCurrency
            );
        }
        private void B_Logout_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Close();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadPage(new HomePage());
        }
    }
}
