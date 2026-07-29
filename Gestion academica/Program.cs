using System;

namespace gestionacademica 
{
    class Program
{
    static string[] carnet = new string[50];
    static string[] nombre = new string[50];
    static string[] genero = new string[50];
    static string[] facultad = new string[50];
    static string[] carrera = new string[50];

    static double[] nota1 = new double[50];
    static double[] nota2 = new double[50];
    static double[] nota3 = new double[50];

    static double[] asistencia = new double[50];

    static int cantidad = 0;

    static void Main(string[] args)
        {
            int opcion = 0;

            while (opcion != 10)
            {
                Console.Clear();

                Console.WriteLine("SISTEMA DE GESTION ACADEMICA");
                Console.WriteLine("1. Registrar estudiante");
                Console.WriteLine("2. Mostrar estudiantes");
                Console.WriteLine("3. Buscar estudiante");
                Console.WriteLine("4. Modificar notas");
                Console.WriteLine("5. Eliminar estudiante");
                Console.WriteLine("6. Estadisticas");
                Console.WriteLine("7. Reporte por carrera");
                Console.WriteLine("8. Ranking de promedios");
                Console.WriteLine("9. Reporte por facultad");
                Console.WriteLine("10. Salir");

                Console.Write("Seleccione una opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                if (opcion == 1)
                {
                    RegistrarEstudiante();
                }

                if (opcion == 2)
                {
                    MostrarEstudiantes();
                }

                if (opcion == 3)
                {
                    BuscarEstudiante();
                }

                if (opcion == 4)
                {
                    ModificarNotas();
                }

                if (opcion == 5)
                {
                    EliminarEstudiante();
                }

                if (opcion == 6)
                {
                    Estadisticas();
                }

                if (opcion == 7)
                {
                    ReporteCarrera();
                }

                if (opcion == 8)
                {
                    RankingPromedios();
                }

                if (opcion == 9)
                {
                    ReporteFacultad();
                }

            }
        }

        static void RegistrarEstudiante()
        {
            if (cantidad < 50)
            {
                Console.Clear();

                Console.WriteLine("REGISTRAR ESTUDIANTE");
                Console.WriteLine();

                Console.Write("Carnet: ");
                carnet[cantidad] = Console.ReadLine();

                Console.Write("Nombre: ");
                nombre[cantidad] = Console.ReadLine();

                Console.Write("Genero (M/F): ");
                genero[cantidad] = Console.ReadLine();

                Console.WriteLine();
                Console.WriteLine("FACULTADES");
                Console.WriteLine("1. Ciencias Empresariales");
                Console.WriteLine("2. Ciencias y Humanidades");
                Console.WriteLine("3. Ingenieria y Arquitectura");
                Console.WriteLine("4. Ciencias de la Salud");

                Console.Write("Escriba el nombre de la facultad: ");
                facultad[cantidad] = Console.ReadLine();

                Console.Write("Carrera: ");
                carrera[cantidad] = Console.ReadLine();

                Console.Write("Nota 1: ");
                nota1[cantidad] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Nota 2: ");
                nota2[cantidad] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Nota 3: ");
                nota3[cantidad] = Convert.ToDouble(Console.ReadLine());

                Console.Write("Asistencia: ");
                asistencia[cantidad] = Convert.ToDouble(Console.ReadLine());

                cantidad++;

                Console.WriteLine();
                Console.WriteLine("Estudiante registrado correctamente.");
            }
            else
            {
                Console.WriteLine("Ya no hay espacio para mas estudiantes.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void MostrarEstudiantes()
        {
            Console.Clear();

            if (cantidad == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                int i = 0;

                while (i < cantidad)
                {
                    Console.WriteLine("Carnet: " + carnet[i]);
                    Console.WriteLine("Nombre: " + nombre[i]);
                    Console.WriteLine("Genero: " + genero[i]);
                    Console.WriteLine("Facultad: " + facultad[i]);
                    Console.WriteLine("Carrera: " + carrera[i]);
                    Console.WriteLine("Nota 1: " + nota1[i]);
                    Console.WriteLine("Nota 2: " + nota2[i]);
                    Console.WriteLine("Nota 3: " + nota3[i]);
                    Console.WriteLine("Asistencia: " + asistencia[i]);
                    Console.WriteLine();

                    i++;
                }
            }

            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void BuscarEstudiante()
        {
            Console.Clear();

            Console.Write("Ingrese el carnet: ");
            string buscar = Console.ReadLine();

            int i = 0;
            bool encontrado = false;

            while (i < cantidad)
            {
                if (carnet[i] == buscar)
                {
                    Console.WriteLine();
                    Console.WriteLine("Carnet: " + carnet[i]);
                    Console.WriteLine("Nombre: " + nombre[i]);
                    Console.WriteLine("Genero: " + genero[i]);
                    Console.WriteLine("Facultad: " + facultad[i]);
                    Console.WriteLine("Carrera: " + carrera[i]);
                    Console.WriteLine("Nota 1: " + nota1[i]);
                    Console.WriteLine("Nota 2: " + nota2[i]);
                    Console.WriteLine("Nota 3: " + nota3[i]);
                    Console.WriteLine("Asistencia: " + asistencia[i]);

                    encontrado = true;
                }

                i++;
            }

            if (encontrado == false)
            {
                Console.WriteLine("Estudiante no encontrado.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();

        }

        static void ModificarNotas()
        {
            Console.Clear();

            Console.Write("Ingrese el carnet del estudiante: ");
            string buscar = Console.ReadLine();

            int i = 0;
            bool encontrado = false;

            while (i < cantidad)
            {
                if (carnet[i] == buscar)
                {
                    Console.Write("Nueva Nota 1: ");
                    nota1[i] = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Nueva Nota 2: ");
                    nota2[i] = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Nueva Nota 3: ");
                    nota3[i] = Convert.ToDouble(Console.ReadLine());

                    Console.WriteLine();
                    Console.WriteLine("Notas modificadas correctamente.");

                    encontrado = true;
                }

                i++;
            }

            if (encontrado == false)
            {
                Console.WriteLine("Estudiante no encontrado.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();

        }

        static void EliminarEstudiante()
        {
            Console.Clear();

            Console.Write("Ingrese el carnet del estudiante: ");
            string buscar = Console.ReadLine();

            int i = 0;
            bool encontrado = false;

            while (i < cantidad)
            {
                if (carnet[i] == buscar)
                {
                    int j = i;

                    while (j < cantidad - 1)
                    {
                        carnet[j] = carnet[j + 1];
                        nombre[j] = nombre[j + 1];
                        genero[j] = genero[j + 1];
                        facultad[j] = facultad[j + 1];
                        carrera[j] = carrera[j + 1];

                        nota1[j] = nota1[j + 1];
                        nota2[j] = nota2[j + 1];
                        nota3[j] = nota3[j + 1];

                        asistencia[j] = asistencia[j + 1];

                        j++;
                    }

                    cantidad--;

                    Console.WriteLine();
                    Console.WriteLine("Estudiante eliminado correctamente.");

                    encontrado = true;
                }

                i++;
            }

            if (encontrado == false)
            {
                Console.WriteLine();
                Console.WriteLine("Estudiante no encontrado.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();

        }

        static void Estadisticas()
        {
            Console.Clear();

            if (cantidad == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                double suma = 0;
                double promedio = 0;

                double mayor = 0;
                double menor = 10;

                string mejorEstudiante = "";
                string peorEstudiante = "";

                int aprobados = 0;
                int reprobados = 0;

                int aprobadosAsistencia = 0;
                int reprobadosAsistencia = 0;

                int i = 0;

                while (i < cantidad)
                {
                    promedio = (nota1[i] + nota2[i] + nota3[i]) / 3;

                    suma = suma + promedio;

                    if (promedio > mayor)
                    {
                        mayor = promedio;
                        mejorEstudiante = nombre[i];
                    }

                    if (promedio < menor)
                    {
                        menor = promedio;
                        peorEstudiante = nombre[i];
                    }

                    if (promedio >= 6)
                    {
                        aprobados++;
                    }
                    else
                    {
                        reprobados++;
                    }

                    if (asistencia[i] >= 75)
                    {
                        aprobadosAsistencia++;
                    }
                    else
                    {
                        reprobadosAsistencia++;
                    }

                    i++;
                }

                Console.WriteLine("PROMEDIO GENERAL: " + (suma / cantidad));
                Console.WriteLine("NOTA MAS ALTA: " + mayor);
                Console.WriteLine("NOTA MAS BAJA: " + menor);
                Console.WriteLine("MEJOR ESTUDIANTE: " + mejorEstudiante);
                Console.WriteLine("PEOR ESTUDIANTE: " + peorEstudiante);
                Console.WriteLine("APROBADOS: " + aprobados);
                Console.WriteLine("REPROBADOS: " + reprobados);

                Console.WriteLine();
                Console.WriteLine("APROBADOS POR ASISTENCIA: " + aprobadosAsistencia);
                Console.WriteLine("REPROBADOS POR ASISTENCIA: " + reprobadosAsistencia);

                double porcentajeAprobados;
                double porcentajeReprobados;

                porcentajeAprobados = (aprobados * 100.0) / cantidad;
                porcentajeReprobados = (reprobados * 100.0) / cantidad;

                Console.WriteLine();
                Console.WriteLine("PORCENTAJE APROBADOS: " + porcentajeAprobados + "%");
                Console.WriteLine("PORCENTAJE REPROBADOS: " + porcentajeReprobados + "%");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();

        }

        static void ReporteCarrera()
        {
            Console.Clear();

            Console.Write("Ingrese la carrera: ");
            string buscar = Console.ReadLine();

            int i = 0;
            int estudiantes = 0;

            double suma = 0;
            double mayor = 0;
            double menor = 10;

            string mejor = "";
            string peor = "";

            while (i < cantidad)
            {
                if (carrera[i] == buscar)
                {
                    double promedio = (nota1[i] + nota2[i] + nota3[i]) / 3;
                 
                    Console.WriteLine("Carnet: " + carnet[i]);
                    Console.WriteLine("Nombre: " + nombre[i]);
                    Console.WriteLine("Facultad: " + facultad[i]);
                    Console.WriteLine("Carrera: " + carrera[i]);
                    Console.WriteLine("Promedio: " + promedio);

                    estudiantes++;
                    suma = suma + promedio;

                    if (promedio > mayor)
                    {
                        mayor = promedio;
                        mejor = nombre[i];
                    }

                    if (promedio < menor)
                    {
                        menor = promedio;
                        peor = nombre[i];
                    }
                }

                i++;
            }

            if (estudiantes > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Cantidad de estudiantes: " + estudiantes);
                Console.WriteLine("Promedio de la carrera: " + (suma / estudiantes));
                Console.WriteLine("Nota mas alta: " + mayor);
                Console.WriteLine("Nota mas baja: " + menor);
                Console.WriteLine("Mejor estudiante: " + mejor);
                Console.WriteLine("Peor estudiante: " + peor);
            }
            else
            {
                Console.WriteLine("No hay estudiantes en esa carrera.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();


        }
        static void RankingPromedios()
        {
            Console.Clear();

            if (cantidad == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                int i = 0;

                while (i < cantidad)
                {
                    double promedio = (nota1[i] + nota2[i] + nota3[i]) / 3;

                    Console.WriteLine("Nombre: " + nombre[i]);
                    Console.WriteLine("Carrera: " + carrera[i]);
                    Console.WriteLine("Promedio: " + promedio);

                    i++;
                }
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }

        static void ReporteFacultad()
        {
            Console.Clear();

            Console.Write("Ingrese la facultad: ");
            string buscar = Console.ReadLine();

            int i = 0;
            int estudiantes = 0;

            double suma = 0;
            double mayor = 0;
            double menor = 10;

            string mejor = "";
            string peor = "";

            int hombres = 0;
            int mujeres = 0;

            double sumaHombres = 0;
            double sumaMujeres = 0;

            while (i < cantidad)
            {
                if (facultad[i] == buscar)
                {
                    double promedio;

                    promedio = (nota1[i] + nota2[i] + nota3[i]) / 3;



                    Console.WriteLine("Carnet: " + carnet[i]);
                    Console.WriteLine("Nombre: " + nombre[i]);
                    Console.WriteLine("Carrera: " + carrera[i]);
                    Console.WriteLine("Promedio: " + promedio);

                    estudiantes++;

                    suma = suma + promedio;

                    if (genero[i] == "M" || genero[i] == "m")
                    {
                        hombres++;
                        sumaHombres = sumaHombres + promedio;
                    }
                    else
                    {
                        mujeres++;
                        sumaMujeres = sumaMujeres + promedio;
                    }

                    if (promedio > mayor)
                    {
                        mayor = promedio;
                        mejor = nombre[i];
                    }

                    if (promedio < menor)
                    {
                        menor = promedio;
                        peor = nombre[i];
                    }
                }

                i++;
            }

            if (estudiantes > 0)
            {
                Console.WriteLine();
                Console.WriteLine("Cantidad de estudiantes: " + estudiantes);
                Console.WriteLine("Promedio de la facultad: " + (suma / estudiantes));
                Console.WriteLine("Mejor estudiante: " + mejor);
                Console.WriteLine("Peor estudiante: " + peor);

                Console.WriteLine();

                Console.WriteLine("Cantidad de hombres: " + hombres);
                Console.WriteLine("Cantidad de mujeres: " + mujeres);

                if (hombres > 0)
                {
                    Console.WriteLine("Promedio hombres: " + (sumaHombres / hombres));
                }

                if (mujeres > 0)
                {
                    Console.WriteLine("Promedio mujeres: " + (sumaMujeres / mujeres));
                }
            }
            else
            {
                Console.WriteLine("No hay estudiantes en esa facultad.");
            }

            Console.WriteLine();
            Console.WriteLine("Presione una tecla para continuar...");
            Console.ReadKey();
        }
    }
}
