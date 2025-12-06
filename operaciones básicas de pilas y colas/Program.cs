using System;

namespace EstructurasEstaticas
{
    
    // 1. PILA (STACK) - LIFO (El último en entrar es el primero en salir)
   
    class PilaEstatica
    {
        private int[] arreglo;
        private int tope; // Indica la posición del elemento superior
        private int max;  // Tamaño máximo del arreglo

        public PilaEstatica(int tamaño)
        {
            max = tamaño;
            arreglo = new int[max];
            tope = -1; // -1 indica que la pila está vacía
        }

        // Método Push: Agregar elemento
        public void Apilar(int dato)
        {
            if (tope < max - 1)
            {
                tope++;
                arreglo[tope] = dato;
                Console.WriteLine($"Pila: Se agregó {dato}");
            }
            else
            {
                Console.WriteLine("Error: La Pila está llena (Desbordamiento).");
            }
        }

        // Método Pop: Sacar elemento
        public void Desapilar()
        {
            if (tope >= 0)
            {
                int dato = arreglo[tope];
                tope--;
                Console.WriteLine($"Pila: Se eliminó {dato}");
            }
            else
            {
                Console.WriteLine("Error: La Pila está vacía.");
            }
        }

        public void Imprimir()
        {
            Console.Write("Estado de la Pila: ");
            for (int i = 0; i <= tope; i++)
            {
                Console.Write(arreglo[i] + " ");
            }
            Console.WriteLine();
        }
    }

    
    // 2.  COLA (QUEUE) - FIFO (El primero en entrar es el primero en salir)
 
    class ColaEstatica
    {
        private int[] arreglo;
        private int contador; // Cantidad de elementos actuales
        private int max;

        public ColaEstatica(int tamaño)
        {
            max = tamaño;
            arreglo = new int[max];
            contador = 0;
        }

        // Método Enqueue: Agregar al final
        public void Encolar(int dato)
        {
            if (contador < max)
            {
                arreglo[contador] = dato; // Se agrega al final actual
                contador++;
                Console.WriteLine($"Cola: Se agregó {dato}");
            }
            else
            {
                Console.WriteLine("Error: La Cola está llena.");
            }
        }

        // Método Dequeue: Sacar del frente (índice 0) y recorrer los demás
        public void Desencolar()
        {
            if (contador > 0)
            {
                int eliminado = arreglo[0]; // El primero siempre está en 0

                // Desplazamiento (Shift) de los elementos hacia la izquierda
                for (int i = 0; i < contador - 1; i++)
                {
                    arreglo[i] = arreglo[i + 1];
                }

                contador--;
                Console.WriteLine($"Cola: Se eliminó {eliminado}");
            }
            else
            {
                Console.WriteLine("Error: La Cola está vacía.");
            }
        }

        public void Imprimir()
        {
            Console.Write("Estado de la Cola: ");
            for (int i = 0; i < contador; i++)
            {
                Console.Write(arreglo[i] + " ");
            }
            Console.WriteLine();
        }
    }

   
    // PROGRAMA PRINCIPAL
    
    class Program
    {
        static void Main(string[] args)
        {
            // --- PRUEBA DE LA PILA ---
            Console.WriteLine("--- DEMOSTRACIÓN DE PILA (STACK) ---");
            PilaEstatica miPila = new PilaEstatica(3); // Tamaño maximo 3

            miPila.Apilar(10);
            miPila.Apilar(20);
            miPila.Apilar(30);
            miPila.Imprimir();

            miPila.Apilar(40); // Intentar agregar uno extra (Error)

            miPila.Desapilar(); // Saca el 30 (LIFO)
            miPila.Imprimir();

            Console.WriteLine("\n------------------------------------\n");

            // --- PRUEBA DE LA COLA ---
            Console.WriteLine("--- DEMOSTRACIÓN DE COLA (QUEUE) ---");
            ColaEstatica miCola = new ColaEstatica(3); // Tamaño maximo 3

            miCola.Encolar(1);
            miCola.Encolar(2);
            miCola.Encolar(3);
            miCola.Imprimir();

            miCola.Desencolar(); // Saca el 1 (FIFO) y recorre el arreglo
            miCola.Imprimir();

            miCola.Encolar(4); // Ahora hay espacio para el 4
            miCola.Imprimir();

            // Pausa para ver resultados
            Console.ReadKey();
        }
    }
}