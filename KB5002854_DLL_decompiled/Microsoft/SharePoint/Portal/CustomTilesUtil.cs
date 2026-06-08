using System;
using System.Collections.Generic;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Audience;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.Online.BOX.Shell.Hybrid;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Portal;

internal static class CustomTilesUtil
{
	internal const string customTilesPropertyName = "CustomTilesListHostUrl";

	private const string tileOrderID = "b9a5c9c6-e6a4-424a-afa5-37cc8b7960fe";

	private const string iconUrlID = "9bd7dd6c-fc0c-4e3f-a6cb-2d98594ef0c4";

	private const string urlID = "07f93bbb-f1ba-4776-8184-6f1feaf6132b";

	private const string audiencesID = "e2de7733-505b-485f-a710-0e4777826918";

	private const string tileSwitchID = "d8f8b585-f644-4135-9847-c5b3482e87a2";

	private static Guid iconUrlGUID = new Guid("9bd7dd6c-fc0c-4e3f-a6cb-2d98594ef0c4");

	private static Guid urlGUID = new Guid("07f93bbb-f1ba-4776-8184-6f1feaf6132b");

	private static Guid audiencesGUID = new Guid("e2de7733-505b-485f-a710-0e4777826918");

	private static Guid tileSwitchGUID = new Guid("d8f8b585-f644-4135-9847-c5b3482e87a2");

	internal static void TryAddCustomTileAppDataItems(List<AppDataHybrid> appDataItems)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		string url = string.Empty;
		if (!TryGetCustomTilesListHostUrl(out url))
		{
			return;
		}
		SPListItemCollection customTilesData = GetCustomTilesData(url);
		if (customTilesData == null || ((SPBaseCollection)customTilesData).Count == 0)
		{
			return;
		}
		try
		{
			foreach (SPListItem item in (SPBaseCollection)customTilesData)
			{
				SPListItem val = item;
				if ((val[audiencesGUID] == null || AudienceManager.IsCurrentUserInAudienceOf(val[audiencesGUID].ToString(), showUntargetedAudience: true)) && (!((SPItem)val).Fields.Contains(tileSwitchGUID) || val[tileSwitchGUID] == null || val[tileSwitchGUID].ToString() == "True"))
				{
					Uri uri = new Uri(new SPFieldUrlValue(val[urlGUID].ToString()).Url);
					Uri uri2 = new Uri(new SPFieldUrlValue(val[iconUrlGUID].ToString()).Url);
					Uri uri3 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri, (SPUrlZone?)ServerApplication.CurrentUrlZone);
					Uri uri4 = SPFarm.Local.AlternateUrlCollections.RebaseUriWithAlternateUri(uri2, (SPUrlZone?)ServerApplication.CurrentUrlZone);
					appDataItems.Add(GenerateAppDataItem("", ((SPItem)val)["Title"].ToString(), uri3.ToString(), null, uri4.ToString()));
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17379610u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "CustomTilesUtil.TryAddCustomTileAppDataItems failed with exception '{0}'", ex);
		}
	}

	internal static SPListItemCollection GetCustomTilesData(string url)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("GetCustomTilesData", TaggingUtilities.ReserveTag(17379611u), TaggingUtilities.ReserveTag(17379612u), TaggingUtilities.ReserveTag(17379613u), (SPLogType)0))
		{
			try
			{
				SPSite val = new SPSite(url);
				try
				{
					SPWeb val2 = val.OpenWeb();
					try
					{
						SPList val3 = val2.Lists["Custom Tiles"];
						SPQuery val4 = new SPQuery();
						val4.Query = "<OrderBy><FieldRef ID='{b9a5c9c6-e6a4-424a-afa5-37cc8b7960fe}' Ascending='TRUE' /></OrderBy>";
						val4.ViewFields = "<FieldRef Name='Title' /><FieldRef ID='{b9a5c9c6-e6a4-424a-afa5-37cc8b7960fe}' /><FieldRef ID='{07f93bbb-f1ba-4776-8184-6f1feaf6132b}' /><FieldRef ID='{9bd7dd6c-fc0c-4e3f-a6cb-2d98594ef0c4}' /><FieldRef ID='{e2de7733-505b-485f-a710-0e4777826918}' /><FieldRef ID='{d8f8b585-f644-4135-9847-c5b3482e87a2}' />";
						val4.ViewFieldsOnly = true;
						return val3.GetItems(val4);
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(17379614u, ULSCat.msoulscat_SPS_UserProfiles, ex, "Exception thrown while getting custom tiles data from {0}", url);
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17379615u), ex);
			}
		}
		return null;
	}

	internal static bool TryGetCustomTilesListHostUrl(out string url)
	{
		url = string.Empty;
		if (SPContext.Current == null)
		{
			return false;
		}
		SPSite site = SPContext.Current.Site;
		if (site.SiteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(site.SiteSubscription);
			if (settings.TryGetProperty("CustomTilesListHostUrl", ref url))
			{
				return url.Length > 0;
			}
		}
		url = (((SPPersistedObject)site.WebApplication).Properties.ContainsKey("CustomTilesListHostUrl") ? ((SPPersistedObject)site.WebApplication).Properties["CustomTilesListHostUrl"].ToString() : string.Empty);
		return url.Length > 0;
	}

	internal static AppDataHybrid GenerateAppDataItem(string Id = null, string Title = null, string Url = null, string FontIconCss = null, string IconFullUrl = null, string BackgroundColor = "#0072c6", AppTileSizeHybrid Size = AppTileSizeHybrid.Medium)
	{
		AppDataHybrid appDataHybrid = new AppDataHybrid();
		appDataHybrid.Id = Id;
		appDataHybrid.Title = Title;
		appDataHybrid.LaunchFullUrl = Url;
		appDataHybrid.FontIconCss = FontIconCss;
		appDataHybrid.IconFullUrl = IconFullUrl;
		appDataHybrid.BackgroundColor = BackgroundColor;
		appDataHybrid.Size = Size;
		return appDataHybrid;
	}
}
