using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class ResourceReference
{
	[JsonCachePropertyName(PropertyName = "wu")]
	public string WebUrl { get; set; }

	public string Id { get; set; }

	[JsonCachePropertyName(PropertyName = "ty")]
	public string Type { get; set; }
}
