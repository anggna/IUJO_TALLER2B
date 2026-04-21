using System;
using System.IO;

namespace persistencia_2b
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("====TALLER IUJO====");

            string rutaRaiz = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DATOSIUJO");
            string rutaReportes = Path.Combine(rutaRaiz, "REPORTES");

            Console.WriteLine("Ruta raíz: " + rutaRaiz);

           
            if (!Directory.Exists(rutaReportes))
            {
                Directory.CreateDirectory(rutaReportes);
                Console.WriteLine("Directorio creado correctamente");
            }

            // 1. Manejo de Credenciales
            string credencial = "admin;clave123";
            
            
            string[] datosSeparados = credencial.Split(';'); 
            string contraseñaIng = datosSeparados[1];

            if (contraseñaIng.Contains("123"))
            {
                string pathLogSeguridad = Path.Combine(rutaReportes, "alerta.txt");

                using (StreamWriter escritor = new StreamWriter(pathLogSeguridad, true)) 
                {
                   
                    escritor.WriteLine("[{DateTime.Now}] advertencia: se intentó usar una clave insegura.");
                }
                Console.WriteLine("Registro de vulnerabilidad completada");
            }

            // 2. Copia Binaria
            string pathOriginal = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "foto_perfil.jpg");
            string PathCopia = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "copia_seguridad.jpg");

            if (File.Exists(pathOriginal))
            {
                using (FileStream flujoLectura = new FileStream(pathOriginal, FileMode.Open, FileAccess.Read))
                {
                    
                    using (FileStream flujoEscritura = new FileStream(PathCopia, FileMode.Create, FileAccess.Write)) 
                    {
                        byte[] bloqueDeDatos = new byte[1024];
                        int cantidadLeida;

                        while ((cantidadLeida = flujoLectura.Read(bloqueDeDatos, 0, bloqueDeDatos.Length)) > 0)
                        {
                            
                            flujoEscritura.Write(bloqueDeDatos, 0, cantidadLeida);
                        }
                    }
                }
                Console.WriteLine("El respaldo binario se creó con éxito.");
            }
            else
            {
                Console.WriteLine("No se detectó el archivo de origen (foto_perfil.jpg).");
            }

            // 3. Limpieza de archivos
            Console.WriteLine("Ejecutando limpieza de archivos pesados...");

            
            string[] listaDocumentos = Directory.GetFiles(rutaReportes);
            long limiteBytes = 5 * 1024; // 5KB

            foreach (string itemPath in listaDocumentos) 
            {
                FileInfo objetoArchivo = new FileInfo(itemPath);
                
                if (objetoArchivo.Length > limiteBytes) 
                {
                    Console.WriteLine("Eliminando {objetoArchivo.Name} por pesar {objetoArchivo.Length} bytes.");
                    objetoArchivo.Delete(); 
                }
            }

            Console.WriteLine("EJECUCIÓN FINALIZADA CON ÉXITO");
            Console.Write("Press any key to continue . . . ");
            Console.ReadKey(true);
        }
    }
}