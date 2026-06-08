using System;

namespace Microsoft.FileServices;

internal class CompositeDriveId
{
	public Guid ListId { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid WebId { get; private set; }

	public CompositeDriveId(Guid siteId, Guid webId, Guid listId)
	{
		SiteId = siteId;
		WebId = webId;
		ListId = listId;
	}
}
