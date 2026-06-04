using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model
{
    public class ContextClue
    {
        public string ClueTag { get; set; }
        public string TextValue { get; set; }

        public ContextPosition Position { get; set; }

        public ContextClue(string clueTag, string textVal, int index)
        {
            ClueTag = clueTag;
            TextValue = textVal;
            Position = new ContextPosition(index, clueTag.Length + 2 + TextValue.Length + clueTag.Length + 3);
        }
    }
}
