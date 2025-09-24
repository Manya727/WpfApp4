using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pizza
{

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btn_rendeles_Click(object sender, RoutedEventArgs e)
        {
            string teszta = "";

            if (lb_vekony.IsSelected == true)
            {
                teszta = "Vékony";
            }
            else if (lb_normal.IsSelected == true)
            {
                teszta = "Normál";
            }
            else if (lb_vastag.IsSelected == true)
            {
                teszta = "Vastag";
            }
            else
            {
                teszta = "Nem választotta ki a tészta vastagságát";
            }

            string meret = "";

            if (cb_kicsi.IsSelected == true)
            {
                meret = "Kicsi";
            }
            else if (cb_kozepes.IsSelected == true)
            {
                meret = "Közepes";
            }
            else if (cb_nagy.IsSelected == true)
            {
                meret = "Nagy";
            }
            else if (cb_extranagy.IsSelected == true)
            {
                meret = "extra nagy";
            }
            else
            {
                meret = "Nem választott ki méretét";
            }

            string feltet = "";

            if (chb_sajt.IsChecked == true)
            {
                feltet += "sajt ";
            }
            if (chb_sonka.IsChecked == true)
            {
                feltet += "sonka ";
            }
            if (chb_halapenjo.IsChecked == true)
            {
                feltet += "halapenjo ";
            }
            if (chb_kukorica.IsChecked == true)
            {
                feltet += "kukorica ";
            }
            if (chb_gomba.IsChecked == true)
            {
                feltet += "gomba ";
            }
            if (string.IsNullOrWhiteSpace(feltet))
            {
                feltet = "Nem válaszott feltétet!";
            }

            string atvetel = "";

            if (rb_szemelyes.IsChecked == true)
            {
                atvetel = "Személyes átvétel";
            }
            else if (rb_kisszalitas.IsChecked == true)
            {
                atvetel = "Házhoz szállítás";
            }
            else
            {
                atvetel = "Nem választotta ki az átvétel módját";
            }


            txt_Eredmeny.Text = $"Tészta vastagsága: {teszta}\n A pizza mérete: {meret}\nFeltétek: {feltet}\nÁtvétel módja: {atvetel}";
        }
    }
}