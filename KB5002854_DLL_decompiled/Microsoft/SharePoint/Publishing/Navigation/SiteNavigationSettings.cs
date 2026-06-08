using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteNavigationSettings
{
	internal const string PropNamePrefix = "SNS__";

	internal const string PropNameEnableNavigation = "EnableNavigation";

	internal const string PropNameEnableSecurityTrimming = "EnableSecurityTrimming";

	internal const string PropNameEnableAudienceTargeting = "EnableAudienceTargeting";

	private bool navigationEnabled;

	private bool securityTrimmingEnabled;

	private bool audienceTargetingEnabled;

	public bool NavigationEnabled => navigationEnabled;

	public bool SecurityTrimmingEnabled => securityTrimmingEnabled;

	public bool AudienceTargetingEnabled => audienceTargetingEnabled;

	private SiteNavigationSettings()
	{
	}

	internal SiteNavigationSettings(SPSite site)
	{
		Hashtable allProperties = site.RootWeb.AllProperties;
		navigationEnabled = CommonUtilities.GetBooleanProperty(allProperties, "EnableNavigation", defaultValue: true);
		securityTrimmingEnabled = CommonUtilities.GetBooleanProperty(allProperties, "EnableSecurityTrimming", defaultValue: true);
		audienceTargetingEnabled = CommonUtilities.GetBooleanProperty(allProperties, "EnableAudienceTargeting", defaultValue: true);
	}

	public static SiteNavigationSettings GetSiteNavigationSettings(SPSite site)
	{
		SiteNavigationSettings siteNavigationSettings = null;
		ICacheManager manager = CacheManagerFactory.GetManager(site);
		siteNavigationSettings = manager.RootWebItemCache["SNS__" + site.ID.ToString()] as SiteNavigationSettings;
		if (siteNavigationSettings == null)
		{
			SPSite site2 = null;
			try
			{
				site2 = manager.ObjectFactory.SuperReaderSite;
				siteNavigationSettings = new SiteNavigationSettings(site2);
				manager.RootWebItemCache["SNS__" + site.ID.ToString()] = siteNavigationSettings;
			}
			finally
			{
				CachedObjectFactoryUtils.DisposeOfContextSiteIfNecessary(site2);
			}
		}
		return siteNavigationSettings;
	}
}
