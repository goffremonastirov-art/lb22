using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextEditor.Model.Services.Interfaces
{
    public interface ISettingsLoaderService
    {
        Task<ApplicationSettings> LoadAsync(string configPath);
        Task SaveAsync(ApplicationSettings settings, string configPath);
    }
}
