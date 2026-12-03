using System.ComponentModel.Design;
using System.Numerics;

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
            Console.Write("Mit welcher Zahl möchten Sie die Matrix füllen: ");
            int zahl = Convert.ToInt32(Console.ReadLine());
            SchreibeZahlInMxNMatrix(matrix03,zahl);

            //Aufgabe 7:
            /* Legen Sie eine weitere Variable mit dem Namen: matrix_2 vom Typ MxNMatrix an
            und füllen Sie die Matrix mit der Zahl 2 und 
            überprüfen Sie Ihr Ergebnis mit der Prozedur ZeigeBestimmteMxNMatrix*/
            //ist gleich wie 06 weil ich 6 schon größe geschriben habe, als es verlangt wurde.
            int[,] matrix04 = new int[10, 10]; 
            Console.Write("Mit welcher Zahl möchten Sie die Matrix füllen: ");
            int zahl2 = Convert.ToInt32(Console.ReadLine());
            SchreibeZahlInMxNMatrix(matrix04,zahl2);


            /*Aufgabe 8:
            Schreiben Sie die Funktion mit dem Namen MxNMatrixBerechnung, welche elementweise die Addition 
            und Subtraktion von zwei Matrizen gestattet Als Argumente soll der Funktion zwei MxN-Matrizen 
            und ein Zeichen übergeben werden. Abhängig davon, ob das Zeichen ein + oder ein Minuszeichen war, 
            wird die Matrizen-Addition- oder Subtraktion durchgeführt. Überprüfen Sie Ihr Ergebnis, 
            indem Sie matrix_1 den Wert 8 und matrix_2 den Wert 2 zuordnen.
            Als Ergebnis der Addition wird eine Ergebnismatrix mit der Zahl 10 in sämtlichen Feldern erwartet;
            bei der Subtraktion sollte das Ergebnis eine mit der Zahl 6 gefüllten Ergebnismatrix sein.*/
            Console.WriteLine("gib '+' wenn du die Matrize Addition und '-' wenn Subtraktion durchführen möchtest");
            string zeichen = Console.ReadLine(); 
            MxNMatrixBerechnung(matrix03, matrix04, zeichen);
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
        static void MxNMatrixBerechnung(int[,] matrix1, int[,] matrix2,string zeichen)
        {
            int[,] summatrix = new int[10, 10];
            if (zeichen == "+")
            {
                for (int i = 0; i < matrix1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix1.GetLength(1); j++)
                    {
                        summatrix[i, j] = matrix1[i, j] + matrix2[i, j];
                    }
                }
                MxNMatrixAusgeben(summatrix);
            }
            else if (zeichen == "-")
            {
                for (int i = 0; i < matrix1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix1.GetLength(1); j++)
                    {
                        summatrix[i, j] = matrix1[i, j] - matrix2[i, j];
                    }
                }
                MxNMatrixAusgeben(summatrix);
            }
            else { Console.WriteLine("Du hast einen falschen Zeichnen eingegeben!!"); }
        }
    }
}
