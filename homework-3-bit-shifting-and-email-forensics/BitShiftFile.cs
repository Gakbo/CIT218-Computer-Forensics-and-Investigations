using System;
using System.IO;
using System.Text;

class BitShiftFile
{
    
    static string LogicalShiftHex(string text, int bits)
    {
        StringBuilder result = new StringBuilder();

        foreach (char c in text)
        {
            if (c == '\r' || c == '\n')
                continue;

            int b = c & 0xFF;                 
            int shifted = (b << bits) & 0xFF; 
            result.Append(shifted.ToString("X2"));
            result.Append(' ');
        }

        return result.ToString().TrimEnd();
    }

    static string CircularShiftHex(string text, int bits)
    {
        StringBuilder result = new StringBuilder();

        foreach (char c in text)
        {
            if (c == '\r' || c == '\n')
                continue;

            int b = c & 0xFF;
            int shifted = ((b << bits) | (b >> (8 - bits))) & 0xFF;
            result.Append(shifted.ToString("X2"));
            result.Append(' ');
        }

        return result.ToString().TrimEnd();
    }

    static void Main(string[] args)
    {
        if (args.Length != 1)
        {
            Console.WriteLine("Usage: BitShiftFile.exe [inputfile]");
            return;
        }

        string inputFile = args[0];

        if (!File.Exists(inputFile))
        {
            Console.WriteLine("Input file not found: " + inputFile);
            return;
        }

        string text = File.ReadAllText(inputFile, Encoding.UTF8);
        text = text.TrimEnd('\r', '\n');

        // Change this folder path to make it work on your device.

        const string OutputFolder = @"output";

        Directory.CreateDirectory(OutputFolder);

        string logicalOutputFile   = Path.Combine(OutputFolder, "logical_shift_output.txt");
        string circularOutputFile  = Path.Combine(OutputFolder, "circular_shift_output.txt");

        using (StreamWriter writer = new StreamWriter(logicalOutputFile, false, Encoding.UTF8))
        {
            for (int bits = 1; bits <= 7; bits++)
            {
                string logicalHex = LogicalShiftHex(text, bits);

                writer.WriteLine("Original Text : " + text);
                writer.WriteLine("Bits shifted  : " + bits);
                writer.WriteLine("Logical (hex) : " + logicalHex);
                writer.WriteLine();
            }
        }

        using (StreamWriter writer = new StreamWriter(circularOutputFile, false, Encoding.UTF8))
        {
            for (int bits = 1; bits <= 7; bits++)
            {
                string circularHex = CircularShiftHex(text, bits);

                writer.WriteLine("Original Text  : " + text);
                writer.WriteLine("Bits shifted   : " + bits);
                writer.WriteLine("Circular (hex) : " + circularHex);
                writer.WriteLine();
            }
        }

        Console.WriteLine("Bit shifting complete. Check output files in:");
        Console.WriteLine("  " + logicalOutputFile);
        Console.WriteLine("  " + circularOutputFile);
    }
}
