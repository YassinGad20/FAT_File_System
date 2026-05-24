using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
    class SuperblockManager
    {
        private VirtualDisk disk;

        public SuperblockManager(VirtualDisk disk)
        {
            this.disk = disk;
        }

        public byte[] ReadSuperblock()
        {
            return disk.ReadCluster(FsConstant.SUPERBLOCK_CLUSTER);
        }

        public void WriteSuperblock(byte[] data)
        {
            disk.WriteCluster(FsConstant.SUPERBLOCK_CLUSTER, data);
        }
    }
}
