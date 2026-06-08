using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class Resource
{
	public string Id { get; set; }

	[JsonCachePropertyName(PropertyName = "fe")]
	public string FileExtension { get; set; }

	[JsonCachePropertyName(PropertyName = "fs")]
	public long FileSize { get; set; }

	[JsonCachePropertyName(PropertyName = "vi")]
	public Visualization Visualization { get; set; }

	[JsonCachePropertyName(PropertyName = "sp")]
	public SharePointItem SharePointItem { get; set; }
}
