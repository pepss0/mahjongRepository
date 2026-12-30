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
<<<<<<< HEAD

            CreaLivelloDiTest();
=======
            creaLivello();
>>>>>>> 6190b7030795a9149883984970a98067e6a08889
        }

        public void creaTessera(float x, float y, int z, String immagine) //creazione di una tessera nella grafica
        {
            MahjongTile tessera = new MahjongTile(x, y, z, immagine);

            BitmapImage bitmap = new BitmapImage(new Uri(immagine, UriKind.Relative));

            // Controllo Image (come prima)
            Image imgControl = new Image()
            {
                Source = bitmap,
                Width = 65,
                Height = 90,
                Tag = tessera
            };

            tessera.ImageUI = imgControl;

            imgControl.MouseLeftButtonDown += ImgControl_MouseLeftButtonDown;

            // Posizione nella grafica (offset per centrare il layout nel tavolo)
            Canvas.SetLeft(imgControl, 200 + x * 40);
            Canvas.SetTop(imgControl, 70 + y * 60);
            Canvas.SetZIndex(imgControl, z);

            TavoloDiGioco.Children.Add(imgControl);
        }

        private void ImgControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Image i = (Image)sender;

            MahjongTile tesseraCliccata = (MahjongTile)i.Tag; // tessera cliccata (presa dal Tag)

            if (isFree(tesseraCliccata) == false)
            {
                return;
            }

            if (primaTesseraSelezionata == null) //se la prima tessera non è ancora stata cliccata
            {
                primaTesseraSelezionata = tesseraCliccata; //prima tessera sara la prima tessera cliccata
                primaTesseraSelezionata.isSelezionata = true;
                primaTesseraSelezionata.ImageUI.Opacity = 0.6;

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

        public bool isFree(MahjongTile t, List<MahjongTile> lista = null)
        {
            bool bloccataSinistra = false;
            bool bloccataDestra = false;

            // Se lista è null uso le tessere sul canvas, altrimenti uso la lista (serve per creare il livello)
            int count = (lista != null) ? lista.Count : TavoloDiGioco.Children.Count;

            for (int i = 0; i < count; i++)
            {
<<<<<<< HEAD
                Image img = (Image)TavoloDiGioco.Children[i];
                MahjongTile altraTessera = (MahjongTile)img.Tag;
=======
                MahjongTile altraTessera;

                if (lista != null)
                {
                    altraTessera = lista[i];
                }
                else
                {
                    if (!(TavoloDiGioco.Children[i] is Image)) continue;
                    Image I = (Image)TavoloDiGioco.Children[i];
                    altraTessera = (MahjongTile)I.Tag;
                }
>>>>>>> 6190b7030795a9149883984970a98067e6a08889

                if (altraTessera != t)
                {
                    // Una tessera di un livello superiore copre quella corrente
                    // (anche se il livello immediatamente sopra non e' presente).
                    if (altraTessera.getZ() > t.getZ()
                        && Math.Abs(t.getX() - altraTessera.getX()) <= 0.5f + TolleranzaPosizione
                        && Math.Abs(t.getY() - altraTessera.getY()) <= 0.5f + TolleranzaPosizione)
                    {
<<<<<<< HEAD
                        return false;
                    }

                    // Stesso livello e stessa riga: controlla se e' libera a destra o a sinistra.
                    if (altraTessera.getZ() == t.getZ()
                        && Math.Abs(t.getY() - altraTessera.getY()) <= TolleranzaPosizione)
                    {
                        if (Math.Abs((t.getX() - altraTessera.getX()) - 1f) <= TolleranzaPosizione)
=======
                        if (t.getX() + 1 == altraTessera.getX())
                        {
                            bloccataDestra = true;
                        }
                        if (t.getX() - 1 == altraTessera.getX())
>>>>>>> 6190b7030795a9149883984970a98067e6a08889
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

<<<<<<< HEAD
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
=======
        private readonly Random _rng = new Random();

>>>>>>> 6190b7030795a9149883984970a98067e6a08889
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

            public void setTipo(string tipo)
            {
                this.tipo = tipo;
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

        public void creaLivello()
        {
            TavoloDiGioco.Children.Clear();
            primaTesseraSelezionata = null;

            // Provo più volte: la generazione è casuale e deve essere risolvibile
            for (int tentativo = 0; tentativo < 300; tentativo++)
            {
                if (ProvaACreareLivello())
                {
                    return;
                }
            }

            // Fallback sicuro (layout semplice): se qualcosa va storto non lascio il tavolo vuoto
            CreaLivelloSemplice();
        }

        private bool ProvaACreareLivello()
        {
            // 1) Scelgo una forma (layout) a caso ad ogni restart/avvio
            List<MahjongTile> posizioni = CreaLayoutCasuale();

            // 2) Creo il mazzo: coppie di tipi casuali (10 immagini disponibili)
            string[] tipi = new string[]
            {
                "tessere/1.png", "tessere/2.png", "tessere/3.png", "tessere/4.png", "tessere/5.png",
                "tessere/6.png", "tessere/7.png", "tessere/8.png", "tessere/9.png", "tessere/10.png"
            };

            List<string> mazzo = new List<string>();
            int numeroCoppie = posizioni.Count / 2;
            for (int i = 0; i < numeroCoppie; i++)
            {
                string tipoCasuale = tipi[_rng.Next(tipi.Length)];
                mazzo.Add(tipoCasuale);
                mazzo.Add(tipoCasuale); // coppia
            }

            // 3) Assegno i tipi in modo RISOLUBILE:
            // prendo 2 tessere libere tra quelle rimaste, assegno la stessa coppia, poi le tolgo.
            // Così il livello è sicuramente risolvibile.
            List<MahjongTile> rimaste = new List<MahjongTile>(posizioni);

            while (rimaste.Count > 0)
            {
                List<MahjongTile> libere = GetTessereLibere(rimaste);

                // Se mi blocco, questo tentativo non va bene
                if (libere.Count < 2)
                {
                    return false;
                }

                // scelgo due tessere libere a caso (diverse)
                int a = _rng.Next(libere.Count);
                int b = _rng.Next(libere.Count);
                while (b == a)
                {
                    b = _rng.Next(libere.Count);
                }

                MahjongTile t1 = libere[a];
                MahjongTile t2 = libere[b];

                // assegno la prossima coppia del mazzo
                string tipo = mazzo[0];
                mazzo.RemoveAt(0);
                mazzo.RemoveAt(0);

                t1.setTipo(tipo);
                t2.setTipo(tipo);

                // tolgo le due tessere dalle rimaste (come se le avessi rimosse dal gioco)
                rimaste.Remove(t1);
                rimaste.Remove(t2);
            }

            // 4) Disegno le tessere sul canvas
            for (int i = 0; i < posizioni.Count; i++)
            {
                MahjongTile t = posizioni[i];
                creaTessera(t.getX(), t.getY(), t.getZ(), t.getTipo());
            }

            return true;
        }

        // Livello di sicurezza: 1 solo strato, semplice e risolvibile
        private void CreaLivelloSemplice()
        {
            List<MahjongTile> posizioni = new List<MahjongTile>();

            // 8x4 = 32 tessere (16 coppie), tutte sullo stesso strato
            for (int riga = 0; riga < 4; riga++)
            {
                for (int col = 0; col < 8; col++)
                {
                    posizioni.Add(new MahjongTile(col + 1, riga + 1, 0, ""));
                }
            }

            string[] tipi = new string[]
            {
                "tessere/1.png", "tessere/2.png", "tessere/3.png", "tessere/4.png", "tessere/5.png",
                "tessere/6.png", "tessere/7.png", "tessere/8.png", "tessere/9.png", "tessere/10.png"
            };

            List<string> mazzo = new List<string>();
            for (int i = 0; i < posizioni.Count / 2; i++)
            {
                string tipoCasuale = tipi[_rng.Next(tipi.Length)];
                mazzo.Add(tipoCasuale);
                mazzo.Add(tipoCasuale);
            }

            // Assegno usando lo stesso metodo risolvibile (reverse deal)
            List<MahjongTile> rimaste = new List<MahjongTile>(posizioni);
            while (rimaste.Count > 0)
            {
                List<MahjongTile> libere = GetTessereLibere(rimaste);
                if (libere.Count < 2)
                {
                    // Se proprio fallisce, svuoto e riprovo in modo semplice
                    TavoloDiGioco.Children.Clear();
                    CreaLivelloSemplice();
                    return;
                }

                int a = _rng.Next(libere.Count);
                int b = _rng.Next(libere.Count);
                while (b == a) b = _rng.Next(libere.Count);

                MahjongTile t1 = libere[a];
                MahjongTile t2 = libere[b];
                string tipo = mazzo[0];
                mazzo.RemoveAt(0);
                mazzo.RemoveAt(0);
                t1.setTipo(tipo);
                t2.setTipo(tipo);
                rimaste.Remove(t1);
                rimaste.Remove(t2);
            }

            for (int i = 0; i < posizioni.Count; i++)
            {
                MahjongTile t = posizioni[i];
                creaTessera(t.getX(), t.getY(), t.getZ(), t.getTipo());
            }
        }

        // Crea un layout casuale (forme diverse)
        private List<MahjongTile> CreaLayoutCasuale()
        {
            int scelta = _rng.Next(3); // 0, 1, 2

            if (scelta == 0) return LayoutPiramide();
            if (scelta == 1) return LayoutMuro();
            return LayoutScala();
        }

        // FORMA 1: piramide (3 strati) - 40 tessere
        private List<MahjongTile> LayoutPiramide()
        {
            List<MahjongTile> lista = new List<MahjongTile>();

            // Strato 0: 6x4 = 24
            for (int riga = 0; riga < 4; riga++)
            {
                for (int col = 0; col < 6; col++)
                {
                    lista.Add(new MahjongTile(col + 2, riga + 1, 0, ""));
                }
            }

            // Strato 1: 4x3 = 12
            for (int riga = 0; riga < 3; riga++)
            {
                for (int col = 0; col < 4; col++)
                {
                    lista.Add(new MahjongTile(col + 3f, riga + 1.5f, 1, ""));
                }
            }

            // Strato 2: 2x2 = 4
            for (int riga = 0; riga < 2; riga++)
            {
                for (int col = 0; col < 2; col++)
                {
                    lista.Add(new MahjongTile(col + 4f, riga + 2f, 2, ""));
                }
            }

            return lista; // totale 40
        }

        // FORMA 2: muro a 2 strati - 40 tessere
        private List<MahjongTile> LayoutMuro()
        {
            List<MahjongTile> lista = new List<MahjongTile>();

            // Strato 0: 8x4 = 32
            for (int riga = 0; riga < 4; riga++)
            {
                for (int col = 0; col < 8; col++)
                {
                    lista.Add(new MahjongTile(col + 1, riga + 1, 0, ""));
                }
            }

            // Strato 1: 4x2 = 8 (sopra al centro, sfalsato di 0.5)
            for (int riga = 0; riga < 2; riga++)
            {
                for (int col = 0; col < 4; col++)
                {
                    lista.Add(new MahjongTile(col + 3.5f, riga + 1.5f, 1, ""));
                }
            }

            return lista; // totale 40
        }

        // FORMA 3: scala a 3 strati - 40 tessere
        private List<MahjongTile> LayoutScala()
        {
            List<MahjongTile> lista = new List<MahjongTile>();

            // Strato 0: 8x3 = 24
            for (int riga = 0; riga < 3; riga++)
            {
                for (int col = 0; col < 8; col++)
                {
                    lista.Add(new MahjongTile(col + 1, riga + 1, 0, ""));
                }
            }

            // Strato 1: 6x2 = 12
            for (int riga = 0; riga < 2; riga++)
            {
                for (int col = 0; col < 6; col++)
                {
                    lista.Add(new MahjongTile(col + 2f, riga + 1.5f, 1, ""));
                }
            }

            // Strato 2: 4x1 = 4
            for (int col = 0; col < 4; col++)
            {
                lista.Add(new MahjongTile(col + 3f, 2f, 2, ""));
            }

            return lista; // totale 40
        }

        // Ritorna la lista delle tessere libere tra quelle rimaste (usa isFree)
        private List<MahjongTile> GetTessereLibere(List<MahjongTile> posizioni)
        {
            List<MahjongTile> libere = new List<MahjongTile>();

            for (int i = 0; i < posizioni.Count; i++)
            {
                if (isFree(posizioni[i], posizioni))
                {
                    libere.Add(posizioni[i]);
                }
            }

            return libere;
        }

        private void RestartButton_Click(object sender, RoutedEventArgs e)
        {
            creaLivello();
        }
    }
}