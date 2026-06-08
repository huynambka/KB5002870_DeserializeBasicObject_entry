using System;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPGroupQuery
{
	public int GroupIdStart { get; set; }

	internal SPSite Site { get; set; }

	public SPGroupQuery(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		Site = site;
	}

	public SPGroupInfoCollection Execute()
	{
		return new SPGroupInfoCollection(this);
	}
}
