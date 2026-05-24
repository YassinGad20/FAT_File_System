using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FAT_File_System
{
   public static class Converter
    {
        public static byte [] StringToBytes(string text)
        {
            return Encoding.ASCII.GetBytes(text);
        }
        public static string BytesToString(byte[] data)
        {
            return Encoding.ASCII.GetString(data);
        }
    }
}
