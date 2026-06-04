using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model
{
    public sealed class FileNode
    {
        public string Path { get; set; }
        public string Name { get; set; }
        public bool IsDirectory { get; set; }

        public ObservableCollection<FileNode> Children { get; set; } = new();
        public FileNode(string path, string name, bool isDir) 
        {
            Path = path;
            Name = name;
            IsDirectory = isDir;
        }
    }
}
