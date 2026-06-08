namespace Microsoft.Office.Server.Search.Internal.Protocols.SharePoint2006;

internal static class SiteDataManager
{
	internal static SiteDataImpl CreateSiteData(WssVersions protocolVersion, CProtocolHelper protocolHelper)
	{
		return protocolVersion switch
		{
			WssVersions.STS_VERSION_V4 => new SiteDataImplForSTS_VERSION_V4(protocolHelper), 
			WssVersions.STS_VERSION_V5 => new SiteDataImplForSTS_VERSION_V5(protocolHelper), 
			_ => new SiteDataImpl(protocolHelper), 
		};
	}
}
