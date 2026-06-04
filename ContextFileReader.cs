using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model
{
    public struct ContextPosition
    {
        public int Index { get; set; }
        public int Length { get; set; }

        public ContextPosition()
        {
            
        }
        public ContextPosition(int ind, int len)
        {
            Index = ind;
            Length = len;
        }
    }
}
