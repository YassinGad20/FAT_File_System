using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
    public class VirtualDisk
    {
        private const int ClusterSize = 1024;
        private const int TotalClusters = 1024;
        private const int DiskSize = ClusterSize * TotalClusters;

        // Object Manage The File That Can Read , Write And Move Inside
        private FileStream diskStream;

        // Open The Disk Or Create It If It Does'nt Exist
        public void Initialize(string path , bool createIfMissing = true)
        {
            try
            {
                if (!File.Exists(path))
                {
                    if (!createIfMissing)
                        throw new FileNotFoundException();
                    diskStream = new FileStream(
                        path,
                        FileMode.Create,
                        FileAccess.ReadWrite

                    );
                    diskStream.SetLength(DiskSize);
                    diskStream.Flush();
                }
                else
                {
                    diskStream = new FileStream(
                        path,
                        FileMode.Open,
                        FileAccess.ReadWrite

                    );
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Disk Initialization Error:{ex.Message}");
            }
        }

        public byte[] ReadCluster(int ClusterNumber)
        {
            ValidateCluster(ClusterNumber);

            byte[] buffer = new byte[ClusterSize];

            try
            {
                long offset = ClusterNumber * ClusterSize;
                diskStream.Seek(offset, SeekOrigin.Begin);
                int byteeRead = diskStream.Read(buffer, 0, ClusterSize);

                if (byteeRead != ClusterSize)
                    throw new IOException("Failed To Read Full Cluster");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Read Error: {ex.Message}");
            }
            return buffer;
        }

        public void WriteCluster(int clusterNumber, byte[] data)
        {
            ValidateCluster(clusterNumber);

            if (data.Length != ClusterSize)
                throw new ArgumentException("Data must be exactly 1024 bytes.");

            try
            {
                long offset = clusterNumber * ClusterSize;

                diskStream.Seek(offset, SeekOrigin.Begin);

                diskStream.Write(data, 0, ClusterSize);

                diskStream.Flush();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Write error: {ex.Message}");
            }
        }

        public long GetDiskSize()
        {
            return diskStream.Length;
        }

        public void CloseDisk()
        {
            try
            {
                diskStream?.Flush();
                diskStream?.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Close error: {ex.Message}");
            }
        }

        private void ValidateCluster(int ClusterNumber)
        {
            if (ClusterNumber < 0 || ClusterNumber >= TotalClusters)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(ClusterNumber),
                    "Cluster Number Must Be Between 0 And 1023"
                );
            }
        }

    }
}
