using BinaryKits.Zpl.Viewer.ElementDrawers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SkiaSharp;

namespace BinaryKits.Zpl.Viewer.UnitTest
{
    [TestClass]
    public class RecallGraphicDrawerTest
    {
        // 16 x 8 dots, all black
        private const string DownloadBox = "~DGR:BOX.GRF,16,2,FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF";

        // 8 x 2 dots, the first row starts with a black dot and the second row with a white one
        private const string DownloadCheckerboard = "~DGR:CHECK.GRF,2,1,AA55";

        [TestMethod]
        [DataRow("^FO10,20^XGR:BOX.GRF,1,1^FS", 10, 20, 26, 28)]
        [DataRow("^FO10,20^XGR:BOX.GRF^FS", 10, 20, 26, 28)]
        [DataRow("^FO10,20^XGR:BOX.GRF,0,0^FS", 10, 20, 26, 28)]
        [DataRow("^FO10,20^XGR:BOX.GRF,4,4^FS", 10, 20, 74, 52)]
        [DataRow("^FO10,20^XGR:BOX.GRF,3,2^FS", 10, 20, 58, 36)]
        [DataRow("^FT10,60^XGR:BOX.GRF,3,2^FS", 10, 44, 58, 60)]
        [DataRow("^FT10,20^XGR:BOX.GRF,4,4^FS", 10, 0, 74, 32)]
        public void MagnificationFactors_ScaleTheGraphic(string field, int left, int top, int right, int bottom)
        {
            using SKBitmap label = Draw($"{DownloadBox}^XA{field}^XZ");

            Assert.AreEqual(new SKRectI(left, top, right, bottom), GetBlackBounds(label));
        }

        [TestMethod]
        public void MagnificationFactors_KeepTheDotsSharp()
        {
            using SKBitmap label = Draw($"{DownloadCheckerboard}^XA^FO0,0^XGR:CHECK.GRF,4,3^FS^XZ");

            for (int y = 0; y < 2 * 3; y++)
            {
                for (int x = 0; x < 8 * 4; x++)
                {
                    bool isBlackDot = (x / 4 + y / 3) % 2 == 0;
                    Assert.AreEqual(isBlackDot ? SKColors.Black : SKColors.White, label.GetPixel(x, y), $"Pixel {x},{y}");
                }
            }
        }

        [TestMethod]
        public void MagnificationFactors_MoveTheNextDefaultPosition()
        {
            using SKBitmap label = Draw($"{DownloadBox}^XA^FO10,20^XGR:BOX.GRF,3,2^FS^FT^XGR:BOX.GRF,1,1^FS^XZ");

            // the second graphic starts where the first one ends: 10 + 16 * 3
            Assert.AreEqual(new SKRectI(10, 20, 74, 36), GetBlackBounds(label));
        }

        private static SKBitmap Draw(string zpl)
        {
            IPrinterStorage printerStorage = new PrinterStorage();
            var analyzeInfo = new ZplAnalyzer(printerStorage).Analyze(zpl);
            DrawerOptions options = new() { OpaqueBackground = true };
            byte[] png = new ZplElementDrawer(printerStorage, options).Draw(analyzeInfo.LabelInfos[0].ZplElements, 20, 20, 8);

            return SKBitmap.Decode(png);
        }

        private static SKRectI GetBlackBounds(SKBitmap bitmap)
        {
            SKRectI bounds = SKRectI.Empty;
            for (int y = 0; y < bitmap.Height; y++)
            {
                for (int x = 0; x < bitmap.Width; x++)
                {
                    if (bitmap.GetPixel(x, y) == SKColors.Black)
                    {
                        SKRectI dot = SKRectI.Create(x, y, 1, 1);
                        bounds = bounds.IsEmpty ? dot : SKRectI.Union(bounds, dot);
                    }
                }
            }

            return bounds;
        }
    }
}
