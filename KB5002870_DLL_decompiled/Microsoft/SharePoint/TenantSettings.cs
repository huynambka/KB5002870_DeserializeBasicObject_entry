using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "{E9A11C41-0667-4C14-A4A5-E0D6CF67F6FA}", IsBeta = true)]
public sealed class TenantSettings
{
	private const string TenantSettings_Key = "TenantSettings_Key";

	private SPSite m_site;

	[ClientCallable]
	public static TenantSettings Current
	{
		get
		{
			TenantSettings tenantSettings = SPThreadContext.Items["TenantSettings_Key"] as TenantSettings;
			if (tenantSettings == null)
			{
				tenantSettings = new TenantSettings(SPContext.Current.Site);
				SPThreadContext.Items["TenantSettings_Key"] = tenantSettings;
			}
			return tenantSettings;
		}
	}

	[ClientCallable]
	public string CorporateCatalogUrl
	{
		get
		{
			SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(m_site);
			string result = null;
			if (settings.HostSiteFullUrl != null)
			{
				result = settings.HostSiteFullUrl.ToString();
			}
			return result;
		}
	}

	private TenantSettings(SPSite site)
	{
		m_site = site;
	}
}
