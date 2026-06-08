using System;

namespace Microsoft.SharePoint.Sharing;

internal class SPAllowDenyItem : IEquatable<SPAllowDenyItem>
{
	public Guid SiteIdGuid { get; set; }

	public string DomainName { get; set; }

	public bool Equals(SPAllowDenyItem item)
	{
		if (item != null)
		{
			if (SiteIdGuid == item.SiteIdGuid)
			{
				return string.Equals(DomainName, item.DomainName, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}
}
