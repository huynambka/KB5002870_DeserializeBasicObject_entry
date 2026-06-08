using System;

namespace Microsoft.SharePoint.Portal.Search.PortalCrawl;

public struct _PortalItem
{
	public string ID;

	public DateTime LastModified;

	public static bool operator !=(_PortalItem p1, _PortalItem p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(_PortalItem p1, _PortalItem p2)
	{
		if (p1.ID != p2.ID || p1.LastModified != p2.LastModified)
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public override bool Equals(object obj)
	{
		return this == (_PortalItem)obj;
	}
}
