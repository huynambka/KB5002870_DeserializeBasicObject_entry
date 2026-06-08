using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Publishing.Navigation;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SiteNavigationSettingsWriter : SiteNavigationSettings
{
	private SPSite site;

	public new bool NavigationEnabled
	{
		get
		{
			return base.NavigationEnabled;
		}
		set
		{
			if (NavigationEnabled != value)
			{
				CommonUtilities.SetBooleanProperty(site.RootWeb.AllProperties, "EnableNavigation", value);
			}
		}
	}

	public new bool SecurityTrimmingEnabled
	{
		get
		{
			return base.SecurityTrimmingEnabled;
		}
		set
		{
			if (SecurityTrimmingEnabled != value)
			{
				CommonUtilities.SetBooleanProperty(site.RootWeb.AllProperties, "EnableSecurityTrimming", value);
			}
		}
	}

	public new bool AudienceTargetingEnabled
	{
		get
		{
			return base.AudienceTargetingEnabled;
		}
		set
		{
			if (AudienceTargetingEnabled != value)
			{
				CommonUtilities.SetBooleanProperty(site.RootWeb.AllProperties, "EnableAudienceTargeting", value);
			}
		}
	}

	public SiteNavigationSettingsWriter(SPSite site)
		: base(site)
	{
		this.site = site;
	}

	public void Update()
	{
		site.RootWeb.Update();
	}
}
