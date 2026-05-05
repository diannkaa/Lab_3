using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Laba_3
{
    public partial class Form1 : Form
    {
        List<Exhibit> exhibits = new List<Exhibit>();
        List<Artist> artists = new List<Artist>();
        List<Exhibition> exhibitions = new List<Exhibition>();
        List<Sale> sales = new List<Sale>();
        public Form1()
        {
            InitializeComponent();
            dataGridViewExhibits.AutoGenerateColumns = false;
            dataGridViewArtists.AutoGenerateColumns = false;
            dataGridViewExhibitions.AutoGenerateColumns = false;
            dataGridViewSales.AutoGenerateColumns = false;
        }
        void RefreshExhibits()
        {
            dataGridViewExhibits.DataSource = null;
            dataGridViewExhibits.DataSource = exhibits;
            comboBoxExhibitSale.DataSource = null;
            comboBoxExhibitSale.DataSource = exhibits;
            comboBoxExhibitSale.SelectedIndex = 0;
            comboBoxExhibitSale.DisplayMember = "Name";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (textBoxName.Text == "" || comboBoxArtist.Text == "")
            {
                MessageBox.Show("Заповніть обов’язкові поля");
                return;
            }

            Exhibit ex = new Exhibit(textBoxName.Text, (Artist)comboBoxArtist.SelectedItem, (int)numericUpDownYear.Value, textBoxTechnique.Text, numericUpDownPrice.Value, comboBoxStatus.Text, (Exhibition)comboBoxExhibition.SelectedItem);

            exhibits.Add(ex);
            RefreshExhibits();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewExhibits.CurrentRow == null)
                return;

            int i = dataGridViewExhibits.CurrentRow.Index;
            exhibits.RemoveAt(i);
            RefreshExhibits();
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewExhibits.CurrentRow == null) return;

            int i = dataGridViewExhibits.CurrentRow.Index;

            exhibits[i].Name = textBoxName.Text;
            exhibits[i].Artist = (Artist)comboBoxArtist.SelectedItem;
            exhibits[i].Year = (int)numericUpDownYear.Value;
            exhibits[i].Technique = textBoxTechnique.Text;
            exhibits[i].Price = numericUpDownPrice.Value;
            exhibits[i].Status = comboBoxStatus.Text;
            exhibits[i].Exhibition = (Exhibition)comboBoxExhibition.SelectedItem;

            RefreshExhibits();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBoxName.Clear();
            comboBoxArtist.SelectedIndex = -1;
            numericUpDownYear.Value = numericUpDownYear.Minimum;
            textBoxTechnique.Clear();
            numericUpDownPrice.Value = numericUpDownPrice.Minimum;
            comboBoxStatus.SelectedIndex = -1;
            comboBoxExhibition.SelectedIndex = -1;
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            string s = textBoxSearchExhibit.Text.ToLower();

            List<Exhibit> result = new List<Exhibit>();

            for (int i = 0; i < exhibits.Count; i++)
            {
                Exhibit x = exhibits[i];

                if (x.Name.ToLower().Contains(s) || x.ArtistName.ToLower().Contains(s) || x.Technique.ToLower().Contains(s))
                    result.Add(x);
            }

            dataGridViewExhibits.DataSource = null;
            dataGridViewExhibits.DataSource = result;
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            RefreshExhibits();
        }
        void RefreshArtists()
        {
            dataGridViewArtists.DataSource = null;
            dataGridViewArtists.DataSource = artists;
            comboBoxArtist.DataSource = null;
            comboBoxArtist.DataSource = artists;
            comboBoxArtist.SelectedIndex = 0;
            comboBoxArtist.DisplayMember = "Name";
        }
        private void buttonAddArtist_Click(object sender, EventArgs e)
        {
            if (textBoxArtistName.Text == "")
            {
                MessageBox.Show("Введіть ім'я художника");
                return;
            }

            Artist a = new Artist(textBoxArtistName.Text, textBoxCountry.Text);
            artists.Add(a);
            RefreshArtists();
        }

        private void buttonDeleteArtist_Click(object sender, EventArgs e)
        {
            if (dataGridViewArtists.CurrentRow == null) return;

            int i = dataGridViewArtists.CurrentRow.Index;

            artists.RemoveAt(i);
            RefreshArtists();
        }

        private void buttonClearArtist_Click(object sender, EventArgs e)
        {
            textBoxArtistName.Clear();
            textBoxCountry.Clear();
        }

        private void buttonEditArtist_Click(object sender, EventArgs e)
        {
            if (dataGridViewArtists.CurrentRow == null) return;

            int i = dataGridViewArtists.CurrentRow.Index;

            artists[i].Name = textBoxArtistName.Text;
            artists[i].Country = textBoxCountry.Text;

            RefreshArtists();
        }

        private void buttonSearchArtist_Click(object sender, EventArgs e)
        {
            string s = textBoxSearchArtist.Text.ToLower();

            List<Artist> result = new List<Artist>();

            for (int i = 0; i < artists.Count; i++)
            {
                Artist x = artists[i];

                if (x.Name.ToLower().Contains(s) || x.Country.ToLower().Contains(s))
                    result.Add(x);
            }

            dataGridViewArtists.DataSource = null;
            dataGridViewArtists.DataSource = result;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RefreshArtists();
        }
        void RefreshExhibitions()
        {
            dataGridViewExhibitions.DataSource = null;
            dataGridViewExhibitions.DataSource = exhibitions;
            comboBoxExhibition.DataSource = null;
            comboBoxExhibition.DataSource = exhibitions;
            comboBoxExhibition.DisplayMember = "Title";
        }
        private void buttonAddExhibition_Click(object sender, EventArgs e)
        {
            if (textBoxTitle.Text == "")
            {
                MessageBox.Show("Введіть назву виставки");
                return;
            }

            if (dateTimePickerEnd.Value < dateTimePickerStart.Value)
            {
                MessageBox.Show("Дата завершення не може бути раніше початку");
                return;
            }

            Exhibition ex = new Exhibition(textBoxTitle.Text, dateTimePickerStart.Value, dateTimePickerEnd.Value);

            exhibitions.Add(ex);

            RefreshExhibitions();
        }

        private void buttonDeleteExhibition_Click(object sender, EventArgs e)
        {
            if (dataGridViewExhibitions.CurrentRow == null) return;

            int i = dataGridViewExhibitions.CurrentRow.Index;

            exhibitions.RemoveAt(i);

            RefreshExhibitions();
        }

        private void EditExhibition_Click(object sender, EventArgs e)
        {
            if (dataGridViewExhibitions.CurrentRow == null) return;

            int i = dataGridViewExhibitions.CurrentRow.Index;

            exhibitions[i].Title = textBoxTitle.Text;
            exhibitions[i].StartDate = dateTimePickerStart.Value;
            exhibitions[i].EndDate = dateTimePickerEnd.Value;

            RefreshExhibitions();
        }

        private void buttonClearExhibition_Click(object sender, EventArgs e)
        {
            textBoxTitle.Clear();
            dateTimePickerStart.Value = DateTime.Now;
            dateTimePickerEnd.Value = DateTime.Now;
        }

        private void buttonSearchExhibition_Click(object sender, EventArgs e)
        {
            string s = textBoxSearchExhibition.Text.ToLower();

            List<Exhibition> result = new List<Exhibition>();

            for (int i = 0; i < exhibitions.Count; i++)
            {
                Exhibition x = exhibitions[i];

                if (x.Title.ToLower().Contains(s))

                    result.Add(x);
            }

            dataGridViewExhibitions.DataSource = null;
            dataGridViewExhibitions.DataSource = result;
        }

        private void buttonResetExhibition_Click(object sender, EventArgs e)
        {
            RefreshExhibitions();
        }
        void RefreshSales()
        {
            dataGridViewSales.DataSource = null;
            dataGridViewSales.DataSource = sales;
        }
        private void buttonSell_Click(object sender, EventArgs e)
        {
            if (comboBoxExhibitSale.Text == "")
            {
                MessageBox.Show("Оберіть експонат");
                return;
            }

            if (textBoxBuyer.Text == "")
            {
                MessageBox.Show("Введіть покупця");
                return;
            }

            if (numericUpDownSalePrice.Value <= 0)
            {
                MessageBox.Show("Ціна має бути більше 0");
                return;
            }

            Sale s = new Sale((Exhibit)comboBoxExhibitSale.SelectedItem, textBoxBuyer.Text, dateTimePickerSale.Value, numericUpDownSalePrice.Value);
            sales.Add(s);
            RefreshSales();
            UpdateReport();
            MessageBox.Show("Продаж виконано");
        }
        private void buttonDeleteSale_Click(object sender, EventArgs e)
        {
            if (dataGridViewSales.CurrentRow == null)
                return;

            int i = dataGridViewSales.CurrentRow.Index;

            sales.RemoveAt(i);
            RefreshSales();
            UpdateReport();
        }

        private void buttonEditSale_Click(object sender, EventArgs e)
        {
            if (dataGridViewSales.CurrentRow == null)
                return;

            int i = dataGridViewSales.CurrentRow.Index;

            sales[i].Exhibit = (Exhibit)comboBoxExhibitSale.SelectedItem;
            sales[i].Buyer = textBoxBuyer.Text;
            sales[i].Date = dateTimePickerSale.Value;
            sales[i].SalePrice = numericUpDownSalePrice.Value;

            RefreshSales();
            UpdateReport();
        }

        private void buttonClearSale_Click(object sender, EventArgs e)
        {
            comboBoxExhibitSale.SelectedIndex = -1;
            textBoxBuyer.Clear();
            numericUpDownSalePrice.Value = 0;
        }

        private void buttonSearchSale_Click(object sender, EventArgs e)
        {
            string s = textBoxSearchSale.Text.ToLower();

            List<Sale> result = new List<Sale>();

            for (int i = 0; i < sales.Count; i++)
            {
                Sale x = sales[i];

                if (x.Exhibit.Name.ToLower().Contains(s) || x.Buyer.ToLower().Contains(s))
                    result.Add(x);
            }

            dataGridViewSales.DataSource = null;
            dataGridViewSales.DataSource = result;
        }

        private void buttonResetSale_Click(object sender, EventArgs e)
        {
            RefreshSales();
        }

        void UpdateReport()
        {
            labelTotalExhibits.Text = exhibits.Count.ToString();

            decimal income = 0;
            for (int i = 0; i < sales.Count; i++)
                income += sales[i].SalePrice;

            labelIncome.Text = income.ToString();

            string topArtist = "";
            int max = 0;

            for (int i = 0; i < artists.Count; i++)
            {
                int count = 0; for (int j = 0; j < exhibits.Count; j++)
                {
                    if (exhibits[j].ArtistName == artists[i].Name)
                        count++;
                }

                if (count > max)
                {
                    max = count;
                    topArtist = artists[i].Name;
                }
            }

            labelBestArtist.Text = topArtist.ToString();
        }

        private void buttonSearchReport_Click(object sender, EventArgs e)
        {
            string s = textBoxSearchReport.Text.ToLower();

            List<Sale> result = new List<Sale>();

            for (int i = 0; i < sales.Count; i++)
            {
                Sale x = sales[i];

                if (x.Exhibit.Name.ToLower().Contains(s) || x.Buyer.ToLower().Contains(s))
                    result.Add(x);

            }
        }

        private void button1UpdateReport_Click(object sender, EventArgs e)
        {
            UpdateReport();
        }
    }
}
