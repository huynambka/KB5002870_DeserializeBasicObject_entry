using System;

namespace Microsoft.Office.Server.Search.Query.Http;

public class SearchScope
{
	public Guid PartitionId { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid WebId { get; private set; }

	public SearchScope(Guid partitionId, Guid siteId, Guid webId)
	{
		if (partitionId == Guid.Empty)
		{
			throw new ArgumentException("partitionId must not be empty");
		}
		PartitionId = partitionId;
		SiteId = siteId;
		WebId = webId;
	}
}
