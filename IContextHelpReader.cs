using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TextEditor.Model.Services.Interfaces;

namespace TextEditor.Model.Services
{
    public sealed class FileService : IFileService
    {
        public FileService() { }

        public Task<(string[], string[])> GetChildrenAsync(string dirPath)
        {
            return Task.Run<(string[], string[])>(() => 
            {
                return (Directory.GetFiles(dirPath), Directory.GetDirectories(dirPath));
            });
        }
         
        public StreamReader OpenFile(string filePath)
        {
            return File.OpenText(filePath);
        }

        public async Task WriteAndSaveAsync(string raw, string path)
        {
            var stream = File.Create(path);

            using var writer = new StreamWriter(stream);

            await writer.WriteAsync(raw);

            await writer.FlushAsync();

            writer.Close();
        }
    }
}
