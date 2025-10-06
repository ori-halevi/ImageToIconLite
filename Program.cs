using System.Drawing;
using System.Drawing.Imaging;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Drawing.Image;

// Enable ANSI escape sequences (colors)
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8; // הוסף את זה

void WriteHeader(string title)
{
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("===================================");
    Console.WriteLine($"     {title}");
    Console.WriteLine("===================================");
    Console.ResetColor();
}

void WriteError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("✖ " + message);
    Console.ResetColor();
}

void WriteSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("✔ " + message);
    Console.ResetColor();
}

void WriteInfo(string message)
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("➤ " + message);
    Console.ResetColor();
}

// Main app
WriteHeader("Ori's Image to Icon Tool");

Console.Write("Enter the full path to the image file:\n> ");
string imagePath = Console.ReadLine()?.Trim('"') ?? string.Empty;

if (!File.Exists(imagePath))
{
    WriteError("The file does not exist.");
    return;
}

Console.WriteLine();
WriteInfo("Choose the icon size:");
Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine(@"
  [1] 16x16
  [2] 32x32
  [3] 48x48
  [4] 64x64
  [5] 128x128
  [6] 256x256");
Console.ResetColor();
Console.Write("Your choice:\n> ");
string? choice = Console.ReadLine();

int size = choice switch
{
    "1" => 16,
    "2" => 32,
    "3" => 48,
    "4" => 64,
    "5" => 128,
    "6" => 256,
    _ => 0
};

if (size == 0)
{
    WriteError("Invalid choice.");
    return;
}

try
{
    using var originalImage = Image.FromFile(imagePath);
    using var resized = ResizeImageKeepAspect(originalImage, size, size);

    string outputPath = Path.ChangeExtension(imagePath, ".ico");

    using var fs = new FileStream(outputPath, FileMode.Create);
    SaveIcon(resized, fs);

    Console.WriteLine();
    WriteSuccess($"Icon successfully saved to:");
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine(outputPath);
    Console.ResetColor();
}
catch (Exception ex)
{
    WriteError("Unexpected error: " + ex.Message);
}

// Resize image while preserving aspect ratio
Bitmap ResizeImageKeepAspect(Image image, int maxWidth, int maxHeight)
{
    double ratioX = (double)maxWidth / image.Width;
    double ratioY = (double)maxHeight / image.Height;
    double ratio = Math.Min(ratioX, ratioY);

    int newWidth = (int)(image.Width * ratio);
    int newHeight = (int)(image.Height * ratio);

    var result = new Bitmap(maxWidth, maxHeight);
    using var graphics = Graphics.FromImage(result);
    graphics.Clear(Color.Transparent);
    graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

    // center the image
    int x = (maxWidth - newWidth) / 2;
    int y = (maxHeight - newHeight) / 2;
    graphics.DrawImage(image, x, y, newWidth, newHeight);

    return result;
}

// Convert Bitmap to .ico format and save to stream
void SaveIcon(Bitmap image, Stream output)
{
    using var ms = new MemoryStream();
    image.Save(ms, ImageFormat.Png);
    byte[] pngData = ms.ToArray();

    using var bw = new BinaryWriter(output);
    bw.Write((short)0);           // Reserved
    bw.Write((short)1);           // Image type (1 = icon)
    bw.Write((short)1);           // Number of images

    bw.Write((byte)image.Width);  // Width
    bw.Write((byte)image.Height); // Height
    bw.Write((byte)0);            // Color palette
    bw.Write((byte)0);            // Reserved
    bw.Write((short)1);           // Color planes
    bw.Write((short)32);          // Bits per pixel
    bw.Write(pngData.Length);     // Image size
    bw.Write(22);                 // Offset to image data

    bw.Write(pngData);
}
