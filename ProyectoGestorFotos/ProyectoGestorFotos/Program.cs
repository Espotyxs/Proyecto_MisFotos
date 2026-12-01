using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace ProyectoGestorFotos
{
    class Foto
    {
        public string fichero, album, descripcion; // AFEGIT (v2): descripcion ja existia, ara s'utilitza a tot arreu
        public DateTime fecha; // AFEGIT (v2): la fecha passa de string a DateTime
        public int likes;

    }
    class ListaFotos
    {
        public Foto[] biblioteca = new Foto[1000]; //decl. de array de objetos
        public int num = 0;
    }
    internal class Program
    {

        static string[,] digitos = new string[,]
        {
            { ".###.", "#...#", "#..##", "#.#.#", "##..#", "#...#", ".###." }, //0
            { "..#..", ".##..", "..#..", "..#..", "..#..", "..#..", ".###." }, //1
            { ".###.", "#...#", "....#", "...#.", "..#..", ".#...", "#####" }, //2
            { ".###.", "#...#", "....#", "..##.", "....#", "#...#", ".###." }, //3
            { "...#.", "..##.", ".#.#.", "#..#.", "#####", "...#.", "...#." }, //4
            { "#####", "#....", "####.", "....#", "....#", "#...#", ".###." }, //5
            { ".###.", "#....", "#....", "####.", "#...#", "#...#", ".###." }, //6
            { "#####", "....#", "...#.", "..#..", ".#...", ".#...", ".#..." }, //7
            { ".###.", "#...#", "#...#", ".###.", "#...#", "#...#", ".###." }, //8
            { ".###.", "#...#", "#...#", ".####", "....#", "...#.", ".##.." }  //9
        };

        static DateTime ConvierteFecha(string texto)
        {
            return DateTime.ParseExact(texto, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        }
        static string FormatoFecha(DateTime fecha)
        {
            return fecha.ToString("dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
        }

        static int colorHaciaSepia(ListaFotos lista, string nombreFichero, string ficheroFinal) //Pasa una imagen de color a sepia
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                for (int i = 0; i < altura; i++)
                {
                    for (int j = 0; j < anchura; j++)
                    {
                        Color pixelActual = imagen[i, j];
                        int r = Math.Min(255, Convert.ToInt32((pixelActual.R * 0.393) + (pixelActual.G * 0.769) + (pixelActual.B * 0.189))); //Multiplicacion de matriz de la transformacion de color con los colores RGB
                        int g = Math.Min(255, Convert.ToInt32((pixelActual.R * 0.349) + (pixelActual.G * 0.686) + (pixelActual.B * 0.168)));
                        int b = Math.Min(255, Convert.ToInt32((pixelActual.R * 0.272) + (pixelActual.G * 0.534) + (pixelActual.B * 0.131)));
                        imagen[i, j] = Color.FromArgb(r, g, b);
                    }
                }
                MuestraImagenPixels(imagen);
                GuardarImagen(imagen, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPEG");
                return -1;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        static int GeneraMarco(ListaFotos lista, string nombreFichero, string ficheroFinal, Color colorMarco) //Recorre la matriz de pixeles buscando los bordes y genera un marco de 8px
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                for (int i = 0; i < altura; i++)
                {
                    for (int j = 0; j < anchura; j++)
                    {
                        if (i < 8 || i >= altura - 8 || j < 8 || j >= anchura - 8)
                        {
                            imagen[i, j] = colorMarco;
                        }
                    }
                }
                MuestraImagenPixels(imagen);
                GuardarImagen(imagen, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el archivo");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de archivo incorrecto");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }

        static int invertirVerticalmente(ListaFotos lista, string nombreFichero, string ficheroFinal) //Imagen, la invierte (Le da la vuelta)
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);

                // Creem una matriu nova per guardar la foto invertida
                Color[,] imagenInvertida = new Color[altura, anchura];

                for (int i = 0; i < altura; i++)
                {
                    for (int j = 0; j < anchura; j++)
                    {
                        // La fila 'i' de dalt passa a la posició '(altura - 1) - i' de baix
                        imagenInvertida[(altura - 1) - i, j] = imagen[i, j];
                    }
                }

                GuardarImagen(imagenInvertida, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        static int invertirHorizontalmente(ListaFotos lista, string nombreFichero, string ficheroFinal)
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);

                Color[,] imagenInvertida = new Color[altura, anchura];

                for (int i = 0; i < altura; i++)
                {
                    for (int j = 0; j < anchura; j++)
                    {
                        // La columna 'j' de l'esquerra passa a la posició '(anchura - 1) - j' de la dreta
                        imagenInvertida[i, (anchura - 1) - j] = imagen[i, j];
                    }
                }
                MuestraImagenPixels(imagenInvertida);
                GuardarImagen(imagenInvertida, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        static int RecorteImagen(string nombreFichero, string ficheroFinal, int supx, int supy, int infx, int infy)
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                if (supx > anchura || supx < 0 || supy > altura || supy < 0 || infx > anchura || infx < 0 || infy > altura || infy < 0 || supx >= infx || supy >= infy)
                {
                    Console.WriteLine("Coordenadas invalidas");
                    return -3;
                }
                int alturaNueva = infy - supy;
                int anchuraNueva = infx - supx;
                Color[,] recorte = new Color[alturaNueva, anchuraNueva];
                for (int i = 0; i < alturaNueva; i++)
                {
                    for (int j = 0; j < anchuraNueva; j++)
                    {
                        recorte[i, j] = imagen[supy + i, supx + j];
                    }
                }
                MuestraImagenPixels(recorte);
                GuardarImagen(recorte, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        // CORREGIT: ara retorna un codi (0 correcte, -1 no troba fitxer, -2 fitxer incorrecte)
        static int ReduccionImagen(ListaFotos lista, string nombreFichero, string ficheroFinal)
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                int nuevaAltura = altura / 2;
                int nuevaAnchura = anchura / 2;
                Color[,] reducida = new Color[nuevaAltura, nuevaAnchura];
                for (int i = 0; i < nuevaAltura; i++)
                {
                    for (int j = 0; j < nuevaAnchura; j++)
                    {
                        reducida[i, j] = imagen[i * 2, j * 2];
                    }
                }
                MuestraImagenPixels(reducida);
                GuardarImagen(reducida, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        static int crearMosaico(string nombreFichero, string ficheroFinal)
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                int altRed = altura / 2;
                int ancRed = anchura / 2;
                Color[,] reducida = new Color[altRed, ancRed];
                for (int i = 0; i < altRed; i++)
                {
                    for (int j = 0; j < ancRed; j++)
                    {
                        reducida[i, j] = imagen[i * 2, j * 2];
                    }
                }

                int altMosaico = altRed * 2;
                int ancMosaico = ancRed * 2;
                Color[,] mosaico = new Color[altMosaico, ancMosaico];

                for (int i = 0; i < altMosaico; i++)
                {
                    for (int j = 0; j < ancMosaico; j++)
                    {
                        mosaico[i, j] = reducida[i % altRed, j % ancRed];
                    }
                }
                MuestraImagenPixels(mosaico);
                GuardarImagen(mosaico, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }

        }
        static int CoposDeNieve(string nombreFichero, string ficheroFinal, int intensidad)
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                // El radio y el numero de copos dependen del tamaño de la imagen para que se vea igual en fotos grandes y pequeñas
                int radio = Math.Max(2, Math.Min(altura, anchura) / 100);
                int divisor;
                if (intensidad == 1)
                {
                    divisor = 150; //suave
                }
                else
                {
                    divisor = 40; //fuerte
                }
                int numCopos = (altura * anchura) / (divisor * radio * radio);
                Random azar = new Random();
                int c = 0;
                while (c < numCopos)
                {
                    int centroY = azar.Next(altura); //posicion aleatoria del copo
                    int centroX = azar.Next(anchura);
                    for (int dy = -radio; dy <= radio; dy++)
                    {
                        for (int dx = -radio; dx <= radio; dx++)
                        {
                            int y = centroY + dy;
                            int x = centroX + dx;
                            // Dentro del circulo y dentro de la imagen
                            if (dx * dx + dy * dy <= radio * radio && y >= 0 && y < altura && x >= 0 && x < anchura)
                            {
                                imagen[y, x] = Color.White;
                            }
                        }
                    }
                    c++;
                }
                MuestraImagenPixels(imagen);
                GuardarImagen(imagen, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        // Retorna 0 (correcto), -1 (no encuentra el fichero), -2 (fichero incorrecto), -3 (la foto no esta en la lista)
        static int AnadirLikes(ListaFotos lista, string nombreFichero, string ficheroFinal)
        {
            try
            {
                // Buscamos la foto en la lista para saber cuantos likes tiene ahora
                Foto foto = null;
                int i = 0;
                while (i < lista.num && foto == null)
                {
                    if (lista.biblioteca[i].fichero == nombreFichero)
                    {
                        foto = lista.biblioteca[i];
                    }
                    i++;
                }
                if (foto == null)
                {
                    Console.WriteLine("No se ha encontrado la foto en la lista");
                    return -3;
                }

                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                string texto = Convert.ToString(foto.likes);
                int escala = Math.Max(1, Math.Min(altura, anchura) / 80); //cada pixel de la tipografia ocupa escala x escala pixeles
                int altoCaja = 9 * escala; //7 filas de digito + 1 de margen arriba y 1 abajo
                int anchoCaja = (texto.Length * 6 + 1) * escala; //cada digito ocupa 5 columnas + 1 de separacion

                // Fondo negro para que el numero se lea sobre cualquier foto
                for (int fila = 0; fila < altoCaja && fila < altura; fila++)
                {
                    for (int col = 0; col < anchoCaja && col < anchura; col++)
                    {
                        imagen[fila, col] = Color.Black;
                    }
                }

                // Dibujamos cada digito en blanco
                int k = 0;
                while (k < texto.Length)
                {
                    int d = texto[k] - '0';
                    if (d >= 0 && d <= 9)
                    {
                        for (int f = 0; f < 7; f++)
                        {
                            for (int c = 0; c < 5; c++)
                            {
                                if (digitos[d, f][c] == '#')
                                {
                                    for (int a = 0; a < escala; a++)
                                    {
                                        for (int b = 0; b < escala; b++)
                                        {
                                            int y = escala + f * escala + a;
                                            int x = escala + k * 6 * escala + c * escala + b;
                                            if (y < altura && x < anchura)
                                            {
                                                imagen[y, x] = Color.White;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    k++;
                }
                MuestraImagenPixels(imagen);
                GuardarImagen(imagen, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el fichero");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        static int colorHaciaGris(ListaFotos lista, string nombreFichero, string ficheroFinal) //Pasa una imagen de color a una escala de grises
        {
            try
            {
                Color[,] imagen = CargaImagen(nombreFichero);
                int altura = imagen.GetLength(0);
                int anchura = imagen.GetLength(1);
                for (int i = 0; i < altura; i++)
                {
                    for (int j = 0; j < anchura; j++)
                    {
                        Color pixelActual = imagen[i, j];
                        double r = pixelActual.R;
                        double g = pixelActual.G;
                        double b = pixelActual.B;

                        int gris = Convert.ToInt32((r + g + b) / 3);
                        int enteroR = Convert.ToInt32(r);
                        int enteroG = Convert.ToInt32(g);
                        int enteroB = Convert.ToInt32(b);
                        imagen[i, j] = Color.FromArgb(gris, gris, gris);
                    }
                }
                MuestraImagenPixels(imagen);
                GuardarImagen(imagen, ficheroFinal);
                Console.WriteLine("Operacion realizada con exito!");
                return 0;
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("No se ha encontrado el archivo");
                return -1;
            }
            catch (FormatException)
            {
                Console.WriteLine("Formato de fichero incorrecto; Formato aceptado --> .JPG");
                return -2;
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("No puede ser nulo el nombre del archivo!");
                return -2;
            }
        }
        static Bitmap CrearBitmap(Color[,] pixels) //Crea el bitmap de una imagen
        {
            int ancho = pixels.GetLength(1);
            int alto = pixels.GetLength(0);
            Bitmap bmp = new Bitmap(ancho, alto);

            for (int y = 0; y < alto; y++)
            {
                for (int x = 0; x < ancho; x++)
                {
                    bmp.SetPixel(x, y, pixels[y, x]);
                }
            }

            return bmp;
        }
        static void GuardarImagen(Color[,] pixels, string nombreFichero) //preguntar a Miguel
        {
            Bitmap imagen = CrearBitmap(pixels);
            imagen.Save(nombreFichero, ImageFormat.Jpeg);
            imagen.Dispose();
        }

        static void MuestraImagenPixels(Color[,] pixels) //Muestra la imagen por pantalla
        {
            int filas = pixels.GetLength(0);
            int columnas = pixels.GetLength(1);
            Bitmap imagen = new Bitmap(columnas, filas);
            for (int fila = 0; fila < filas; fila++)
                for (int columna = 0; columna < columnas; columna++)
                    imagen.SetPixel(columna, fila, pixels[fila, columna]);
            Form ventana = new Form();
            ventana.Text = "Imagen";
            ventana.Width = 800;
            ventana.Height = 600;
            PictureBox pictureBox = new PictureBox();
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Image = imagen;
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            ventana.Controls.Add(pictureBox);
            Application.Run(ventana);
            imagen.Dispose();
        }

        static Color[,] CargaImagen(string nombreFichero) //Carga la imagen
        {
            Bitmap imagen = new Bitmap(nombreFichero);
            Color[,] pixels = new Color[imagen.Height, imagen.Width];
            for (int fila = 0; fila < imagen.Height; fila++)
                for (int columna = 0; columna < imagen.Width; columna++)
                    pixels[fila, columna] = imagen.GetPixel(columna, fila);

            imagen.Dispose();
            return pixels;

        }
        static void SalvarLista(ListaFotos lista, string fichero) //Guarda la lista al PC
        {
            try
            {
                StreamWriter w = new StreamWriter(fichero);
                int i = 0;
                while (i < lista.num)
                {
                    Foto f = lista.biblioteca[i];
                    w.WriteLine("{0} {1} {2} {3} {4}", f.fichero, FormatoFecha(f.fecha), f.album, f.likes, f.descripcion);
                    i++;
                }
                w.Close();
                Console.WriteLine("Operacion efecutada con exito!");
            }
            catch (System.ArgumentException)
            {
                Console.WriteLine("error!");
            }
            catch (FileNotFoundException)
            {
                try
                {
                    fichero = fichero + ".txt";
                    StreamWriter w = new StreamWriter(fichero);
                    int i = 0;
                    while (i < lista.num)
                    {
                        Foto f = lista.biblioteca[i];
                        w.WriteLine("{0} {1} {2} {3} {4}", f.fichero, FormatoFecha(f.fecha), f.album, f.likes, f.descripcion);
                        i++;
                    }
                    w.Close();
                }
                catch (FileNotFoundException)
                {
                    Console.WriteLine("No se ha encontrado el fichero");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Fichero en formato incorrecto, formato aceptado --> .TXT");
            }
        }
        static int EliminaFoto(ListaFotos lista, string ficheroImagen) //Elimina una foto de una lista; 0(Correcto); -1(No la ha encontrado)
        {
            bool encontrado = false;
            int i = 0;
            while (i < lista.num && !encontrado)
            {
                if (lista.biblioteca[i].fichero == ficheroImagen)
                {
                    encontrado = true;
                }
                else
                {
                    i++;
                }
            }
            if (encontrado)
            {
                while (i < lista.num - 1)
                {
                    lista.biblioteca[i] = lista.biblioteca[i + 1];
                    i++;
                }
                lista.biblioteca[lista.num - 1] = null;
                lista.num--;
                return 0;
            }
            else
            {
                return -1;
            }
        }
        static int MuestraImagen(ListaFotos lista, string ficheroImagen)//Muestra la imagen por pantalla; 0(Correcto); -1(No encuentra la foto)
        {
            bool encontrado = false;
            int i = 0;
            while (i < lista.num && !encontrado)
            {
                if (lista.biblioteca[i].fichero == ficheroImagen)
                {
                    encontrado = true;
                    Process.Start(ficheroImagen);
                    Console.ReadKey();
                    return 0;
                }
                i++;
            }
            return -1;
        }
        static int HazLike(ListaFotos lista, string ficheroImagen) //Añade +1 a la variable likes de una foto en especifico; 0(Correcto); -1(Si no encuentra al foto)
        {
            bool encontrado = false;
            int i = 0;
            Foto f = new Foto();
            while (i < lista.num && !encontrado)
            {
                f = lista.biblioteca[i];
                if (f.fichero == ficheroImagen)
                {
                    f.likes = f.likes + 1;
                    encontrado = true;
                    return 0;
                }
                i++;
            }
            return -1;
        }
        static int CambiaDescripcion(ListaFotos lista, string ficheroImagen, string nuevaDescripcion)
        {
            int i = 0;
            while (i < lista.num)
            {
                if (lista.biblioteca[i].fichero == ficheroImagen)
                {
                    lista.biblioteca[i].descripcion = nuevaDescripcion;
                    return 0;
                }
                i++;
            }
            return -1;
        }
        static Foto DameFavorita(ListaFotos lista) //Hace una comparacion de todos los likes de todas las fotos de una lista y retorna la foto con mas likes
        {
            int pos = 0;
            int max = 0;
            int i = 0;
            Foto f = new Foto();
            while (i < lista.num)
            {
                f = lista.biblioteca[i];
                if (f.likes > max)
                {
                    pos = i;
                    max = f.likes;
                }
                i++;
            }
            return f = lista.biblioteca[pos];
        }
        static void EscribeFoto(Foto foto)// Escribe la lista por pantalla
        {
            Console.WriteLine("Fichero: " + foto.fichero + " Fecha: " + FormatoFecha(foto.fecha) + " Album: " + foto.album + " Likes: " + foto.likes + " Descripcion: " + foto.descripcion);
        }
        static int PonFoto(ListaFotos lista, Foto foto) //Añade una foto a la lista; Return0(si la añade correctamente); -1(Si no cabe en la lista)
        {
            try
            {
                lista.biblioteca[lista.num] = foto;
                lista.num = lista.num + 1;
                return 0;
            }
            catch (IndexOutOfRangeException)
            {
                return -1;
            }
        }
        static void EscribeLista(ListaFotos lista) //Expone los objetos de una lista por pantalla
        {
            if (lista == null || lista.num == 0)
            {
                Console.Write("No hay elementos en la lista");
                return;
            }
            int i = 0;
            Foto foto = new Foto();
            while (i < lista.num)
            {
                foto = lista.biblioteca[i];
                Console.WriteLine("Fichero: " + foto.fichero + " Fecha: " + FormatoFecha(foto.fecha) + " Album: " + foto.album + " Likes: " + foto.likes + " Descripcion: " + foto.descripcion);
                i++;
            }
        }

        static ListaFotos DameFotosAlbum(ListaFotos lista, string album) //Expone al usuario las fotos de un album que especifica el user; Retorna una lista(Si encuentra fotos); Null(Si no encuentra fotos)
        {
            Foto[] pertenencientes = new Foto[lista.biblioteca.Length];
            int i = 0;
            int cont = 0;
            Foto foto = new Foto();
            while (i < lista.num)
            {
                foto = lista.biblioteca[i];
                if (foto.album == album)

                {
                    pertenencientes[cont] = foto;
                    cont++;
                }
                i++;
            }
            if (cont != 0)
            {
                ListaFotos filtrado = new ListaFotos();
                filtrado.num = cont;
                filtrado.biblioteca = pertenencientes;
                return filtrado;
            }
            else
            {
                return null;
            }
        }
        static ListaFotos DameFotosEntreFechas(ListaFotos lista, DateTime f1, DateTime f2)
        {
            Foto[] pertenencientes = new Foto[lista.biblioteca.Length];
            int i = 0;
            int cont = 0;
            Foto foto = new Foto();
            while (i < lista.num)
            {
                foto = lista.biblioteca[i];
                if (foto.fecha.Date >= f1.Date && foto.fecha.Date <= f2.Date)
                {
                    pertenencientes[cont] = foto;
                    cont++;
                }
                i++;
            }
            if (cont != 0)
            {
                ListaFotos filtrado = new ListaFotos();
                filtrado.num = cont;
                filtrado.biblioteca = pertenencientes;
                return filtrado;
            }
            else
            {
                return null;
            }
        }
        static void RegistraFotoModificada(ListaFotos lista, string ficheroF)
        {
            Foto f = new Foto();
            f.fichero = ficheroF;
            f.album = "Modificadas";
            f.fecha = DateTime.Now.Date;
            f.likes = 0;
            f.descripcion = "Copia modificada";
            int res = PonFoto(lista, f);
            if (res == 0)
            {
                Console.WriteLine("Operacion efectuada con exito");
            }
            else
            {
                Console.WriteLine("No hay espacio en la lista");
            }
        }
        static void Menu(ListaFotos nuevaLista, string input) //Menu de entrada del usuario
        {

            if (input == "0")
            {

            }
            else if (input == "1")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                int e = CargaLista(nuevaLista, fichero);
                if (e == 0)
                {
                    Console.WriteLine("Se ha efectuado con exito");
                }
                if (e == -1)
                {
                    Console.WriteLine("No hay espacio en la lista");
                }
                if (e == -2)
                {
                    Console.WriteLine("El fichero esta en formato incorrecto (Aceptado --> .txt");
                }
                if (e == -3)
                {
                    Console.WriteLine("No se puede encontrar el fichero");
                }
                if (e == -4)
                {
                    Console.WriteLine("Error en el fichero o entrada incorrecta");
                }
            }
            else if (input == "2")
            {
                EscribeLista(nuevaLista);
            }
            else if (input == "3")
            {
                Console.WriteLine("Introduzca el nombre del album");
                string album = Console.ReadLine();
                EscribeLista(DameFotosAlbum(nuevaLista, album));
            }
            else if (input == "4")
            {
                Foto f = new Foto();
                Console.WriteLine("Introduzca separado por espacios la siguiente informacion");
                Console.WriteLine("NombreFichero, fecha (dd/mm/aaaa), album, likes, descripcion (opcional)");
                input = Console.ReadLine();
                try
                {
                    string[] trozos = input.Split(' ');
                    f.fichero = trozos[0];
                    f.fecha = ConvierteFecha(trozos[1]);
                    f.album = trozos[2];
                    f.likes = Convert.ToInt32(trozos[3]);
                    f.descripcion = string.Join(" ", trozos, 4, trozos.Length - 4);
                    if (PonFoto(nuevaLista, f) == 0)
                    {
                        Console.WriteLine("Se ha efectuado la operacion");
                    }
                    else
                    {
                        Console.WriteLine("No se ha podido efectuar la operacion correctamente");
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("Faltan datos; hay que introducir como minimo: fichero, fecha, album y likes");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Fecha (dd/mm/aaaa) o likes con formato incorrecto");
                }

            }
            else if (input == "5")
            {
                Foto f = DameFavorita(nuevaLista);
                if (f == null)
                {
                    Console.WriteLine("No hay elementos en la lista");
                }
                else
                {
                    EscribeFoto(f);
                }
            }
            else if (input == "6")
            {
                Console.WriteLine("Introduzca el nombre del fichero que quiere dar un like");
                string fichero = Console.ReadLine();
                int res = HazLike(nuevaLista, fichero);
                if (res == -1)
                {
                    Console.WriteLine("No se ha encontrado la foto en la lista");
                }
                else
                {
                    Console.WriteLine("Operacion efectuada con exito!");
                }
            }
            else if (input == "7")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                int res = MuestraImagen(nuevaLista, fichero);
                if (res == -1)
                {
                    Console.WriteLine("No se ha encontrado la foto en la lista");
                }
            }
            else if (input == "8")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                int res = EliminaFoto(nuevaLista, fichero);
                if (res == -1)
                {
                    Console.WriteLine("No se ha encontrado la foto en la lista");
                }
                else
                {
                    Console.WriteLine("Operacion efectuada con exito!");
                }
            }
            else if (input == "9")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                SalvarLista(nuevaLista, fichero);
            }
            else if (input == "10")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                //acceder por lista
                int resT = colorHaciaGris(nuevaLista, fichero, ficheroF);
                if (resT == 0)
                {
                    RegistraFotoModificada(nuevaLista, ficheroF);
                }
            }
            else if (input == "11")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                //acceder por lista
                int resT = colorHaciaSepia(nuevaLista, fichero, ficheroF);
                if (resT == 0)
                {
                    RegistraFotoModificada(nuevaLista, ficheroF);
                }
            }
            else if (input == "12")
            {
                Console.WriteLine("Introduzca el nombre del fichero de la foto");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca la nueva descripcion");
                string descripcion = Console.ReadLine();
                int res = CambiaDescripcion(nuevaLista, fichero, descripcion);
                if (res == -1)
                {
                    Console.WriteLine("No se ha encontrado la foto en la lista");
                }
                else
                {
                    Console.WriteLine("Operacion efectuada con exito!");
                }
            }
            else if (input == "13")
            {
                try
                {
                    Console.WriteLine("Introduzca la fecha inicial (dd/mm/aaaa)");
                    DateTime f1 = ConvierteFecha(Console.ReadLine());
                    Console.WriteLine("Introduzca la fecha final (dd/mm/aaaa)");
                    DateTime f2 = ConvierteFecha(Console.ReadLine());
                    EscribeLista(DameFotosEntreFechas(nuevaLista, f1, f2));
                }
                catch (FormatException)
                {
                    Console.WriteLine("Fecha en formato incorrecto (formato aceptado --> dd/mm/aaaa)");
                }
            }
            else if (input == "14")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                Console.WriteLine("Introduzca el color del marco como R G B (tres numeros de 0 a 255 separados por espacios)");
                try
                {
                    string[] rgb = Console.ReadLine().Split(' ');
                    Color colorMarco = Color.FromArgb(Convert.ToInt32(rgb[0]), Convert.ToInt32(rgb[1]), Convert.ToInt32(rgb[2]));
                    int resT = GeneraMarco(nuevaLista, fichero, ficheroF, colorMarco);
                    if (resT == 0)
                    {
                        RegistraFotoModificada(nuevaLista, ficheroF);
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    Console.WriteLine("Hay que introducir los tres valores R G B");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Los valores del color deben ser numeros enteros");
                }
                catch (ArgumentException)
                {
                    Console.WriteLine("Los valores del color deben estar entre 0 y 255");
                }
            }
            else if (input == "15")
            {
                Console.WriteLine("Introduzca el nombre del fichero de la foto (debe estar en la lista)");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                int resT = AnadirLikes(nuevaLista, fichero, ficheroF);
                if (resT == 0)
                {
                    RegistraFotoModificada(nuevaLista, ficheroF);
                }
            }
            else if (input == "16")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                Console.WriteLine("Tipo de nevada: 1 - Suave, 2 - Fuerte");
                string tipo = Console.ReadLine();
                if (tipo == "1" || tipo == "2")
                {
                    int resT = CoposDeNieve(fichero, ficheroF, Convert.ToInt32(tipo));
                    if (resT == 0)
                    {
                        RegistraFotoModificada(nuevaLista, ficheroF);
                    }
                }
                else
                {
                    Console.WriteLine("Insercion incorrecta");
                }
            }
            else if (input == "17")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                try
                {
                    Console.WriteLine("Esquina superior izquierda: introduzca la coordenada x");
                    int supx = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Esquina superior izquierda: introduzca la coordenada y");
                    int supy = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Esquina inferior derecha: introduzca la coordenada x");
                    int infx = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Esquina inferior derecha: introduzca la coordenada y");
                    int infy = Convert.ToInt32(Console.ReadLine());
                    int resT = RecorteImagen(fichero, ficheroF, supx, supy, infx, infy);
                    if (resT == 0)
                    {
                        RegistraFotoModificada(nuevaLista, ficheroF);
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Las coordenadas deben ser numeros enteros");
                }
            }
            else if (input == "18")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                int resT = ReduccionImagen(nuevaLista, fichero, ficheroF);
                if (resT == 0)
                {
                    RegistraFotoModificada(nuevaLista, ficheroF);
                }
            }
            else if (input == "19")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                int resT = crearMosaico(fichero, ficheroF);
                if (resT == 0)
                {
                    RegistraFotoModificada(nuevaLista, ficheroF);
                }
            }
            else if (input == "20")
            {
                Console.WriteLine("Introduzca el nombre del fichero");
                string fichero = Console.ReadLine();
                Console.WriteLine("Introduzca el nombre del fichero final");
                string ficheroF = Console.ReadLine();
                Console.WriteLine("Tipo de volteo: 1 - Horizontal, 2 - Vertical");
                string tipo = Console.ReadLine();
                if (tipo == "1" || tipo == "2")
                {
                    int resT;
                    if (tipo == "1")
                    {
                        resT = invertirHorizontalmente(nuevaLista, fichero, ficheroF);
                    }
                    else
                    {
                        resT = invertirVerticalmente(nuevaLista, fichero, ficheroF);
                    }
                    if (resT == 0)
                    {
                        RegistraFotoModificada(nuevaLista, ficheroF);
                    }
                }
                else
                {
                    Console.WriteLine("Insercion incorrecta");
                }
            }
            else
            {
                Console.WriteLine("Insercion incorrecta");
            }
        }
        static int CargaLista(ListaFotos lista, string nombreFichero) //Carga una lista externa, devuelve 0 (Correcto); -1(No hay espacio); -3(No se encuentra el fichero); -2(Fichero en formato incorrecto); -4(Si la lista esta vacia por dentro)
        {
            try
            {
                StreamReader r = new StreamReader(nombreFichero);
                string linea = r.ReadLine();
                while (linea != null)
                {
                    if (linea != "")
                    {
                        string[] trozos = linea.Split(' ');
                        if (trozos.Length < 4)
                        {
                            r.Close();
                            return -2;
                        }
                        Foto f = new Foto();
                        f.fichero = trozos[0];
                        f.fecha = ConvierteFecha(trozos[1]);
                        f.album = trozos[2];
                        f.likes = Convert.ToInt32(trozos[3]);
                        f.descripcion = string.Join(" ", trozos, 4, trozos.Length - 4); 
                        lista.biblioteca[lista.num] = f;
                        lista.num = lista.num + 1;
                    }
                    linea = r.ReadLine();
                }
                r.Close();
                return 0;
            }
            catch (IndexOutOfRangeException)
            {
                return -1;
            }
            catch (FileNotFoundException)
            {
                return -3;
            }
            catch (FormatException)
            {
                return -2;
            }
            catch (NullReferenceException)
            {
                return -4;
            }
        }
        static void Main(string[] args)
        {
            ListaFotos generica = new ListaFotos();
            string input = "";
            while (input != "0")
            {
                Console.WriteLine("");
                Console.WriteLine("Presionar cualquier tecla para avanzar");
                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("---------------------Terminal de Fotos----------------------------");
                Console.WriteLine("Introduzca la accion que quiere realizar");
                Console.WriteLine("0 - Salir del Programa");
                Console.WriteLine("1 - Cargar una lista de fotos con los datos de un fichero cuyo nombre introduce el usuario por teclado");
                Console.WriteLine("2 - Escribir en consola los datos de todas las fotos de la lista");
                Console.WriteLine("3 - Escribir en consola los datos de las fotos pertenecientes a un álbum cuyo nombre introduce el usuario por teclado");
                Console.WriteLine("4 - Añadir a la lista una foto cuyos datos introduce el usuario por teclado");
                Console.WriteLine("5 - Mostrar en consola los datos de la foto favorita");
                Console.WriteLine("6 - Sumar 1 al número de likes de la foto identificada con el nombre del fichero que contiene su imagen, que introduce el usuario por teclado");
                Console.WriteLine("7 - Mostrar al usuario la imagen de la foto identificada con el nombre del fichero que contiene su imagen, que introduce el usuario por teclado");
                Console.WriteLine("8 - Eliminar la foto identificada con el nombre del fichero que contiene su imagen,que introduce el usuario por teclado");
                Console.WriteLine("9 - Salvar la lista de fotos en el fichero cuyo nombre introduce el usuario por teclado");
                Console.WriteLine("10 - Pasar foto de color a escala de grises");
                Console.WriteLine("11 - Pasar foto de color a tono sepia");
                Console.WriteLine("12 - Modificar la descripción de una foto");
                Console.WriteLine("13 - Mostrar las fotos realizadas entre dos fechas");
                Console.WriteLine("14 - Añadir un marco de color a una foto");
                Console.WriteLine("15 - Añadir a una foto su número de likes");
                Console.WriteLine("16 - Añadir copos de nieve a una foto");
                Console.WriteLine("17 - Recortar una foto");
                Console.WriteLine("18 - Reducir una foto");
                Console.WriteLine("19 - Crear un mosaico a partir de una foto");
                Console.WriteLine("20 - Voltear una foto (horizontal o vertical)");

                input = Console.ReadLine();
                Console.Clear();
                Menu(generica, input);
            }
        }
    }
}