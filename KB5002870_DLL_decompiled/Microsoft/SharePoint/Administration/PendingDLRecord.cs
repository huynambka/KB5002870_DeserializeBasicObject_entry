using System;

namespace Microsoft.SharePoint.Administration;

internal struct PendingDLRecord
{
	public Guid SiteId;

	public Guid WebId;

	public string GroupName;

	public PendingDLRecord(Guid siteId, Guid webId, string groupName)
	{
		SiteId = siteId;
		WebId = webId;
		GroupName = groupName;
	}
}
