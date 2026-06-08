using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Microsoft.Vroom.Helpers;

[JsonConverter(typeof(StringEnumConverter))]
public enum DocumentContainerType
{
	OneDrive,
	Group,
	Site,
	Mail
}
