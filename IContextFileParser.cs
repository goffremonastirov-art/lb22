using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TextEditor.Model.Services.Interfaces;

namespace TextEditor.Model.Services
{
    public class ContextFileReader : IContextFileReader
    {
        public IEnumerable<ContextClue> ParseContextFile(string raw)
        {
            var matches = Regex.Matches(raw, @"(?<!\\)<.+\<\/.+>");

            List<ContextClue> clues = new List<ContextClue>();
            foreach (Match match in matches)
            {
                var clue = GetContextClue(match);

                if (clue != null)
                {
                    clues.Add(clue);
                }
            }
            return clues;
        }

        private ContextClue? GetContextClue(Match matchRaw)
        {
            string match = matchRaw.Value;

            int open = match.IndexOf('<');
            int close = match.IndexOf('>');

            string tag = match.Substring(open + 1, close - open - 1);

            int lastOpen = match.LastIndexOf("</");
            int lastClose = match.LastIndexOf('>');

            string textValue = match.Substring(close + 1, lastOpen - close - 1);


            if (match.Substring(lastOpen + 2, lastClose - lastOpen - 2) != tag)
            {
                return null;
            }

            return new ContextClue(tag, textValue, matchRaw.Index);
        }
    }
}
