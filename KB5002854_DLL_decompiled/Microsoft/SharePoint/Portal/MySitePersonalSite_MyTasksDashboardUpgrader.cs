using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
internal sealed class MySitePersonalSite_MyTasksDashboardUpgrader : MySiteUpgraderBase
{
	private static Guid _MyTasksDashboardFeatureGuid = new Guid("89D1184C-8191-4303-A430-7A24291531C9");

	internal void MySite_MyTasksDashboardUpgrade(SPSite site)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		base.Log.InfoTag(2467976u, "Begin MySite_MyTasksDashboardUpgrade() [SPSite Url=" + site.RootWeb.Url + "]");
		foreach (SPWeb item in (SPBaseCollection)site.AllWebs)
		{
			SPWeb val = item;
			if (val.WebTemplateId == MySiteConstants.MySitePersonalWebTemplateId)
			{
				base.Log.InfoTag(2467977u, "Begin MySite_MyTasksDashboardUpgrade() [SPWeb Url=" + val.Url + "]");
				try
				{
					AddMyTasksDashboardFeature(val);
					val.Update();
				}
				finally
				{
					val.Close();
				}
				base.Log.InfoTag(2467978u, "End MySite_MyTasksDashboardUpgrade() [SPWeb Url=" + val.Url + "]");
			}
		}
		base.Log.InfoTag(2467979u, "End MySite_MyTasksDashboardUpgrade() [SPSite Url=" + site.RootWeb.Url + "]");
	}

	private void AddMyTasksDashboardFeature(SPWeb web)
	{
		ReactivateFeature(web.Features, _MyTasksDashboardFeatureGuid, addIfMissing: true);
	}
}
