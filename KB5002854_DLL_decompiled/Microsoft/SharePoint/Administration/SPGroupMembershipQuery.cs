using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPGroupMembershipQuery
{
	public int GroupIdStart { get; set; }

	public int MemberIdStart { get; set; }

	internal SPSite Site { get; set; }

	public SPGroupMembershipQuery(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Site = site;
	}

	public SPGroupMembershipInfoCollection Execute()
	{
		return new SPGroupMembershipInfoCollection(this);
	}
}
