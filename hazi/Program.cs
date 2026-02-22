namespace hazi
{
    internal class Program
    {
        static void Diagnosztikai()
        {
            double[,] matrix =
            {
            { 4.1, 7.2, 120 },
            { 4.0, 7.1, 118 },
            { 6.5, 10.0, 200 },
            { 4.2, 7.3, 121 }
        };

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            double[] atlag = new double[cols];

            for (int j = 0; j < cols; j++)
            {
                double sum = 0;
                for (int i = 0; i < rows; i++)
                    sum += matrix[i, j];

                atlag[j] = sum / rows;
            }

            int legeltero = 0;
            double maxElteres = 0;

            for (int i = 0; i < rows; i++)
            {
                double elteres = 0;

                for (int j = 0; j < cols; j++)
                    elteres += Math.Abs(matrix[i, j] - atlag[j]);

                if (elteres > maxElteres)
                {
                    maxElteres = elteres;
                    legeltero = i;
                }
            }

            Console.WriteLine("Leginkább eltérő páciens indexe: " + legeltero);
        }

        static void Uzleti()
        {
            decimal[,] revenue =
{
            { 1000, 2000, 1500 },
            { 3000, 2500, 2000 },
            { 1800, 1700, 1600 }
        };

            int honapok = revenue.GetLength(0);
            int teruletek = revenue.GetLength(1);

            decimal maxHonap = 0;
            int legjobbHonap = 0;

            for (int i = 0; i < honapok; i++)
            {
                decimal osszeg = 0;
                for (int j = 0; j < teruletek; j++)
                    osszeg += revenue[i, j];

                if (osszeg > maxHonap)
                {
                    maxHonap = osszeg;
                    legjobbHonap = i;
                }
            }

            Console.WriteLine("Legjobb hónap indexe: " + legjobbHonap);

            decimal maxTerulet = 0;
            int legjobbTerulet = 0;

            for (int j = 0; j < teruletek; j++)
            {
                decimal osszeg = 0;
                for (int i = 0; i < honapok; i++)
                    osszeg += revenue[i, j];

                if (osszeg > maxTerulet)
                {
                    maxTerulet = osszeg;
                    legjobbTerulet = j;
                }
            }

            Console.WriteLine("Legjobb üzleti terület indexe: " + legjobbTerulet);
        }

        static void Iskolai()
        {
            double[,] grades =
{
            { 4, 5, 3 },
            { 5, 5, 4 },
            { 3, 4, 2 }
        };

            int diakok = grades.GetLength(0);
            int targyak = grades.GetLength(1);

            for (int j = 0; j < targyak; j++)
            {
                double sum = 0;
                for (int i = 0; i < diakok; i++)
                    sum += grades[i, j];

                Console.WriteLine($"Tantárgy {j} átlaga: {sum / diakok}");
            }

            double maxAtlag = 0;
            int legjobbDiak = 0;

            for (int i = 0; i < diakok; i++)
            {
                double sum = 0;
                for (int j = 0; j < targyak; j++)
                    sum += grades[i, j];

                double atlagDiak = sum / targyak;

                if (atlagDiak > maxAtlag)
                {
                    maxAtlag = atlagDiak;
                    legjobbDiak = i;
                }
            }

            Console.WriteLine("Legjobb diák indexe: " + legjobbDiak);
        }

        static void Keszletkezeles()
        {
            int[,] stock =
        {
            { 0, 5, 0 },
            { 2, 3, 1 },
            { 0, 0, 7 }
        };

            int termekek = stock.GetLength(0);
            int raktarak = stock.GetLength(1);

            int legtobbHelyen = 0;
            int maxDb = 0;

            for (int i = 0; i < termekek; i++)
            {
                int db = 0;

                for (int j = 0; j < raktarak; j++)
                    if (stock[i, j] > 0)
                        db++;

                if (db > maxDb)
                {
                    maxDb = db;
                    legtobbHelyen = i;
                }
            }

            Console.WriteLine("A legtöbb raktárban lévő termék indexe: " + legtobbHelyen);
        }




        static void Main(string[] args)
        {
            Diagnosztikai();
            Uzleti();
            Iskolai();
            Keszletkezeles();
        }
    }
}

