class Program
{
    static void Main()
    {
        bool bandera = true;
        while(true){
            Console.WriteLine("¿Qué deseas hacer?");
            Console.WriteLine("1. Buscar un nombre \n2. Iniciar sesión \n3. Sumar dos números \n4. Verificar si un número es par \n5. Contar hasta 10");

            int caso = int.Parse(Console.ReadLine());

            switch (caso)
            {
                case 1:
                    buscador();
                    break;
                case 2:
                    login();
                    break;
                case 3:
                    Console.WriteLine("¿Qué número deseas sumar? (número 1)");
                    int num1 = int.Parse(Console.ReadLine());

                    Console.WriteLine("¿Qué número deseas sumar? (número 2)");
                    int num2 = int.Parse(Console.ReadLine());

                    sumaBasica(num1, num2);
                    break;
                case 4:
                    Console.WriteLine("¿Qué número deseas verificar si es par?");
                    int numero;
                    try
                    {
                        numero = int.Parse(Console.ReadLine());
                        esPar(numero);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("No es un número");
                    }

                    break;

                case 5:
                    cuentaRegresiva();
                    break;
                default:
                    break;

            }

            Console.WriteLine("¿Deseas salir?\n 1. Sí \n 2. No");
            var opcion = Console.ReadLine();

            if (opcion != "1")
            {
                bandera = false;
            }

            Console.Clear();
        }

    }

    public bool ValidarMenorEdad(DateTime fechaNacimiento)
    {
        DateTime fechaActual = DateTime.Parse("02-12-2026");
        int edadPreinscrito = fechaActual.Year - fechaNacimiento.Year;

        if (fechaNacimiento.Date > fechaActual.AddYears(-edadPreinscrito))
            edadPreinscrito--;

        return edadPreinscrito < 18;
    }

    public static void buscador()
    {
        List<string> list = new()
                {
                    "Juan",
                    "Maria",
                    "Carlos"
                };

        Console.WriteLine("¿Cuál es tu nombre?");
        string nombre = Console.ReadLine();

        var resultado = list.FindAll(x => x == nombre);

        Console.WriteLine($"¿El nombre {nombre} está en la lista? {resultado.Any()}");
    }

    public static void login()
    {
        int numeroIntentos = 0;
        string usuarioCorrecto = "admin";
        string contraseñaCorrecta = "password123";

        while (numeroIntentos < 3)
        {
            Console.WriteLine("Ingrese su usuario:");
            string usuario = Console.ReadLine();

            Console.WriteLine("Ingrese su contraseña:");
            string contraseña = Console.ReadLine();

            if (usuario == usuarioCorrecto && contraseña == contraseñaCorrecta)
            {
                Console.WriteLine("¡Login exitoso!");
                break;
            }
            else
            {
                Console.WriteLine("Usuario o contraseña incorrectos. Intente nuevamente.");
            }
        }
    }

    public static void sumaBasica( int a, int b)
    {
        int resultado = a + b;
        Console.WriteLine($"La suma de {a} y {b} es: {resultado}");
    }

    public static void esPar(int numero)
    {
        Console.WriteLine($"{numero} {(numero % 2 != 0 ? "no": "")} es un número par.");
    }

    public static void cuentaRegresiva()
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{i}...");
        }
        Console.WriteLine("Desplegué");
    }
}

