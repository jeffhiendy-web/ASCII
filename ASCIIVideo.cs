using Emgu.CV;
using Emgu.CV.Structure;
using Emgu.CV.Superres;
using SFML.Audio;
using SFML.Graphics;
using SFML.Graphics.Glsl;
using SFML.System;
using SFML.Window;
using System.Collections.Concurrent;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Drawing;
using System.Text;

//Pakai package SFML.NET, EmguCV dari Package NuGet di Visual Studio

namespace ASCIIVideo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ambil file dan setup
            string fileName = "D:\\Visual Studio Files\\ASCIIVideo\\ASCIIVideo\\Videos\\VideoTest.mp4"; //Contoh file
            VideoCapture video = new VideoCapture(fileName);

            Mat frame = new Mat();
            Mat resizedFrame = new Mat();

            int resizeRatio = 4;
            List<(string, double)> frames = new List<(string, double)>();
            int width = video.Width / resizeRatio;
            int height = video.Height / (resizeRatio * 2);

            

            //Cek kalau file ada dihapus (Biar bisa bikin file)
            if (File.Exists("D:\\Visual Studio Files\\ASCIIVideo\\ASCIIVideo\\Videos\\audio.wav"))
            {
                File.Delete("D:\\Visual Studio Files\\ASCIIVideo\\ASCIIVideo\\Videos\\audio.wav");
            }

            //Ekstrak audio ke file (Perlu install FFmpeg dari website (Bukan NuGet package))
            Process audioProcess = new Process();
            audioProcess.StartInfo.FileName = @"D:\FFmpeg\bin\ffmpeg.exe";
            audioProcess.StartInfo.Arguments =
                $"-i \"{fileName}\" " +
                "-vn " +
                "-f wav " +
                "\"D:\\Visual Studio Files\\ASCIIVideo\\ASCIIVideo\\Videos\\audio.wav\"";

            audioProcess.StartInfo.CreateNoWindow = true;
            audioProcess.StartInfo.RedirectStandardError = true;
            audioProcess.StartInfo.UseShellExecute = false;
            audioProcess.StartInfo.RedirectStandardOutput = true;
            audioProcess.Start();
            audioProcess.BeginErrorReadLine();
            audioProcess.WaitForExit();

            //Ambil file audionya
            SoundBuffer buffer = new SoundBuffer("D:\\Visual Studio Files\\ASCIIVideo\\ASCIIVideo\\Videos\\audio.wav");

            //Bagian bikin frame
            Task.Run(() =>
            {
                //Setup
                bool generateFrames = true;
                string[] frameRow = new string[width];
                Size size = new Size(width, height);
                byte[,,] frameData;

                //Bikin array dan objek di dalamnya buat baris frame
                StringBuilder[] CharSb = new StringBuilder[height];

                for (int i = 0; i < height; i++)
                {
                    CharSb[i] = new StringBuilder();
                }

                //Ambil frame sampai video habis dengan kondisi (Jumlah frame di bawah 5)
                while (generateFrames)
                {
                    if (frames.Count < 5) //Check jumlah frame biar gak makan banyak memori
                    {
                        //Ambil frame, ubah ukurannya, lalu kirim ke array buat diproses
                        frame = video.QueryFrame();
                        CvInvoke.Resize(frame, resizedFrame, size);
                        frameData = (byte[,,])resizedFrame.GetData();

                        //Proses baris di frame secara parallel biar proses frame makin cepat
                        Parallel.For(0, height, i =>
                        {
                            //Inisialisasi warna awal baris
                            int b = -1;
                            int g = -1;
                            int r = -1;
                            int B, G, R;

                            //Dijalanin dari awal sampai ke akhir baris di frame
                            for (int j = 0; j < width; j++)
                            {
                                //Ambil warna piksel
                                B = frameData[i, j, 0];
                                G = frameData[i, j, 1];
                                R = frameData[i, j, 2];

                                if (R != r || G != g || B != b) //Ubah warna teks kalau warna piksel berubah
                                {
                                    CharSb[i].Append($"\u001b[38;2;{R};{G};{B}m");

                                    r = R;
                                    g = G;
                                    b = B;
                                }

                                //Tambahin karakter
                                CharSb[i].Append("@");
                            }

                            //Tambahin ke daftar baris frame terus hapus teks biar gak merusak frame berikutnya
                            frameRow[i] = $"{CharSb[i]}\n";
                            CharSb[i].Clear();
                        });

                        //Masukin ke daftar frame (Nanti teks framenya diambil dari sini buat dirender)
                        frames.Add((string.Concat(frameRow), video.Get(Emgu.CV.CvEnum.CapProp.PosMsec)));
                    }
                }

            });

            //Ketik apapun di keyboard buat jalanin
            Console.ReadKey();

            //Setup lagi (Pakai StreamWriter buat performa)
            StreamWriter writer = new StreamWriter(
                Console.OpenStandardOutput(),
                new UTF8Encoding(false),
                (1024 * 1024) * 4
            );

            writer.AutoFlush = false;
            Console.CursorVisible = false;

            //Buat mainin audio
            Sound soundPlayer = new Sound(buffer);
            bool playVideo = false;

            (string, double) renderFrame;
            string frameRender;
            double audioTimestamp = 0; //Timestamp audio diset di 0 karena awal video

            //Render
            while (frames.Count > 0)
            {
                if (audioTimestamp <= soundPlayer.PlayingOffset.AsMilliseconds()) //Cek timestamp audio biar audio pas sama video
                {
                    //Biar selalu gambar frame baru dari ujung console (Buat performa)
                    Console.SetCursorPosition(0, 0);

                    //Ambil index pertama frame (Yaitu index 0)
                    renderFrame = frames[0];
                    frames.RemoveAt(0);

                    //Render frame (Timestampnya buat sinkronisasi audio)
                    frameRender = renderFrame.Item1;
                    audioTimestamp = renderFrame.Item2;
                    writer.Write(frameRender);
                    writer.Flush();
                }

                if (!playVideo) //Mainin audio HANYA di awal video
                {
                    soundPlayer.Play();
                    playVideo = true;
                }
            }
        }
    }
}
