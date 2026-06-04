using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model.Status
{
    public sealed class AppStatus
    {
        public Status Status { get; set; }
        public double TotalKbUsed { get; set; }
    }
}
