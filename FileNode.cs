using System;
using System.Text.Json.Serialization;


namespace TextEditor.Model
{
    [JsonSerializable(typeof(ApplicationSettings))]
    public sealed class ApplicationSettings
    {
        public double FontSize { get; set; }
        public string Language { get; set; }

        public ApplicationSettings() 
        {
        }
        public ApplicationSettings(double fontSize, string lang)
        {
            FontSize = fontSize;
            Language = lang;
        }
    }
}
