using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
    public class DirectoryManager
    {
        private VirtualDisk disk;

        private FatTableManager fatManager;

        public DirectoryManager(
            VirtualDisk virtualDisk,
            FatTableManager fatTableManager
        )
        {
            disk = virtualDisk;

            fatManager = fatTableManager;
        }

        // READ DIRECTORY
        public List<DirectoryEntry> ReadDirectory(int startCluster)
        {
            List<DirectoryEntry> entries =
                new List<DirectoryEntry>();

            // Follow directory chain
            List<int> chain =
                fatManager.FollowChain(startCluster);

            foreach (int cluster in chain)
            {
                byte[] clusterData =
                    disk.ReadCluster(cluster);

                // Each entry = 32 bytes
                for (int offset = 0;
                     offset < FsConstant.CLUSTER_SIZE;
                     offset += 32)
                {
                    byte[] entryBytes = new byte[32];

                    Array.Copy(
                        clusterData,
                        offset,
                        entryBytes,
                        0,
                        32
                    );

                    DirectoryEntry entry =
                        DirectoryEntry.FromBytes(entryBytes);

                    if (entry != null)
                    {
                        entries.Add(entry);
                    }
                }
            }

            return entries;
        }

        // FIND DIRECTORY ENTRY
        public DirectoryEntry FindDirectoryEntry(
            int startCluster,
            string name
        )
        {
            List<DirectoryEntry> entries =
                ReadDirectory(startCluster);

            string formattedName =
                FormatNameTo8Dot3(name);

            foreach (DirectoryEntry entry in entries)
            {
                if (
                    FormatNameTo8Dot3(entry.Name)
                    ==
                    formattedName
                )
                {
                    return entry;
                }
            }

            return null;
        }

        // ADD DIRECTORY ENTRY
        public void AddDirectoryEntry(
            int startCluster,
            DirectoryEntry newEntry
        )
        {
            List<int> chain =
                fatManager.FollowChain(startCluster);

            foreach (int cluster in chain)
            {
                byte[] clusterData =
                    disk.ReadCluster(cluster);

                // Search free slot
                for (int offset = 0;
                     offset < FsConstant.CLUSTER_SIZE;
                     offset += 32)
                {
                    if (clusterData[offset] == 0x00)
                    {
                        byte[] entryBytes =
                            newEntry.ToBytes();

                        Array.Copy(
                            entryBytes,
                            0,
                            clusterData,
                            offset,
                            32
                        );

                        disk.WriteCluster(
                            cluster,
                            clusterData
                        );

                        return;
                    }
                }
            }

            // No free slot
            // Allocate new cluster

            int newCluster =
                fatManager.AllocateChain(1);

            // Find last cluster
            int lastCluster =
                chain[chain.Count - 1];

            fatManager.SetFatEntry(
                lastCluster,
                newCluster
            );

            fatManager.SetFatEntry(
                newCluster,
                -1
            );

            fatManager.FlushFatToDisk();

            // Create empty cluster
            byte[] newClusterData =
                new byte[FsConstant.CLUSTER_SIZE];

            // Add first entry
            byte[] newEntryBytes =
                newEntry.ToBytes();

            Array.Copy(
                newEntryBytes,
                0,
                newClusterData,
                0,
                32
            );

            disk.WriteCluster(
                newCluster,
                newClusterData
            );
        }

        // REMOVE DIRECTORY ENTRY
        public void RemoveDirectoryEntry(
            int startCluster,
            string name
        )
        {
            List<int> chain =
                fatManager.FollowChain(startCluster);

            string formattedName =
                FormatNameTo8Dot3(name);

            foreach (int cluster in chain)
            {
                byte[] clusterData =
                    disk.ReadCluster(cluster);

                for (int offset = 0;
                     offset < FsConstant.CLUSTER_SIZE;
                     offset += 32)
                {
                    byte[] entryBytes =
                        new byte[32];

                    Array.Copy(
                        clusterData,
                        offset,
                        entryBytes,
                        0,
                        32
                    );

                    DirectoryEntry entry =
                        DirectoryEntry.FromBytes(entryBytes);

                    if (entry == null)
                        continue;

                    if (
                        FormatNameTo8Dot3(entry.Name)
                        ==
                        formattedName
                    )
                    {
                        // Free file clusters
                        fatManager.FreeChain(
                            entry.FirstCluster
                        );

                        // Clear entry
                        clusterData[offset] = 0x00;

                        disk.WriteCluster(
                            cluster,
                            clusterData
                        );

                        return;
                    }
                }
            }
        }

        // FORMAT 8.3 NAME
        public static string FormatNameTo8Dot3(
            string name
        )
        {
            name = name.ToUpper();

            string[] parts = name.Split('.');

            string fileName =
                parts[0]
                .PadRight(8)
                .Substring(0, 8);

            string extension = "";

            if (parts.Length > 1)
            {
                extension =
                    parts[1]
                    .PadRight(3)
                    .Substring(0, 3);
            }

            return fileName + extension;
        }

        // PARSE 8.3 NAME
        public static string Parse8Dot3Name(
            string rawName
        )
        {
            string name =
                rawName.Substring(0, 8).Trim();

            string extension =
                rawName.Substring(8, 3).Trim();

            if (extension.Length > 0)
            {
                return $"{name}.{extension}";
            }

            return name;
        }
    }
}

