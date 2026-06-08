namespace Microsoft.SharePoint.Portal.Search.PortalCrawl;

public struct _PortalSite
{
	public string strSiteId;

	public string strPortalUrl;

	public string strPortalUrlLastModified;

	public int iLocale;

	public string strSiteName;

	public string strApplicationId;

	public string strPartitionId;

	public static bool operator !=(_PortalSite p1, _PortalSite p2)
	{
		return !(p1 == p2);
	}

	public static bool operator ==(_PortalSite p1, _PortalSite p2)
	{
		if (p1.iLocale != p2.iLocale || p1.strPortalUrl != p2.strPortalUrl || p1.strPortalUrlLastModified != p2.strPortalUrlLastModified || p1.strSiteId != p2.strSiteId || p1.strApplicationId != p2.strApplicationId || p1.strPartitionId != p2.strPartitionId || p1.strSiteName != p2.strSiteName)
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
		return this == (_PortalSite)obj;
	}
}
