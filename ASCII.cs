using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.ImgHash;
using Emgu.CV.Ocl;
using Emgu.CV.Reg;
using Emgu.CV.Structure;
using System.Drawing;
using System.Text;

//Note: EmguCV itu package NuGet Visual Studio harus diinstal dulu packagenya

namespace ASCII
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ambil file gambar dan setup
            Mat imageMat = CvInvoke.Imread("D:\\Visual Studio Files\\ASCII\\ASCII\\Images\\20240409_160856.jpg");
            Mat finalMat = new Mat();
            Mat GrayMat = new Mat();

            int resizeScale = 16;

            //Ubah ukuran gambar
            CvInvoke.Resize(imageMat, finalMat, new Size(imageMat.Width / resizeScale, imageMat.Height / (resizeScale * 2)));


            StringBuilder sb = new StringBuilder();
            Array data = finalMat.GetData();
            byte[,,] pixels = (byte[,,])data; //Warna
            //byte[,] pixels = (byte[,])data; //Abu-abu
            byte b, g, r;
            Console.CursorVisible = false;

            //Karakter yang aku pakai (Eksklusif buat window aku)
            string s = " `.,:;!|uO#M$@`"; //Biasanya pakai " .:-=+*#%@"

            //Render frame
            for (int i = 0; i < finalMat.Height; i++)
            {
                for(int j = 0; j < finalMat.Width; j++)
                {
                    //ASCII grayscale

                    /*
                    double character = (pixels[i, j] / 255.0) * (s.Length - 1);
                    sb.Append(s[(int)character]);
                    */
                    
                    //Dengan warna
                    b = pixels[i, j, 0];
                    g = pixels[i, j, 1];
                    r = pixels[i, j, 2];

                    sb.Append($"\u001b[38;2;{r};{g};{b}m");
                    sb.Append("@");
                }

                //Akhir baris di gambar (Biar teksnya gak memanjang ke samping terus)
                sb.Append("\n");
            }

            //Tulis di console
            Console.Write(sb.ToString());
            Console.ReadKey();
        }
    }
}
