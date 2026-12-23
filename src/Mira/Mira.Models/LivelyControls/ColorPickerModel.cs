using Newtonsoft.Json;

namespace Mira.Models.LivelyControls
{
    public class ColorPickerModel : ControlModel
    {
        [JsonProperty("value")]
        public string Value { get; set; }

        public ColorPickerModel() : base("color") { }
    }
}
