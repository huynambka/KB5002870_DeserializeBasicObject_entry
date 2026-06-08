using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPHubSiteData
{
	private class HubSiteData
	{
		public string themeKey { get; set; }

		public string name { get; set; }

		public string url { get; set; }

		public string logoUrl { get; set; }

		public bool usesMetadataNavigation { get; set; }

		public List<SPWeb.SerializableNavigationNode> navigation { get; set; }

		public Guid siteDesignId { get; set; }

		public HubSiteData(SPHubSite hubSite, SPWeb web)
		{
			if (!string.IsNullOrEmpty(web.ThemedCssFolderUrl))
			{
				string[] array = web.ThemedCssFolderUrl.Split('/');
				themeKey = array[array.Length - 1];
			}
			name = hubSite.Title ?? web.Title;
			url = hubSite.SiteUrl ?? web.Url;
			string text = (SPKillSwitch.IsActivated(SPHubSite.DefaultNoHubLogoKillSwitch, "2/5/2018", "Hubs default to no logo") ? web.SiteLogoUrl : null);
			logoUrl = hubSite.LogoUrl ?? text;
			usesMetadataNavigation = web.Site.Features[s_guidPublishingFeatureId] != null;
			if (!usesMetadataNavigation)
			{
				navigation = web.GetSerializableNavigationNodeStructure(1002, 3)?.Children;
			}
			siteDesignId = hubSite.SiteDesignId;
		}
	}

	private const string GET_HUBSITES_BY_ID_API = "/_api/web/HubSiteData";

	private const string GET_REQUEST = "GET";

	private const string APPLICATION_JSON = "application/json";

	private const string HubSiteListServerRelativeUrl = "_catalogs/hubsite";

	private static Guid s_guidPublishingFeatureId = new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA");

	internal static string ToJson(SPWeb web, bool forceRefresh)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		if (web.Site.HubSiteId == Guid.Empty)
		{
			return null;
		}
		SPFile hubSiteFile = GetHubSiteFile(web, forceRefresh);
		if (hubSiteFile == null || !hubSiteFile.Exists)
		{
			return null;
		}
		if (hubSiteFile.Length >= 32768)
		{
			ULS.SendTraceTag(34927445u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "HubSite data of %d bytes over the maximum limit.", hubSiteFile.Length);
			return null;
		}
		using Stream stream = hubSiteFile.OpenBinaryStream();
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		return streamReader.ReadToEnd();
	}

	private static string GetHubSiteFileName(SPWeb web)
	{
		return web.Site.HubSiteId.ToString() + ".json";
	}

	private static string GetHubSiteListUrl(SPWeb web)
	{
		return SPUrlUtility.CombineUrl(web.Site.ServerRelativeUrl, "_catalogs/hubsite");
	}

	private static string GetHubSiteFileFullName(SPWeb web)
	{
		return SPUrlUtility.CombineUrl(GetHubSiteListUrl(web), GetHubSiteFileName(web));
	}

	private static SPFile GetHubSiteFile(SPWeb web, bool forceRefresh)
	{
		string hubSiteFileFullName = GetHubSiteFileFullName(web);
		SPFile sPFile = null;
		try
		{
			if (!forceRefresh)
			{
				sPFile = web.Site.RootWeb.GetFile(hubSiteFileFullName);
			}
		}
		catch (FileNotFoundException)
		{
		}
		if (sPFile == null || !sPFile.Exists || sPFile.TimeLastModified < DateTime.UtcNow.AddHours(-1.0))
		{
			sPFile = null;
			if (RetrieveHubSiteData(web))
			{
				sPFile = web.Site.RootWeb.GetFile(hubSiteFileFullName);
			}
		}
		if (sPFile != null && web.Site.RootWeb.ID != web.ID)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ApplyThemeAndBorder))
			{
				SyncHubSiteTheme(web.Site.RootWeb, web, alreadyElevated: false);
			}
		}
		return sPFile;
	}

	internal static bool RetrieveHubSiteData(SPWeb web, SPHubSite hubSite = null)
	{
		SPReliabilityMonitor monitor = new SPReliabilityMonitor("HubSiteData.RetrieveHubSiteData", TaggingUtilities.ReserveTag(23475332u), TaggingUtilities.ReserveTag(23475333u), TaggingUtilities.ReserveTag(23475334u));
		try
		{
			bool result = false;
			Guid hubSiteId = web.Site.HubSiteId;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				SPSite elevatedSite = new SPSite(web.Site.ID, web.Site.Zone);
				try
				{
					SPWeb elevatedWeb = elevatedSite.RootWeb;
					SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
					{
						if (hubSite == null && hubSiteId != Guid.Empty)
						{
							SPHubSiteCollection sPHubSiteCollection = new SPHubSiteCollection();
							hubSite = sPHubSiteCollection[hubSiteId];
						}
						if (hubSite != null)
						{
							SPList sPList = EnsureList(elevatedWeb);
							using SPSite sPSite = new SPSite(hubSite.SiteId);
							using SPWeb hubSiteWeb = sPSite.RootWeb;
							using (Stream file = GetHubSiteData(hubSite, hubSiteWeb))
							{
								sPList.RootFolder.Files.Add(GetHubSiteFileFullName(elevatedWeb), file, overwrite: true);
								result = true;
								monitor.Success();
							}
							SyncHubSiteTheme(hubSiteWeb, elevatedWeb, alreadyElevated: true);
							return;
						}
						monitor.ExpectedFailure(TaggingUtilities.ReserveTag(24475096u), "Hub Site not found.");
						CleanupHubSiteData(elevatedSite, elevatedWeb);
					});
				}
				finally
				{
					if (elevatedSite != null)
					{
						((IDisposable)elevatedSite).Dispose();
					}
				}
			});
			return result;
		}
		finally
		{
			if (monitor != null)
			{
				((IDisposable)monitor).Dispose();
			}
		}
	}

	private static void CleanupHubSiteData(SPSite elevatedSite, SPWeb elevatedWeb)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HubSiteData.CleanupHubSiteData", TaggingUtilities.ReserveTag(25276612u), TaggingUtilities.ReserveTag(25276613u), TaggingUtilities.ReserveTag(25276614u));
		elevatedSite.HubSiteId = Guid.Empty;
		elevatedWeb.Lists.GetListByName("_catalogs/hubsite", bThrowException: false)?.Delete();
		sPReliabilityMonitor.Success();
	}

	private static Stream GetHubSiteData(SPHubSite hubSite, SPWeb hubSiteWeb)
	{
		HubSiteData obj = new HubSiteData(hubSite, hubSiteWeb);
		StringBuilder stringBuilder = new StringBuilder();
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		javaScriptSerializer.Serialize(obj, stringBuilder);
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		return new MemoryStream(uTF8Encoding.GetBytes(stringBuilder.ToString()), writable: false);
	}

	private static SPList EnsureList(SPWeb rootWeb)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HubSiteData.EnsureList", TaggingUtilities.ReserveTag(23475336u), TaggingUtilities.ReserveTag(23475337u), TaggingUtilities.ReserveTag(23475338u));
		SPList sPList = rootWeb.Lists.GetListByName("_catalogs/hubsite", bThrowException: false);
		if (sPList == null)
		{
			SPListTemplateType templateType = SPListTemplateType.DocumentLibrary;
			string featureId = LegacyListTemplate.LookupAssociatedFeatureId(ref templateType);
			Guid uniqueId = rootWeb.Lists.Add("_catalogs/hubsite", string.Empty, "_catalogs/hubsite", featureId, (int)templateType, null, SPListTemplate.QuickLaunchOptions.Off);
			sPList = rootWeb.Lists.GetById(uniqueId);
			sPList.Hidden = true;
			sPList.IsCatalogLibrary = true;
			sPList.Update();
		}
		sPReliabilityMonitor.Success();
		return sPList;
	}

	internal static bool IsAPIEnabled(SPWeb web)
	{
		if (!SPKillSwitch.IsActivated(new Guid("17E7F3DC-5F52-434F-849D-AB088FF482BF"), "09/21/2017", "GetHubSiteDataEnabled"))
		{
			if (!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DepartmentNav))
			{
				if (SPGlobal.IsSPO)
				{
					return VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.HubSites, web.Site.SiteSubscription);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static void SyncHubSiteTheme(SPWeb hubSiteWeb, SPWeb currentWeb, bool alreadyElevated)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("HubSiteData.SyncHubSiteTheme", TaggingUtilities.ReserveTag(24475097u), TaggingUtilities.ReserveTag(24475098u), TaggingUtilities.ReserveTag(24475099u));
		if (!ThemingUtils.UseClientSideThemingWithoutProcessingFiles(currentWeb))
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24475100u), "Client side theming is OFF.");
			return;
		}
		string hubSiteThemeFolderName = ((!string.IsNullOrEmpty(hubSiteWeb.ThemedCssFolderUrl)) ? SPUtility.GetUrlFileName(hubSiteWeb.ThemedCssFolderUrl) : null);
		string text = ((!string.IsNullOrEmpty(currentWeb.ThemedCssFolderUrl)) ? SPUtility.GetUrlFileName(currentWeb.ThemedCssFolderUrl) : null);
		if (!string.IsNullOrEmpty(hubSiteThemeFolderName) && hubSiteThemeFolderName != text)
		{
			SPTheme theme = SPTheme.OpenAppliedTheme(hubSiteWeb, hubSiteWeb.Site, alreadyElevated);
			if (theme != null)
			{
				Uri backgroundImageUri = theme.BackgroundImageUri;
				theme.BackgroundImageUri = null;
				if (!alreadyElevated)
				{
					SPSecurity.RunWithElevatedSiteAndWeb(currentWeb, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
					{
						theme.ApplyToInternal(elevatedWeb, shareGenerated: true, setWebTheme: true, hubSiteThemeFolderName);
					});
				}
				else
				{
					theme.ApplyToInternal(currentWeb, shareGenerated: true, setWebTheme: true, hubSiteThemeFolderName);
				}
				theme.BackgroundImageUri = backgroundImageUri;
			}
		}
		sPReliabilityMonitor.Success();
	}
}
