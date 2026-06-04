using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model.Services.Interfaces
{
    public interface IContextFileParser
    {
        (string, List<KeyValuePair<ContextClue, string?>>) ParseContextFile(
            string raw, IEnumerable<ContextClue> clues, Trie trie);
    }
}
