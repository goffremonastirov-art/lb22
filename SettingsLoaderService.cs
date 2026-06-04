using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model.Services.Interfaces
{
    public interface IContextFileReader
    {
        IEnumerable<ContextClue> ParseContextFile(string raw);
    }
}
