using System;
using System.Collections.ObjectModel;
using System.Windows;
using Wynagrodzenia;

namespace desktop
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<WpisRejestru> rejestr = new ObservableCollection<WpisRejestru>();

        public MainWindow()
        {
            InitializeComponent();
            dgRejestr.ItemsSource = rejestr;
        }

        private void btnOblicz_Click(object sender, RoutedEventArgs e)
        {
            string tekst = txtBrutto.Text.Replace(".", ",");
            decimal kwota;

            if (decimal.TryParse(tekst, out kwota) == false)
            {
                MessageBox.Show("Błąd: wpisz poprawną liczbę!");
                return;
            }

            if (KalkulatorWynagrodzen.CzyKwotaPoprawna(kwota) == false)
            {
                MessageBox.Show("Błąd: kwota brutto musi być większa od 0!");
                return;
            }

            RodzajUmowy umowa = RodzajUmowy.UmowaOPrace;
            string umowaTekst = "O pracę";
            if (rbZlecenie.IsChecked == true)
            {
                umowa = RodzajUmowy.UmowaZlecenie;
                umowaTekst = "Zlecenie";
            }

            bool ulga = chkUlga.IsChecked == true;

            KalkulatorWynagrodzen k = new KalkulatorWynagrodzen(kwota, umowa, ulga);
            decimal zus = k.ObliczSkladkiZus();
            decimal zdrowotna = k.ObliczSkladkeZdrowotna();
            decimal pit = k.ObliczZaliczkePit();
            decimal netto = k.ObliczNetto();

            txtNetto.Text = "Wynagrodzenie netto: " + netto.ToString("N2") + " PLN";
            txtZus.Text = "Składki ZUS (społeczne): " + zus.ToString("N2") + " PLN";
            txtZdrowotna.Text = "Składka zdrowotna: " + zdrowotna.ToString("N2") + " PLN";
            txtPit.Text = "Zaliczka na podatek PIT: " + pit.ToString("N2") + " PLN";

            WpisRejestru wpis = new WpisRejestru();
            wpis.Data = DateTime.Now.ToString("yyyy-MM-dd");
            wpis.KwotaBrutto = kwota.ToString("N2");
            wpis.Umowa = umowaTekst;
            wpis.Netto = netto.ToString("N2");
            wpis.Ulga = ulga ? "Tak" : "Nie";
            rejestr.Add(wpis);
        }
    }
}