using System;
using Microsoft.Vroom.ModelBinders;

namespace Microsoft.Vroom.Models.Keys;

internal class SiteKey
{
	public string HostName { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid WebId { get; private set; }

	[BindChildModel("pathKey")]
	public IPathKey PathKey { get; set; }

	public SiteKey(string hostName, Guid siteId, Guid webId)
	{
		HostName = hostName;
		SiteId = siteId;
		WebId = webId;
	}
}
