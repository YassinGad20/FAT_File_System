using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
    /// <summary>
    /// This Class As File Manager:-
    /// 1 - What Cluster Is Used
    /// 2 - What Cluster Is Empty
    /// 3 - How The File Moves
    /// 4 - Allocate Space
    /// 5 - Delete Space
    /// </summary>
    public class FatTableManager
    {
        private VirtualDisk disk;

        // FAT Array In Memory
        private int[] fat = new int[FsConstant.FAT_ENTRIES_COUNT];

        public FatTableManager(VirtualDisk virtualDisk)
        {
            disk = virtualDisk;

            // Read Fat From Disk And Save It On The Ram
            // Why Ram ? Because The Ram Is Faster Than Disk
            LoadFatFromDisk();
        }

        // LOAD FAT FROM DISK
        
        public void LoadFatFromDisk()
        {
            try
            {   // Create Byte Array
                byte[] fatBytes = new byte[
                    FsConstant.FAT_ENTRIES_COUNT *
                    FsConstant.FAT_ENTRY_SIZE
                ];
                // Pointer Inside Byte Array
                int byteIndex = 0;

                // Read clusters 1 -> 4
                for (int cluster = FsConstant.FAT_START_CLUSTER;
                     cluster <= FsConstant.FAT_END_CLUSTER;
                     cluster++)
                {
                    byte[] clusterData = disk.ReadCluster(cluster);

                    // Copy From ClusterData Start From 0 To FatBytes 1024 Bytes
                    Array.Copy(
                        clusterData,
                        0,
                        fatBytes,
                    byteIndex,
                        FsConstant.CLUSTER_SIZE
                    );
                    // Update Index
                    byteIndex += FsConstant.CLUSTER_SIZE;
                }

                // Convert bytes -> int[] (Disk Only Bytes , Fat Only Integers)
                for (int i = 0; i < FsConstant.FAT_ENTRIES_COUNT; i++)
                {
                    fat[i] = BitConverter.ToInt32(
                    fatBytes,
                        i * FsConstant.FAT_ENTRY_SIZE
                    );
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Load FAT Error: {ex.Message}");
            }
        }

        // SAVE FAT TO DISK
        public void FlushFatToDisk()
        {
            try
            {
                byte[] fatBytes = new byte[
                    FsConstant.FAT_ENTRIES_COUNT *
                    FsConstant.FAT_ENTRY_SIZE
                ];

                // Convert int[] -> bytes
                for (int i = 0; i < FsConstant.FAT_ENTRIES_COUNT; i++)
                {
                    byte[] entryBytes = BitConverter.GetBytes(fat[i]);

                    Array.Copy(
                        entryBytes,
                        0,
                    fatBytes,
                        i * FsConstant.FAT_ENTRY_SIZE,
                        FsConstant.FAT_ENTRY_SIZE
                    );
                }

                // Write clusters 1 -> 4 On The Disk
                int byteIndex = 0;

                for (int cluster = FsConstant.FAT_START_CLUSTER;
                     cluster <= FsConstant.FAT_END_CLUSTER;
                     cluster++)
                {
                    byte[] clusterData = new byte[FsConstant.CLUSTER_SIZE];

                    Array.Copy(
                        fatBytes,
                        byteIndex,
                        clusterData,
                    0,
                        FsConstant.CLUSTER_SIZE
                    );

                    disk.WriteCluster(cluster, clusterData);

                    byteIndex += FsConstant.CLUSTER_SIZE;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Flush FAT Error: {ex.Message}");
            }
        }

        
        // GET FAT ENTRY: Return Value Inside Fat
        public int GetFatEntry(int index)
        {
            ValidateFatIndex(index);

            return fat[index];
        }

  
        // SET FAT ENTRY: Edit Value Inside Fat
        public void SetFatEntry(int index, int value)
        {
            ValidateFatIndex(index);

            fat[index] = value;
        }

        
        // READ ALL FAT: Return All Fat
        public int[] ReadAllFat()
        {
            return fat;
        }

        // WRITE ALL FAT
        public void WriteAllFat(int[] entries)
        {
            if (entries.Length != FsConstant.FAT_ENTRIES_COUNT)
            {
                throw new ArgumentException("Invalid FAT size.");
            }

            fat = entries;
        }

        // FOLLOW CHAIN: Move Inside Series Of Clusters
        // 5 -> 9 -> 20 -> -1
        public List<int> FollowChain(int startCluster)
        {
            List<int> chain = new List<int>();

            int current = startCluster;

            while (current != -1)
            {
                chain.Add(current);

                current = fat[current];
            }

            return chain;
        }

        // ALLOCATE CHAIN: Allocaate New Space
        public int AllocateChain(int requiredClusters)
        {
            // Group All Free Clusters
            List<int> freeClusters = new List<int>();

            // Search for free clusters
            for (int i = FsConstant.CONTENT_START_CLUSTER;
                 i < FsConstant.CLUSTER_COUNT;
                 i++)
            {
                // If It Is Empty Add It When Reached Required Clusters Out Of  The Loop
                if (fat[i] == 0)
                {
                    freeClusters.Add(i);

                    if (freeClusters.Count == requiredClusters)
                        break;
                }
            }

            // Not enough free space
            if (freeClusters.Count < requiredClusters)
            {
                throw new Exception("Not enough free clusters.");
            }

            // Link clusters: Make The Cluster Invoke The Next Cluster By The Value 
            for (int i = 0; i < freeClusters.Count - 1; i++)
            {
                fat[freeClusters[i]] = freeClusters[i + 1];
            }

            // Last cluster = End Of Chain
            fat[freeClusters[freeClusters.Count - 1]] = -1;

            // Save The Fat On The Disk
            FlushFatToDisk();

            // Return The First Free Cluster To Start From It
            return freeClusters[0];
        }

     
        // FREE CHAIN: Delete A File By Make The Value Of Cluster = 0
        public void FreeChain(int startCluster)
        {
            int current = startCluster;

            while (current != -1)
            {
                int next = fat[current];

                fat[current] = 0;

                current = next;
            }

            FlushFatToDisk();
        }

        
        // VALIDATION
        private void ValidateFatIndex(int index)
        {
            if (index < 0 || index >= FsConstant.FAT_ENTRIES_COUNT)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    "Invalid FAT index."
                );
            }
        }
    }
}

