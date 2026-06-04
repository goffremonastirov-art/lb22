using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model.Services.Interfaces
{
    public interface IFileService
    {
        /// <summary>
        /// Returns direct files and directories
        /// </summary>
        /// <param name="dirPath"></param>
        /// <param name="depth"></param>
        /// <returns></returns>
        Task<(string[], string[])> GetChildrenAsync(string dirPath);
        StreamReader OpenFile(string filePath);
        Task WriteAndSaveAsync(string raw, string path);
    }
}
