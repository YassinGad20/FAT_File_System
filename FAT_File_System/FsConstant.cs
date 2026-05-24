using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
    class FsConstant
    {
        public const int CLUSTER_SIZE = 1024;

        public const int CLUSTER_COUNT = 1024;

        public const int SUPERBLOCK_CLUSTER = 0;

        public const int FAT_START_CLUSTER = 1;

        public const int FAT_END_CLUSTER = 4;

        public const int ROOT_DIR_FIRST_CLUSTER = 5;

        public const int CONTENT_START_CLUSTER = 6;

        public const int FAT_ENTRY_SIZE = 4;

        public const int FAT_ENTRIES_COUNT = 1024;

    }
}
