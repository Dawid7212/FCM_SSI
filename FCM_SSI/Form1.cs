using System.Globalization;

namespace FCM_SSI
{
    public partial class Form1 : Form
    {
        public List<Punkt> listaPunktow = new List<Punkt>();
        public int M;   //liczba punktow
        public int m = 3; //liczba grup
        public double fcm_m = 2;
        public int n = 2; //liczba atrybutów
        public Random rand = new Random();
        public int liczbaIteracji = 10;
        public double[,] D;
        public double[,] U;
        public double[,] V;

        public Form1()
        {
            InitializeComponent();
            PobierzDaneZCSV();
            M = listaPunktow.Count();
            U = new double[m, M];
            D = new double[m, M];
            V = new double[m, n];
            FCM();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            

        }
        public void PobierzDaneZCSV()
        {
            foreach (string wiersz in File.ReadLines("spiralka.csv"))
            {
                if (string.IsNullOrWhiteSpace(wiersz))
                    continue;

                string[] wartosci = wiersz.Split(',');
                double x = double.Parse(wartosci[0], CultureInfo.InvariantCulture);
                double y = double.Parse(wartosci[1], CultureInfo.InvariantCulture) * (-1);

                Punkt punkt = new Punkt(x, y);

                listaPunktow.Add(punkt);
            }
        }
        public void FCM()
        {
            for (int i = 0; i< m; i++)
            {
                for (int j = 0; j < M; j++)
                {
                    D[i, j] = LosujLiczbeDouble(0.1, 1.1);
                }
            }

            double wykladnikPotegi = 1.0 / (1.0 - fcm_m);
            for (int s = 0; s < M; s++)
            {
                double mianownik = 0.0;

                for (int k = 0; k < m; k++)
                {
                    mianownik += Math.Pow(D[k, s], wykladnikPotegi);
                }
                for (int j = 0; j < m; j++)
                {
                    double licznik = Math.Pow(D[j, s], wykladnikPotegi);

                    U[j, s] = licznik / mianownik;
                }
            }

            //liczenie srodkow grup
            //n - liczba atrybutow
            //m - liczba grup
            //M - liczba probek
            LiczenieSrodkow();
            //glowna petla
            for (int i = 0; i < liczbaIteracji; i++)
            {
                //obliczanie odległosci miedzy kazda probką a grupą
                for(int j = 0; j<m; j++)
                {
                    Punkt srodekGrupy = new Punkt(V[j, 0], V[j, 1]);
                    for (int s = 0; s < M; s++)
                    {
                        D[j, s] = Math.Pow(Euklides(listaPunktow[s], srodekGrupy), 2);
                        if (D[j, s] < 1e-5)
                        {
                            D[j, s] = 1e-5;
                        }
                    }
                }

                //obliczanie stopnia przynależności próbki do każdej z grup
                for (int s = 0; s < M; s++)
                {
                    double mianownik = 0.0;

                    for (int k = 0; k < m; k++)
                    {
                        mianownik += Math.Pow(D[k, s], wykladnikPotegi);
                    }
                    for (int j = 0; j < m; j++)
                    {
                        double licznik = Math.Pow(D[j, s], wykladnikPotegi);

                        U[j, s] = licznik / mianownik;
                    }
                }

                foreach (double wartosc in U)
                {
                    if (double.IsNaN(wartosc))
                    {
                        MessageBox.Show("U zawiera wartości nieoznaczone (NaN). Program przerwany.");
                        return;
                    }
                }
                LiczenieSrodkow();
            }
        }
        public double LosujLiczbeDouble(double min, double max)
        {
            return min + rand.NextDouble() * (max - min);
        }
        public double Euklides(Punkt a, Punkt b)
        {
            return (Math.Sqrt(Math.Pow(a.x - b.x, 2) + Math.Pow(a.y - b.y, 2)));
        }
        public void LiczenieSrodkow()
        {
            for (int j = 0; j < m; j++)
            {
                for (int i = 0; i < n; i++)
                {
                    double licznik = 0.0;
                    double mianownik = 0.0;
                    for (int s = 0; s < M; s++)
                    {
                        if (i == 0)
                        {
                            licznik += Math.Pow(U[j, s], fcm_m) * listaPunktow[s].x;
                        }
                        else if (i == 1)
                        {
                            licznik += Math.Pow(U[j, s], fcm_m) * listaPunktow[s].y;
                        }
                        mianownik += Math.Pow(U[j, s], fcm_m);
                    }
                    V[j, i] = licznik / mianownik;
                }
            }
        }
    }
}
