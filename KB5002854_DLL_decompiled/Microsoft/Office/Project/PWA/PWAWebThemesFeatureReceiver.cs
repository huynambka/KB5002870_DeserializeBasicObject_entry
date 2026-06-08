using System;
using System.Security.Permissions;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.PWA;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class PWAWebThemesFeatureReceiver : SPFeatureReceiver
{
	public override void FeatureActivated(SPFeatureReceiverProperties properties)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(2396865u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAWebThemesFeatureReceiver: Entering FeatureActivated");
		if ((int)properties.Definition.Scope != 3)
		{
			ULS.SendTraceTag(2396866u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAWebThemesFeatureReceiver: Feature definition scope was unexpected: {0}", ((object)properties.Definition.Scope).ToString());
			return;
		}
		SPWeb val = (SPWeb)properties.Feature.Parent;
		if (val == null)
		{
			ULS.SendTraceTag(2396867u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAPagesFeatureEventHandler: Cannot obtain web object.");
			return;
		}
		ActivatePWAThemes(val);
		ApplyPWAWebDefaultTheme(val);
		ULS.SendTraceTag(2396868u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAWebThemesFeatureReceiver: Leaving FeatureActivated");
	}

	private void ActivatePWAThemes(SPWeb web)
	{
		Guid guid = new Guid("A094B7E6-C302-431B-9E03-879F14F2557D");
		if (web.Site.Features[guid] == null)
		{
			ULS.SendTraceTag(2396869u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "Enabling feature PWAThemesFeaturesId with ID={0} at the site collection first", guid);
			web.Site.Features.Add(guid);
		}
		else
		{
			ULS.SendTraceTag(2396870u, ULSCat.msoulscat_PS_ProjectServerProvisioning, ULSTraceLevel.Medium, "PWAThemesFeatureId feature already actiavated with ID={0} on the site collection", guid);
		}
	}

	private static void ApplyPWAWebDefaultTheme(SPWeb web)
	{
		//IL_0057: Expected O, but got Unknown
		ULS.SendTraceTag(2396871u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAWebThemesFeatureReceiver: Entering ApplyPWADefaultTheme");
		try
		{
			SPFile pWAThemeFile = GetPWAThemeFile(web.Site.RootWeb);
			if (pWAThemeFile != null)
			{
				ULS.SendTraceTag(2396872u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAWebThemesFeatureReceiver: Found pwadefault.spcolor theme, applying it....");
				SPTheme val = SPTheme.Open("PWADefault", pWAThemeFile);
				val.ApplyTo(web, true);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(2396873u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.High, "PWAWebThemesFeatureReceiver: Failed to apply pwa default theme. {0}.", ((Exception)(object)ex2).Message);
		}
		ULS.SendTraceTag(2396874u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Medium, "PWAWebThemesFeatureReceiver: Leaving ApplyPWADefaultTheme");
	}

	private static SPFile GetPWAThemeFile(SPWeb rootWeb)
	{
		SPFile file = rootWeb.GetFile(SPUrlUtility.CombineUrl("_catalogs/theme/", SPUrlUtility.CombineUrl(SPUtility.CurrentThemeFolderName, "pwadefault.spcolor")));
		if (file == null || !file.Exists)
		{
			ULS.SendTraceTag(2396875u, ULSCat.msoulscat_PS_ProjectWebAccess, ULSTraceLevel.Monitorable, "PWAWebThemesFeatureReceiver: Cannot find default theme pwadefault.spcolor in site collection'ss theme catalog");
			return null;
		}
		return file;
	}
}
