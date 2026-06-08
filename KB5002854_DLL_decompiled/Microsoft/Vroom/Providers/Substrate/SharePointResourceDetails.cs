using System;

namespace Microsoft.Vroom.Providers.Substrate;

public class SharePointResourceDetails
{
	public Guid UniqueId { get; set; }

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public Guid ListId { get; set; }
}
