namespace Matrix_Aufgaben
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ////Aufgabe 1:
            //ZeigeZahlenQuadrat();

            ////Aufgabe 2:
            //Console.WriteLine("Wie viel mal sollen die Matrix angezeigt werden?");
            //int Anzahl = Convert.ToInt32(Console.ReadLine());
            //ZeigeXMalZahlenQuadrat(Anzahl);

            ////Aufgabe 3:
            //int[,] matrix01 = new int[10, 10];
            //MxNMatrixInitialisieren(matrix01);

            ////Aufgabe 4:
            //int[,] matrix02 = new int[10, 10]; 
            //NxMNatrixMIt10Multiplizieren(matrix02);

            //Aufgabe 6:
            int[,] matrix03 = new int[10, 10]; 
            Console.WriteLine("Mit welcher Zahl möchten Sie die Matrix füllen?");
            int zahl = Convert.ToInt32(Console.ReadLine());
            SchreibeZahlInMxNMatrix(matrix03,zahl);

            //Aufgabe 7:
        }
        static void ZeigeZahlenQuadrat()
        {
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    if (i == 0)
                    {
                        Console.Write(i);
                    }
                    else if (i == 1)
                    {
                        Console.Write(i);
                    }
                    else if (i == 2)
                    {
                        Console.Write(i);
                    }
                    else if (i == 3)
                    {
                        Console.Write(i);
                    }
                    else if (i == 4)
                    {
                        Console.Write(i);
                    }
                    else if (i == 5)
                    {
                        Console.Write(i);
                    }
                    else if (i == 6)
                    {
                        Console.Write(i);
                    }
                    else if (i == 7)
                    {
                        Console.Write(i);
                    }
                    else if (i == 8)
                    {
                        Console.Write(i);
                    }
                    else if (i == 9)
                    {
                        Console.Write(i);
                    }
                }
                Console.WriteLine();
            }
        }
        static void ZeigeXMalZahlenQuadrat(int zahl)
        {
            for (int z = 0; z < zahl; z++)
            {
                ZeigeZahlenQuadrat();
                Console.WriteLine();
            }
        }
        static void MxNMatrixInitialisieren(int[,] matrixarray)
        {
            for (int i = 0; i < matrixarray.GetLength(0); i++)
            {
                for (int j = 0; j < matrixarray.GetLength(1); j++)
                {
                    matrixarray[i, j] = i;
                }
            }
            MxNMatrixAusgeben(matrixarray);
        }
        static void MxNMatrixAusgeben(int[,] matrixarray)
        {
            for (int i = 0; i < matrixarray.GetLength(0); i++)
            {
                for (int j = 0; j < matrixarray.GetLength(1); j++)
                {
                    Console.Write(matrixarray[i, j]);
                }
                Console.WriteLine();
            }

        }
        static void NxMNatrixMIt10Multiplizieren(int[,] matrixarray)
        {
            for (int i = 0; i < matrixarray.GetLength(0); i++)
            {
                for (int j = 0; j < matrixarray.GetLength(1); j++)
                {
                    matrixarray[i, j] = i * 10;
                }
            }
            MxNMatrixAusgeben(matrixarray);
        }
        static void SchreibeZahlInMxNMatrix(int[,] matrix, int zahl)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = zahl;
                }
            }
            ZeigeBestimmteMxNMatrix(matrix);
        }
        static void ZeigeBestimmteMxNMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j]);
                }
                Console.WriteLine();
            }
        }
    }
}
