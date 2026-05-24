using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
    public class DirectoryEntry
    {
        public string Name { get; set; }

        public byte Attribute { get; set; }

        public int FirstCluster { get; set; }

        public int FileSize { get; set; }
    
    // Convert Entry To 32 Bytes
    public byte[] ToBytes()
        {
            byte[] data = new byte[32];

            // Name = 11 bytes (8 For Name 3 For Ext)
            byte[] nameBytes = Encoding.ASCII.GetBytes(
                  DirectoryManager.FormatNameTo8Dot3(Name)

            );
            Array.Copy(nameBytes, 0, data, 0, 11);

            // Attribute
            data[11] = Attribute;

            // First Cluster
            Array.Copy(
                BitConverter.GetBytes(FirstCluster),
                0,
                data,
                12,
                4
            );

            // File Size
            Array.Copy(
                BitConverter.GetBytes(FileSize),
                0,
                data,
                16,
                4
            );
            return data;
        }
        // Convert 32 Bytes To Entry
        public static DirectoryEntry FromBytes(byte[] data)
        {
            // Empty Entry
            if (data[0] == 0x00)
                return null;

            DirectoryEntry entry = new DirectoryEntry();

            // NAME
            byte[] nameBytes = new byte[11];

            Array.Copy(data, 0, nameBytes, 0, 11);

            entry.Name = DirectoryManager.Parse8Dot3Name(
                Encoding.ASCII.GetString(nameBytes)
            );

            // ATTRIBUTE
            entry.Attribute = data[11];

            // FIRST CLUSTER
            entry.FirstCluster = BitConverter.ToInt32(data, 12);

            // FILE SIZE
            entry.FileSize = BitConverter.ToInt32(data, 16);

            return entry;
        }
    }
}
