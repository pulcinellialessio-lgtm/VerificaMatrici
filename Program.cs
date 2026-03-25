using System.Security.Cryptography.X509Certificates;

namespace VerificaMatrici
{
    internal class Program
    {
        static void verifica(int[,] matrice)
        {
            int[] riga1 = new int[matrice.GetLength(1)];
            int[] riga2 = new int[matrice.GetLength(1)];

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    riga1[j] = matrice[i, j];
                }

            }

            for (int i = 0; i < matrice.GetLength(0); i++)
            {
                for(int j = 0; j < matrice.GetLength(1); j++)
                {
                    riga1[j] = matrice[i, j];
                    Console.Write(matrice[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
        static string trova(int[,] matrice, int r, int c)
        {
            int R = 0;
            string alto = "Alto";
            string stessa = "Stessa";
            string basso = "Basso";

            for(int i = 0; i < matrice.GetLength(0); i++)
            {
                for(int j = 0; j < matrice.GetLength(1); j++)
                {
                    if (matrice[i,j] == 1)
                    {
                        R = j;
                    }
                }
            }

            if (r == R)
            {
                return stessa;
            }
            else if (r > R)
            {
                return alto;
            }
            else
            {
                return basso;
            }
        }
        static string pattern(string[,] matrice, int r)
        {
            string lettera = "";
            string risultato = "";

            for(int i = 0; i < matrice.GetLength(0); i++)
            {
                for (int j = 0; j < matrice.GetLength(1); j++)
                {
                    lettera = matrice[i, j];
   
                    for (int k = j; k < matrice.GetLength(1); k++)
                    {
                        if(lettera == matrice[i, j])
                        {
                            risultato = risultato + i;
                        }
                    }
                }
            }

            return risultato;
        }
        static void Main(string[] args)
        {
            int[,] M = { { 0, 0, 0, 0 }, { 0, 1, 0, 0 }, { 0, 0, 0, 0 }, { 0, 0, 0, 0 } };

            Console.WriteLine("Dimmi la riga");
            int riga = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Dimmi la colonna");
            int colonna = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine(trova(M, riga, colonna));

            string[,] M2 = { { "m", "u", "t", "u", "s" }, { "d", "e", "d", "i", "t" }, { "n", "o", "m", "e", "n" }, { "c", "o", "c", "i", "s" } };
            Console.WriteLine(pattern(M2, riga));
        }
    }
}
