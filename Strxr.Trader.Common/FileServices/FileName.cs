using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.FileServices
{
    public  class FileName
    {
        private string fullPath;

        public FileName(string path)
        {
            fullPath = path;
        }

        public string FullName
        {
            get { return fullPath; }
        }

        public string? FileNameOnly
        {
            get { return Path.GetFileName(fullPath); }
        }

        public string? DirectoryName
        {
            get { return Path.GetDirectoryName(fullPath); }
        }

        public static List<FileName> GetFilesFromFolder(string path)
        {
            var retVal = new List<FileName>();
            if (Directory.Exists(path))
            {
                retVal.AddRange(Directory.GetFiles(path, "*.csv").Select(file => new FileName(file)));
            }
            return retVal;
        }
    }
}
