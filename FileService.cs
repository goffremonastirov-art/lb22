using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextEditor.Model.Services.Interfaces;

namespace TextEditor.Model.Services
{
    public class ContextFileParser : IContextFileParser
    {
        public (string, List<KeyValuePair<ContextClue, string?>>) ParseContextFile(
            string raw, IEnumerable<ContextClue> clues, Trie trie)
        {
            StringBuilder sb = new StringBuilder();
            int offset = 0;
            int lastRawPosition = 0;
            int rawOffset = 0;

            List<KeyValuePair<ContextClue, string?>> cluesAndDefinitions = new();

            foreach(ContextClue clue in clues)
            {
                sb.Append(raw.Substring(rawOffset, clue.Position.Index - rawOffset));
                sb.Append(clue.TextValue);
                rawOffset = clue.Position.Index + clue.Position.Length;

                var pos = clue.Position;

                pos.Index -= offset;
                pos.Length = clue.TextValue.Length;

                lastRawPosition = clue.Position.Index + clue.Position.Length;

                clue.Position = pos;

                offset += clue.ClueTag.Length + 3 + clue.TextValue.Length + (clue.ClueTag.Length + 2 - clue.TextValue.Length);

                cluesAndDefinitions.Add(new(clue, trie.GetDefinitionFor(clue.ClueTag)));
            }
            // append here
            if (cluesAndDefinitions.Count > 0)
            {
                sb.Append(raw.Substring(lastRawPosition));
            }
            else sb.Append(raw);

            return (sb.ToString(), cluesAndDefinitions);
        }
    }
}
