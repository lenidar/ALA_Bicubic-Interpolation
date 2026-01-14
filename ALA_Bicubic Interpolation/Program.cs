using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace ALA_Bicubic_Interpolation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //C:\Users\Lenidar\OneDrive\Pictures\Laspona_College.jpg
            string imagePath = "";
            Bitmap bmp = null;
            Bitmap bmpCubic = null;
            float aspectRatio = 0f;
            float scale = 0f;
            string uInput = "";
            int temp = 0;
            float targetX = 0f;
            float targetY = 0f;
            float scaleX = 0f;
            float scaleY = 0f;
            int[] xCoords = new int[4];
            int[] yCoords = new int[4];

            int[,,] pixelMap = null;
            int[,,] pixelMapCubic = null;

            Console.Write("Please input path to image: ");
            imagePath = Console.ReadLine();

            bmp = new Bitmap(imagePath);
            pixelMap = new int[bmp.Height, bmp.Width, 3];

            // maps individual pixels to editable int array
            for (int y = 0; y < pixelMap.GetLength(0); y++)
            {
                for (int x = 0; x < pixelMap.GetLength(1); x++)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    pixelMap[y, x, 0] = pixel.R;
                    pixelMap[y, x, 1] = pixel.G;
                    pixelMap[y, x, 2] = pixel.B;
                }
            }

            while (true)
            {
                Console.Write("Please input the percentage of how the image would be scaled?\n" +
                    "No value less than 10 please. Pleasen note that this is in %: ");
                uInput = Console.ReadLine();
                if (int.TryParse(uInput, out temp))
                    if (temp >= 10)
                        break;
            }

            scale = (float)temp / 100;
            aspectRatio = (float)bmp.Width / (float)bmp.Height;

            bmpCubic = new Bitmap((int)Math.Floor((decimal)bmp.Width * (decimal)scale), (int)Math.Floor((decimal)bmp.Height * (decimal)scale));
            pixelMapCubic = new int[(int)Math.Floor((decimal)bmp.Width * (decimal)scale), (int)Math.Floor((decimal)bmp.Height * (decimal)scale), 3];


            Console.WriteLine($"Original image size is : {bmp.Width} x {bmp.Height}");
            Console.WriteLine($"Aspect ratio of original image is : {aspectRatio}");
            Console.WriteLine($"New image size is : {bmpCubic.Width} x {bmpCubic.Height}");

            // Bilinear Interpolation

            scaleX = ((float)bmp.Width / (float)bmpCubic.Width);
            scaleY = ((float)bmp.Height / (float)bmpCubic.Height);

            for (int x = 0; x < pixelMapCubic.GetLength(0); x++)
            {
                for (int y = 0; y < pixelMapCubic.GetLength(1); y++)
                {
                    // calculate original pixel counterpart
                    targetX = (float)x * scaleX;
                    targetY = (float)y * scaleY;

                    for (int c = 0; c < pixelMapCubic.GetLength(2); c++)
                    {
                        // 4 neightbor pixels coordinates
                        xCoords[1] = (int)targetX;
                        yCoords[1] = (int)targetY;

                        // this makes sure it doesnt go outside the original pixels
                        xCoords[0] = Math.Max(xCoords[1] - 1, 0);
                        yCoords[0] = Math.Max(yCoords[1] - 1, 0);

                        xCoords[2] = Math.Min(xCoords[1] + 1, bmp.Width - 1);
                        yCoords[2] = Math.Min(yCoords[1] + 1, bmp.Height - 1);

                        xCoords[3] = Math.Min(xCoords[1] + 2, bmp.Width - 1);
                        yCoords[3] = Math.Min(yCoords[1] + 2, bmp.Height - 1);

                        // weights
                        float dx = targetX - xCoords[1];
                        float dy = targetY - yCoords[1];

                        float[] rows = new float[4];

                        for (int a = 0; a < yCoords.Length; a++)
                        {
                            rows[a] = Cubic(pixelMap[yCoords[a],xCoords[0],c], pixelMap[yCoords[a], xCoords[1], c]
                                , pixelMap[yCoords[a], xCoords[2], c], pixelMap[yCoords[a], xCoords[3], c], dx);
                        }

                        // Vertical blend
                        pixelMapCubic[x, y, c] = (byte)Cubic(rows[0], rows[1], rows[2], rows[3], dy);
                    }

                    bmpCubic.SetPixel(x, y, Color.FromArgb(pixelMapCubic[x, y, 0], pixelMapCubic[x, y, 1], pixelMapCubic[x, y, 2]));
                }
            }

            bmpCubic.Save($"Cubic_{scale * 100}.jpg");
            Console.WriteLine("Done!");
            Console.ReadKey();
        }

        /// <summary>
        /// This is the cubic kernel
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <param name="c"></param>
        /// <param name="d"></param>
        /// <param name="t"></param>
        /// <returns></returns>
        private static float Cubic(float a, float b, float c, float d, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;

            // The .5f here is a weight. It is the weight on how much you want the outer
            // pixels to affect the inner pixels
            // All the constants are weights depending how much you want their counterparts to matter
            return 0.5f * (
                2f * b +
                (-a + c) * t +
                (2f * a - 5f * b + 4f * c - d) * t2 +
                (-a + 3f * b - 3f * c + d) * t3
            );
        }

    }
}
