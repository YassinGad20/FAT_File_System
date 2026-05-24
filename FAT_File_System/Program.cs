using FAT_File_System;
using System.Text;

class Program
{
    static void Main()
    {
        VirtualDisk disk = new VirtualDisk();

        disk.Initialize("disk.bin");

        byte[] data = new byte[1024];

        string text = "HELLO FAT FILE SYSTEM";

        byte[] textBytes =
            Encoding.ASCII.GetBytes(text);

        Array.Copy(
            textBytes,
            data,
            textBytes.Length
        );

        // Write to cluster 6
        disk.WriteCluster(6, data);

        Console.WriteLine(
            "Data Written To Cluster 6"
        );

        // Read cluster 6
        byte[] readData =
            disk.ReadCluster(6);

        string result =
            Encoding.ASCII.GetString(readData);

        Console.WriteLine(
            $"Read Data: {result}"
        );

        disk.CloseDisk();
    }
}