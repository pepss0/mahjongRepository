using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace mahjong
{
    public partial class MainWindow : Window
    {
        private const float TolleranzaPosizione = 0.01f;
        private MahjongTile primaTesseraSelezionata = null;

        public MainWindow()
        {
            InitializeComponent();

            CreaLivelloDiTest();
        }

        public void creaTessera(float x, float y, int z, String immagine) //creazione di una tessera nella grafica
        {
            MahjongTile tessera = new MahjongTile(x, y, z, immagine);

            // 1. Crea e carica la bitmap (come in precedenza)
            BitmapImage bitmap = new BitmapImage(new Uri(immagine, UriKind.Relative));

            // 2. Crea un controllo Image e assegna la bitmap come sorgente
            Image imgControl = new Image()
            {
                Source = bitmap,
                Width = 65,
                Height = 85,
                Tag = tessera
            };

            tessera.ImageUI = imgControl;

            // imgControl.Click += Tessera_Click; //ricordati di questo, è l'eventio fatto al click, senza questo ovviamente non succedera nulla
            imgControl.MouseLeftButtonDown += ImgControl_MouseLeftButtonDown;

            //posizione nella grafica delle tessere nonche bottoni
            Canvas.SetLeft(imgControl, x * 40);
            Canvas.SetTop(imgControl, y * 60);
            Canvas.SetZIndex(imgControl, z);


            TavoloDiGioco.Children.Add(imgControl); //disegna nella grafica le tessere, nonche i bottoni creati
        }

        private void ImgControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Image i = (Image)sender;

            MahjongTile tesseraCliccata = (MahjongTile)i.Tag; //in questo caso grazie al tag noi ci riferiamo esplicitamente a la tessera cliccata del bottone cliccato con le specifiche del tag

            if (isFree(tesseraCliccata) == false)
            {
                return;
            }

            if (primaTesseraSelezionata == null) //se la prima tessera non è ancora stata cliccata
            {
                primaTesseraSelezionata = tesseraCliccata; //prima tessera sara la prima tessera cliccata
                primaTesseraSelezionata.isSelezionata = true;
                primaTesseraSelezionata.ImageUI.Opacity = 0.9;

            }
            else //ALTRIMENTI
            {
                if (tesseraCliccata == primaTesseraSelezionata) //se la prima tessera è stata selezionata e la seconda (tesseraCliccata) è uguale in tutto e pertutto allora sono la stessa tessera, la deseleziono
                {
                    primaTesseraSelezionata.ImageUI.Opacity = 1;
                    tesseraCliccata.ImageUI.Opacity = 1;

                    primaTesseraSelezionata.isSelezionata = false;
                    primaTesseraSelezionata = null;
                    tesseraCliccata.isSelezionata = false;
                    tesseraCliccata = null;
                  

                }
                else //ALTRIMENTI se non sono uguali in tutto e per tutto
                {
                    if (primaTesseraSelezionata.isSameType(tesseraCliccata)) //controllo il tipo, se le due tessere hanno stesso tipo allora le elimino
                    {
                        TavoloDiGioco.Children.Remove(primaTesseraSelezionata.ImageUI); //cancellata del canvas
                        TavoloDiGioco.Children.Remove(tesseraCliccata.ImageUI);
                        primaTesseraSelezionata.isSelezionata = false;
                        primaTesseraSelezionata = null;
                        tesseraCliccata.isSelezionata = false;
                        tesseraCliccata = null;
                    }
                    else //se i tipi non sono uguali allora le deselezioni
                    {
                        primaTesseraSelezionata.ImageUI.Opacity = 1;
                        primaTesseraSelezionata.isSelezionata = false;
                        primaTesseraSelezionata = null;
                        tesseraCliccata.isSelezionata = false;
                        tesseraCliccata = null;
                    }
                }

                if (TavoloDiGioco.Children.Count == 0)
                {

                    MessageBox.Show("HAI VINTO!!");
                }
            }
        }

        public bool isFree(MahjongTile t)
        {
            bool bloccataSinistra = false;
            bool bloccataDestra = false;

            for (int i = 0; i < TavoloDiGioco.Children.Count; i++)
            {
                Image img = (Image)TavoloDiGioco.Children[i];
                MahjongTile altraTessera = (MahjongTile)img.Tag;

                if (altraTessera != t)
                {
                    // Una tessera di un livello superiore copre quella corrente
                    // (anche se il livello immediatamente sopra non e' presente).
                    if (altraTessera.getZ() > t.getZ()
                        && Math.Abs(t.getX() - altraTessera.getX()) <= 0.5f + TolleranzaPosizione
                        && Math.Abs(t.getY() - altraTessera.getY()) <= 0.5f + TolleranzaPosizione)
                    {
                        return false;
                    }

                    // Stesso livello e stessa riga: controlla se e' libera a destra o a sinistra.
                    if (altraTessera.getZ() == t.getZ()
                        && Math.Abs(t.getY() - altraTessera.getY()) <= TolleranzaPosizione)
                    {
                        if (Math.Abs((t.getX() - altraTessera.getX()) - 1f) <= TolleranzaPosizione)
                        {
                            bloccataSinistra = true;
                        }
                        if (Math.Abs((altraTessera.getX() - t.getX()) - 1f) <= TolleranzaPosizione)
                        {
                            bloccataDestra = true;
                        }
                    }
                }
            }

            return !(bloccataSinistra && bloccataDestra);
        }

        private void CreaLivelloDiTest()
        {
            creaTessera(4.5f, 1f, 0, "tessere/1.png");
            creaTessera(5.5f, 1f, 0, "tessere/5.png");
            creaTessera(6.5f, 1f, 0, "tessere/4.png");
            creaTessera(7.5f, 1f, 0, "tessere/3.png");
            creaTessera(8.5f, 1f, 0, "tessere/4.png");
            creaTessera(9.5f, 1f, 0, "tessere/4.png");
            creaTessera(10.5f, 1f, 0, "tessere/5.png");
            creaTessera(11.5f, 1f, 0, "tessere/1.png");
            creaTessera(12.5f, 1f, 0, "tessere/3.png");
            creaTessera(13.5f, 1f, 0, "tessere/1.png");
            creaTessera(4.5f, 2f, 0, "tessere/3.png");
            creaTessera(5.5f, 2f, 0, "tessere/6.png");
            creaTessera(6.5f, 2f, 0, "tessere/5.png");
            creaTessera(7.5f, 2f, 0, "tessere/1.png");
            creaTessera(8.5f, 2f, 0, "tessere/5.png");
            creaTessera(9.5f, 2f, 0, "tessere/2.png");
            creaTessera(10.5f, 2f, 0, "tessere/6.png");
            creaTessera(11.5f, 2f, 0, "tessere/2.png");
            creaTessera(12.5f, 2f, 0, "tessere/7.png");
            creaTessera(13.5f, 2f, 0, "tessere/6.png");
            creaTessera(4.5f, 3f, 0, "tessere/4.png");
            creaTessera(5.5f, 3f, 0, "tessere/7.png");
            creaTessera(6.5f, 3f, 0, "tessere/7.png");
            creaTessera(7.5f, 3f, 0, "tessere/1.png");
            creaTessera(8.5f, 3f, 0, "tessere/4.png");
            creaTessera(9.5f, 3f, 0, "tessere/1.png");
            creaTessera(10.5f, 3f, 0, "tessere/6.png");
            creaTessera(11.5f, 3f, 0, "tessere/6.png");
            creaTessera(12.5f, 3f, 0, "tessere/5.png");
            creaTessera(13.5f, 3f, 0, "tessere/3.png");
            creaTessera(4.5f, 4f, 0, "tessere/7.png");
            creaTessera(5.5f, 4f, 0, "tessere/6.png");
            creaTessera(6.5f, 4f, 0, "tessere/2.png");
            creaTessera(7.5f, 4f, 0, "tessere/7.png");
            creaTessera(8.5f, 4f, 0, "tessere/1.png");
            creaTessera(9.5f, 4f, 0, "tessere/7.png");
            creaTessera(10.5f, 4f, 0, "tessere/2.png");
            creaTessera(11.5f, 4f, 0, "tessere/5.png");
            creaTessera(12.5f, 4f, 0, "tessere/3.png");
            creaTessera(13.5f, 4f, 0, "tessere/4.png");
            creaTessera(4.5f, 5f, 0, "tessere/3.png");
            creaTessera(5.5f, 5f, 0, "tessere/7.png");
            creaTessera(6.5f, 5f, 0, "tessere/1.png");
            creaTessera(7.5f, 5f, 0, "tessere/7.png");
            creaTessera(8.5f, 5f, 0, "tessere/1.png");
            creaTessera(9.5f, 5f, 0, "tessere/2.png");
            creaTessera(10.5f, 5f, 0, "tessere/7.png");
            creaTessera(11.5f, 5f, 0, "tessere/3.png");
            creaTessera(12.5f, 5f, 0, "tessere/5.png");
            creaTessera(13.5f, 5f, 0, "tessere/7.png");

            creaTessera(6f, 1.5f, 1, "tessere/2.png");
            creaTessera(7f, 1.5f, 1, "tessere/4.png");
            creaTessera(8f, 1.5f, 1, "tessere/7.png");
            creaTessera(9f, 1.5f, 1, "tessere/2.png");
            creaTessera(10f, 1.5f, 1, "tessere/7.png");
            creaTessera(11f, 1.5f, 1, "tessere/2.png");
            creaTessera(12f, 1.5f, 1, "tessere/1.png");
            creaTessera(6f, 2.5f, 1, "tessere/3.png");
            creaTessera(7f, 2.5f, 1, "tessere/3.png");
            creaTessera(8f, 2.5f, 1, "tessere/2.png");
            creaTessera(9f, 2.5f, 1, "tessere/4.png");
            creaTessera(10f, 2.5f, 1, "tessere/5.png");
            creaTessera(11f, 2.5f, 1, "tessere/5.png");
            creaTessera(12f, 2.5f, 1, "tessere/1.png");
            creaTessera(6f, 3.5f, 1, "tessere/6.png");
            creaTessera(7f, 3.5f, 1, "tessere/4.png");
            creaTessera(8f, 3.5f, 1, "tessere/2.png");
            creaTessera(9f, 3.5f, 1, "tessere/3.png");
            creaTessera(10f, 3.5f, 1, "tessere/2.png");
            creaTessera(11f, 3.5f, 1, "tessere/6.png");
            creaTessera(12f, 3.5f, 1, "tessere/4.png");
            creaTessera(6f, 4.5f, 1, "tessere/2.png");
            creaTessera(7f, 4.5f, 1, "tessere/6.png");
            creaTessera(8f, 4.5f, 1, "tessere/3.png");
            creaTessera(9f, 4.5f, 1, "tessere/4.png");
            creaTessera(10f, 4.5f, 1, "tessere/6.png");
            creaTessera(11f, 4.5f, 1, "tessere/4.png");
            creaTessera(12f, 4.5f, 1, "tessere/5.png");

            creaTessera(8f, 2.5f, 2, "tessere/6.png");
            creaTessera(9f, 2.5f, 2, "tessere/6.png");
            creaTessera(10f, 2.5f, 2, "tessere/3.png");
            creaTessera(8f, 3.5f, 2, "tessere/1.png");
            creaTessera(9f, 3.5f, 2, "tessere/5.png");
            creaTessera(10f, 3.5f, 2, "tessere/5.png");
        }
        public class MahjongTile
        {
            private float x;
            private float y;
            private int z;
            private string tipo;
            public bool isSelezionata = false;
            public Image ImageUI;

            public MahjongTile(float x, float y, int z, string tipo)
            {
                this.x = x;
                this.y = y;
                this.z = z;
                this.tipo = tipo;
            }

            public string getTipo()
            {
                return this.tipo;
            }
            public float getX()
            {
                return this.x;
            }
            public float getY()
            {
                return this.y;
            }
            public int getZ()
            {
                return this.z;
            }


            public bool isSameType(MahjongTile t)
            {
                if (this.getTipo() != t.getTipo())
                {
                    return false;
                }
                return true;
            }


        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            TavoloDiGioco.Children.Clear();
            primaTesseraSelezionata = null;
            CreaLivelloDiTest();
        }
    }
}