using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class UsedFileItem
{
	public string Id { get; set; }

	[JsonCachePropertyName(PropertyName = "rv")]
	public ResourceVisualization ResourceVisualization { get; set; }

	[JsonCachePropertyName(PropertyName = "rr")]
	public ResourceReference ResourceReference { get; set; }

	[JsonCachePropertyName(PropertyName = "lu")]
	public LastUsed LastUsed { get; set; }

	[JsonCachePropertyName(PropertyName = "re")]
	public Resource Resource { get; set; }
}
