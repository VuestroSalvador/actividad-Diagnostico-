using System.ComponentModel.Design;

internal class Program
{
    private static void Main(string[] args)
    {
        int promedio;
        int n2arriba, n2abajo, n2derecha, n2izquierda;
        int n = 0;
        int filas = 3;
        int columnas = 8;
        int[,] Estrellas = new int[filas, columnas];
        for (int contadorfilas = 0; contadorfilas < 3; contadorfilas++)
        {
            n = 0;
            for (int contadorcolumnas = 0; contadorcolumnas < 8; contadorcolumnas++)
            {
                n = 0;
                Console.WriteLine("Ingrese el numero de la fila: " + (contadorfilas+1) + " y numero de columna: " + (contadorcolumnas+1));
                n = Convert.ToInt32(Console.ReadLine());
                Estrellas[contadorfilas, contadorcolumnas] = n;
            }
        }
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                Console.Write(Estrellas[i, j] + "|");
            }
            Console.WriteLine();
        }

        string[,] Estrellasimprimidas = new string [filas, columnas];
        int n2 = 0;
        for (int contadorfilas2 = 0; contadorfilas2 < 3; contadorfilas2++)
        {
            n2 = 0;
            for (int contadorcolumnas2 = 0; contadorcolumnas2 < 8; contadorcolumnas2++)
            {
                n2 = 0;
                n2arriba = 0;
                n2abajo=0; 
                n2derecha=0; 
                n2izquierda=0;
                n2 = Estrellas[contadorfilas2, contadorcolumnas2];
                if(contadorfilas2-1 >= 0){
                    n2arriba = Estrellas[contadorfilas2 - 1, contadorcolumnas2];  
                }
                if(contadorfilas2+1 <= 2){
                    n2abajo = Estrellas[contadorfilas2 + 1, contadorcolumnas2];
                }

                if (contadorcolumnas2 -1 >=0 )
                {
                  n2izquierda = Estrellas[contadorfilas2, contadorcolumnas2 - 1];
                }

                if (contadorcolumnas2 + 1 <= 2)
                {
                    n2derecha = Estrellas[contadorfilas2, contadorcolumnas2 + 1];
                }

                promedio = (n2 + n2arriba + n2abajo + n2derecha + n2izquierda) / 5;
                if (promedio > 10)
                {
                    string ubicacion = "*";
                    Estrellasimprimidas[contadorfilas2, contadorcolumnas2]=ubicacion;
                    
                }
                ;

            }
        }
        for (int filasimprimidas = 0; filasimprimidas < 3; filasimprimidas++)
        {
            for (int columnasimprimidas = 0; columnasimprimidas < 8; columnasimprimidas++)
            {
                Console.Write(Estrellasimprimidas[filasimprimidas, columnasimprimidas] + "|");
            }
            Console.WriteLine();
        }

    }
}