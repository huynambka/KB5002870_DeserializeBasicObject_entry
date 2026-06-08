using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetUpgradableObject(typeof(SPWebApplication))]
internal class SPWebApplicationSequence : SPSequence
{
	private SPWebApplication m_webApp;

	private SPWebApplication WebApplication
	{
		get
		{
			if (m_webApp == null)
			{
				m_webApp = base.UpgradableObject as SPWebApplication;
			}
			return m_webApp;
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			SPService sPService = WebApplication.Parent as SPService;
			if (sPService != null && sPService.NeedsUpgradeOutOfCompatibilityRange)
			{
				return false;
			}
			return base.CanUpgrade;
		}
	}

	public override void AddNextLevelObjects()
	{
		bool flag = false;
		base.AddNextLevelObjects();
		base.Log.DebugTag(2459674u, string.Format(CultureInfo.InvariantCulture, "Web application [{0}] has {1} IisSettings object", new object[2]
		{
			WebApplication,
			WebApplication.IisSettings.Count
		}));
		foreach (SPIisSettings value in WebApplication.IisSettings.Values)
		{
			int instanceId = value.PreferredInstanceId;
			SPIisWebSite sPIisWebSite = null;
			try
			{
				base.Log.DebugTag(2459675u, string.Format(CultureInfo.InvariantCulture, "Searching for sites with Server Comment = {0}", new object[1] { value.ServerComment }));
				if (SPIisWebSite.LookupByServerComment(value.ServerComment, out instanceId))
				{
					sPIisWebSite = new SPIisWebSite(instanceId);
					flag = true;
				}
				else if (WebApplication is SPAdministrationWebApplication)
				{
					base.Log.DebugTag(2459676u, string.Format(CultureInfo.InvariantCulture, "Searching for sites with previous version admin site name [{0}]", new object[1] { SPConstants.AdminSiteNamePreviousVersion }));
					if (SPIisWebSite.LookupByServerComment(SPConstants.AdminSiteNamePreviousVersion, out instanceId))
					{
						base.Log.DebugTag(2459677u, string.Format(CultureInfo.InvariantCulture, "Adding a iis web site object with instance Id = [{0}]", new object[1] { instanceId }));
						sPIisWebSite = new SPIisWebSite(instanceId);
						flag = true;
					}
				}
				else
				{
					base.Log.DebugTag(2459678u, string.Format(CultureInfo.InvariantCulture, "Cannot find any iis web site with Server Comment = [{0}]", new object[1] { value.ServerComment }));
					instanceId = value.PreferredInstanceId;
					sPIisWebSite = new SPIisWebSite(instanceId);
					if (sPIisWebSite.Exists)
					{
						base.Log.DebugTag(2459679u, string.Format(CultureInfo.InvariantCulture, "But we find an iis web site matching the preferred instance id = [{0}]", new object[1] { instanceId }));
						flag = true;
					}
				}
				if (flag && sPIisWebSite != null)
				{
					base.Log.DebugTag(2459680u, string.Format(CultureInfo.InvariantCulture, "Adding a iis web site object with instance Id = [{0}]", new object[1] { instanceId }));
					sPIisWebSite.UpgradeContext[typeof(SPWebApplication)] = WebApplication;
					base.HierarchyManager.AddNextLevelObject(WebApplication, sPIisWebSite);
				}
				else
				{
					base.Log.DebugTag(2459681u, string.Format(CultureInfo.InvariantCulture, "Not adding iis web site object with instance Id = [{0}] since it does not appear to exist.", new object[1] { instanceId }));
				}
			}
			finally
			{
				sPIisWebSite?.Dispose();
			}
		}
	}
}
