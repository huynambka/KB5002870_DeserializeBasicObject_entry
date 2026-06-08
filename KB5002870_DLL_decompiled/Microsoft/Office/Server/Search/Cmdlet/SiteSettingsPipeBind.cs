using System;
using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SiteSettingsPipeBind : SPCmdletPipeBind<SiteSettings>
{
	private Guid siteId;

	private SearchServiceApplication searchApp;

	private SiteSettings pipedObject;

	public SiteSettingsPipeBind(string siteId)
	{
		this.siteId = Guid.Parse(siteId);
	}

	public SiteSettingsPipeBind(SiteSettings inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(SiteSettings siteSettings)
	{
		siteId = siteSettings.SiteId;
		pipedObject = siteSettings;
	}

	public override SiteSettings Read()
	{
		return pipedObject;
	}

	public SiteSettings Read(SPSite site)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		pipedObject = new SiteSettings(site);
		siteId = site.ID;
		return pipedObject;
	}

	public SiteSettings Read(SiteSettingsPipeBind siteSettingsPipeBind, Guid tenantId, SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		if (pipedObject != null)
		{
			return pipedObject;
		}
		searchApp = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind).Read();
		if ((SPPersistedObject)(object)searchApp == (SPPersistedObject)null)
		{
			throw new InvalidOperationException(StringResourceManager.GetString((LocStringId)2056));
		}
		siteId = siteSettingsPipeBind.siteId;
		return new SiteSettings(tenantId, siteId, searchApp);
	}
}
