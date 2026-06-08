using System;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing.WebControls;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class VariationsRootLandingRunTime : WebControl
{
	protected override void Render(HtmlTextWriter output)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		if (!SPUtility.IsDesignTimeRender())
		{
			bool spawnedHierarchies = false;
			string siteUrl = SPContext.Current.Site.Url;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Expected O, but got Unknown
				SPSite val = new SPSite(siteUrl);
				try
				{
					using VariationSettings variationSettings = VariationSettingsFactory.CreateVariationSettings(val);
					spawnedHierarchies = variationSettings.SpawnedLabels.Count > 0;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			});
			if (spawnedHierarchies)
			{
				SPUtility.TransferToErrorPage(Resources.GetString("VariationsRootErrorNoAppropriateSite"));
			}
			else
			{
				SPUtility.TransferToErrorPage(Resources.GetString("VariationsRootErrorNoSpawnedSites"));
			}
		}
		base.Render(output);
	}
}
