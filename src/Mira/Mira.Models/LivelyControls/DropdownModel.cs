using Newtonsoft.Json;

namespace Mira.Models.LivelyControls
{
    public class DropdownModel : ControlModel, IDropdownItem
    {
        [JsonProperty("value")]
        public int Value { get; set; }

        [JsonProperty("items")]
        public string[] Items { get; set; }

        public DropdownModel() : base("dropdown") { }
    }
}
