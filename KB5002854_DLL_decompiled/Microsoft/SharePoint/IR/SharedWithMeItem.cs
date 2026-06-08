using System;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.IR;

internal class SharedWithMeItem
{
	[JsonProperty]
	public Guid SiteId { get; set; }

	[JsonProperty]
	public Guid WebId { get; set; }

	[JsonProperty]
	public Guid UniqueId { get; set; }

	[JsonProperty]
	public DateTime DateRemoved { get; set; }
}
