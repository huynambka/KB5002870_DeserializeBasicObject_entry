using System;

namespace Microsoft.Vroom.Helpers;

[Serializable]
public class SharePointItem
{
	[JsonCachePropertyName(PropertyName = "sp")]
	public string SitePath { get; set; }

	[JsonCachePropertyName(PropertyName = "fu")]
	public string FileUrl { get; set; }

	[JsonCachePropertyName(PropertyName = "si")]
	public string SiteId { get; set; }

	[JsonCachePropertyName(PropertyName = "ui")]
	public string UniqueId { get; set; }

	[JsonCachePropertyName(PropertyName = "wi")]
	public string WebId { get; set; }
}
