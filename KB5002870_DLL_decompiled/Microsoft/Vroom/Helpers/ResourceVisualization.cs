using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class ResourceVisualization
{
	[JsonCachePropertyName(PropertyName = "ti")]
	public string Title { get; set; }

	[JsonCachePropertyName(PropertyName = "ty")]
	public string Type { get; set; }

	[JsonCachePropertyName(PropertyName = "mt")]
	public string MediaType { get; set; }

	[JsonCachePropertyName(PropertyName = "pi")]
	public string PreviewImageUrl { get; set; }

	[JsonCachePropertyName(PropertyName = "pt")]
	public string PreviewText { get; set; }

	[JsonCachePropertyName(PropertyName = "cw")]
	public string ContainerWebUrl { get; set; }

	[JsonCachePropertyName(PropertyName = "ct")]
	public string ContainerType { get; set; }

	[JsonCachePropertyName(PropertyName = "cd")]
	public string ContainerDisplayName { get; set; }
}
