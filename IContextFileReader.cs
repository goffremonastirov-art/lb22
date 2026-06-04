using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextEditor.Model.Services.Interfaces;

namespace TextEditor.Model.Services
{
    public class ContextHelpReader : IContextHelpReader
    {
        public async Task<Trie> ReadContextCluesDefinitionsAsync(string clueLookupPath)
        {
            using var reader = new StreamReader(clueLookupPath);

            List<(string, string)> cluesAndDefinitions = new();


            string? line;

            while ((line = await reader.ReadLineAsync()) != null) 
            {
                string clue = line.Substring(0, line.IndexOf('='));

                cluesAndDefinitions.Add((clue, line.Substring(clue.Length + 1)));
            }

            reader.Close();
            return new Trie(cluesAndDefinitions);
        }
    }
}
