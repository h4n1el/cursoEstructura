namespace prueba
{
    class Program
    {
        static void Main(string[] args)
        {
            bool continuar = true;
            do
            {
                Console.WriteLine("menu de texto");
                Console.WriteLine("1. convertir a mayuscula");
                Console.WriteLine("2. convertir a minuscula");
                Console.WriteLine("3. remplaczar palabra");
                Console.WriteLine("4. convertir de texto a numero");
                Console.WriteLine("5. arreglo de texto");
                Console.WriteLine("6. matriz");
                Console.WriteLine("7. clase de objeto");
                Console.WriteLine("8. salir");
                string? opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ConvertirMayuscula();
                        break;
                    case "2":
                        ConvertirMinuscula();
                        break;
                    case "3":
                        RemplazarPalabra();
                        break;
                    case "4":
                        TextoANumero();
                        break;
                    case "5":
                        ArregloTexto();
                        break;
                    case "6":
                        matriz();
                        break;
                    case "7":
                        claseObjeto();
                        break;
                    case "8":
                        continuar = false;

                        break;

                    default:
                        break;
                }
                if (continuar == true)
                {


                }


            } while (continuar);




        }

        static void ConvertirMayuscula()
        {
            Console.WriteLine("ingrese el texto a convertir a mayuscula:");
            string? texto = Console.ReadLine();
            Console.WriteLine("Texto en mayuscula: " + texto?.ToUpper());
        }
        static void ConvertirMinuscula()
        {
            Console.WriteLine("ingrese el texto a convertir a minuscula:");
            string? texto = Console.ReadLine();
            Console.WriteLine("Texto en minuscula: " + texto?.ToLower());
        }
        static void RemplazarPalabra()
        {
            Console.WriteLine("ingrese el texto:");
            string texto = Console.ReadLine() ?? "";
            Console.WriteLine("ingrese la palabra a remplazar:");
            string palabraVieja = Console.ReadLine() ?? "";
            Console.WriteLine("ingrese la nueva palabra:");
            string palabraNueva = Console.ReadLine() ?? "";
            string textoModificado = texto.Replace(palabraVieja, palabraNueva);
            Console.WriteLine("Texto modificado: " + textoModificado);






        }
        static void TextoANumero()
        {
            Console.WriteLine("ingrese el texto a convertir a numero:");
            string texto = Console.ReadLine() ?? " ";
            try
            {
                int numero = int.Parse(texto);
                Console.WriteLine("Texto convertido a numero: " + numero);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: El texto ingresado no es un numero valido.");
            }




        }
        static void ArregloTexto()
        {
            var name = new List<string> { "saul" };
            name.Add("Andy");
            int cuenta = name.Count;
            foreach (var nombres in name)
            {
                Console.WriteLine(nombres);
            }




        }
        static void matriz()
        {
            int[,] matriz = new int[4, 4]
            {
                                    {1,2,3,4 },
                                    {5,6,7,8 },
                                    {9,10,11,12 },
                                    {13,14,15,16 } };

            for (int i = 0; i < matriz.GetLength(0); i++)
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    Console.Write(matriz[i, j] + " ");
                }
            }

        }
        static void claseObjeto()
        {
            Persona objeto = new Persona("saul", 19, "sistemas");
            //para llamar al metodo MostrarInformacion de la clase Persona tenemos que declarar el nombre del objeto con el metodo
            objeto.MostrarInformacion();
        }
        private class Persona
        {
            public string nombre { get; set; }
            public int edad { get; set; }
            public string carrera { get; set; }

            public Persona(string nombre, int edad, string carrera)
            {
                this.nombre = nombre;
                this.edad = edad;
                this.carrera = carrera;
            }
            public void MostrarInformacion()
            {
                Console.WriteLine($"el nombre es igual a {nombre}");
                Console.WriteLine($"la edad es igual a {edad}");
                Console.WriteLine($"la carrera es igual a {carrera}");
            }
        }
    }
}


