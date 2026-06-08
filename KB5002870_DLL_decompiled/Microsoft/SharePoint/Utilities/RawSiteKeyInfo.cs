using System;

namespace Microsoft.SharePoint.Utilities;

internal class RawSiteKeyInfo
{
	public byte[] SiteKeyLocatorBytes { get; private set; }

	public Guid SiteId { get; private set; }

	public Guid TenantKeyId { get; private set; }

	public RawSiteKeyInfo(Guid siteId, byte[] siteKeyLocatorBytes, Guid tenantKeyId)
	{
		SiteId = siteId;
		SiteKeyLocatorBytes = siteKeyLocatorBytes;
		TenantKeyId = tenantKeyId;
	}
}
