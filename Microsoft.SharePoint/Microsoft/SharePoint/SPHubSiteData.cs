using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x0200133A RID: 4922
	internal class SPHubSiteData
	{
		// Token: 0x0600C509 RID: 50441 RVA: 0x004F7B64 File Offset: 0x004F5D64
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
			SPFile hubSiteFile = SPHubSiteData.GetHubSiteFile(web, forceRefresh);
			if (hubSiteFile == null || !hubSiteFile.Exists)
			{
				return null;
			}
			if (hubSiteFile.Length >= 32768L)
			{
				ULS.SendTraceTag(34927445U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "HubSite data of %d bytes over the maximum limit.", new object[] { hubSiteFile.Length });
				return null;
			}
			string text2;
			using (Stream stream = hubSiteFile.OpenBinaryStream())
			{
				using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
				{
					string text = streamReader.ReadToEnd();
					text2 = text;
				}
			}
			return text2;
		}

		// Token: 0x0600C50A RID: 50442 RVA: 0x004F7C38 File Offset: 0x004F5E38
		private static string GetHubSiteFileName(SPWeb web)
		{
			return web.Site.HubSiteId.ToString() + ".json";
		}

		// Token: 0x0600C50B RID: 50443 RVA: 0x004F7C6C File Offset: 0x004F5E6C
		private static string GetHubSiteListUrl(SPWeb web)
		{
			return SPUrlUtility.CombineUrl(web.Site.ServerRelativeUrl, "_catalogs/hubsite");
		}

		// Token: 0x0600C50C RID: 50444 RVA: 0x004F7C90 File Offset: 0x004F5E90
		private static string GetHubSiteFileFullName(SPWeb web)
		{
			return SPUrlUtility.CombineUrl(SPHubSiteData.GetHubSiteListUrl(web), SPHubSiteData.GetHubSiteFileName(web));
		}

		// Token: 0x0600C50D RID: 50445 RVA: 0x004F7CB0 File Offset: 0x004F5EB0
		private static SPFile GetHubSiteFile(SPWeb web, bool forceRefresh)
		{
			string hubSiteFileFullName = SPHubSiteData.GetHubSiteFileFullName(web);
			SPFile spfile = null;
			try
			{
				if (!forceRefresh)
				{
					spfile = web.Site.RootWeb.GetFile(hubSiteFileFullName);
				}
			}
			catch (FileNotFoundException)
			{
			}
			if (spfile == null || !spfile.Exists || spfile.TimeLastModified < DateTime.UtcNow.AddHours(-1.0))
			{
				spfile = null;
				if (SPHubSiteData.RetrieveHubSiteData(web, null))
				{
					spfile = web.Site.RootWeb.GetFile(hubSiteFileFullName);
				}
			}
			if (spfile != null && web.Site.RootWeb.ID != web.ID)
			{
				using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.ApplyThemeAndBorder))
				{
					SPHubSiteData.SyncHubSiteTheme(web.Site.RootWeb, web, false);
				}
			}
			return spfile;
		}

		// Token: 0x0600C50E RID: 50446 RVA: 0x004F7FEC File Offset: 0x004F61EC
		internal static bool RetrieveHubSiteData(SPWeb web, SPHubSite hubSite = null)
		{
			bool result2;
			using (SPReliabilityMonitor monitor = new SPReliabilityMonitor("HubSiteData.RetrieveHubSiteData", TaggingUtilities.ReserveTag(23475332U), TaggingUtilities.ReserveTag(23475333U), TaggingUtilities.ReserveTag(23475334U), SPLogType.Engagement, null))
			{
				bool result = false;
				Guid hubSiteId = web.Site.HubSiteId;
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					using (SPSite elevatedSite = new SPSite(web.Site.ID, web.Site.Zone))
					{
						SPWeb elevatedWeb = elevatedSite.RootWeb;
						SPSecurity.RunWithAllowUnsafeUpdates(elevatedWeb, delegate
						{
							if (hubSite == null && hubSiteId != Guid.Empty)
							{
								SPHubSiteCollection sphubSiteCollection = new SPHubSiteCollection();
								hubSite = sphubSiteCollection[hubSiteId];
							}
							if (hubSite != null)
							{
								SPList splist = SPHubSiteData.EnsureList(elevatedWeb);
								using (SPSite spsite = new SPSite(hubSite.SiteId))
								{
									using (SPWeb rootWeb = spsite.RootWeb)
									{
										using (Stream hubSiteData = SPHubSiteData.GetHubSiteData(hubSite, rootWeb))
										{
											splist.RootFolder.Files.Add(SPHubSiteData.GetHubSiteFileFullName(elevatedWeb), hubSiteData, true);
											result = true;
											monitor.Success(null);
										}
										SPHubSiteData.SyncHubSiteTheme(rootWeb, elevatedWeb, true);
									}
									return;
								}
							}
							monitor.ExpectedFailure(TaggingUtilities.ReserveTag(24475096U), "Hub Site not found.", null);
							SPHubSiteData.CleanupHubSiteData(elevatedSite, elevatedWeb);
						});
					}
				});
				result2 = result;
			}
			return result2;
		}

		// Token: 0x0600C50F RID: 50447 RVA: 0x004F80B4 File Offset: 0x004F62B4
		private static void CleanupHubSiteData(SPSite elevatedSite, SPWeb elevatedWeb)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("HubSiteData.CleanupHubSiteData", TaggingUtilities.ReserveTag(25276612U), TaggingUtilities.ReserveTag(25276613U), TaggingUtilities.ReserveTag(25276614U), SPLogType.Engagement, null))
			{
				elevatedSite.HubSiteId = Guid.Empty;
				SPList listByName = elevatedWeb.Lists.GetListByName("_catalogs/hubsite", false);
				if (listByName != null)
				{
					listByName.Delete();
				}
				spreliabilityMonitor.Success(null);
			}
		}

		// Token: 0x0600C510 RID: 50448 RVA: 0x004F8138 File Offset: 0x004F6338
		private static Stream GetHubSiteData(SPHubSite hubSite, SPWeb hubSiteWeb)
		{
			SPHubSiteData.HubSiteData hubSiteData = new SPHubSiteData.HubSiteData(hubSite, hubSiteWeb);
			StringBuilder stringBuilder = new StringBuilder();
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			javaScriptSerializer.Serialize(hubSiteData, stringBuilder);
			UTF8Encoding utf8Encoding = new UTF8Encoding();
			return new MemoryStream(utf8Encoding.GetBytes(stringBuilder.ToString()), false);
		}

		// Token: 0x0600C511 RID: 50449 RVA: 0x004F817C File Offset: 0x004F637C
		private static SPList EnsureList(SPWeb rootWeb)
		{
			SPList splist2;
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("HubSiteData.EnsureList", TaggingUtilities.ReserveTag(23475336U), TaggingUtilities.ReserveTag(23475337U), TaggingUtilities.ReserveTag(23475338U), SPLogType.Engagement, null))
			{
				SPList splist = rootWeb.Lists.GetListByName("_catalogs/hubsite", false);
				if (splist == null)
				{
					SPListTemplateType splistTemplateType = SPListTemplateType.DocumentLibrary;
					string text = LegacyListTemplate.LookupAssociatedFeatureId(ref splistTemplateType);
					Guid guid = rootWeb.Lists.Add("_catalogs/hubsite", string.Empty, "_catalogs/hubsite", text, (int)splistTemplateType, null, SPListTemplate.QuickLaunchOptions.Off);
					splist = rootWeb.Lists.GetById(guid);
					splist.Hidden = true;
					splist.IsCatalogLibrary = true;
					splist.Update();
				}
				spreliabilityMonitor.Success(null);
				splist2 = splist;
			}
			return splist2;
		}

		// Token: 0x0600C512 RID: 50450 RVA: 0x004F8240 File Offset: 0x004F6440
		internal static bool IsAPIEnabled(SPWeb web)
		{
			return !SPKillSwitch.IsActivated(new Guid("17E7F3DC-5F52-434F-849D-AB088FF482BF"), "09/21/2017", "GetHubSiteDataEnabled") && (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.DepartmentNav) || (SPGlobal.IsSPO && VariantConfiguration.IsExpFeatureToggleEnabled(ExpFeatureId.HubSites, web.Site.SiteSubscription)));
		}

		// Token: 0x0600C513 RID: 50451 RVA: 0x004F82C4 File Offset: 0x004F64C4
		internal static void SyncHubSiteTheme(SPWeb hubSiteWeb, SPWeb currentWeb, bool alreadyElevated)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("HubSiteData.SyncHubSiteTheme", TaggingUtilities.ReserveTag(24475097U), TaggingUtilities.ReserveTag(24475098U), TaggingUtilities.ReserveTag(24475099U), SPLogType.Engagement, null))
			{
				if (!ThemingUtils.UseClientSideThemingWithoutProcessingFiles(currentWeb))
				{
					spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(24475100U), "Client side theming is OFF.", null);
				}
				else
				{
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
									theme.ApplyToInternal(elevatedWeb, true, true, hubSiteThemeFolderName);
								});
							}
							else
							{
								theme.ApplyToInternal(currentWeb, true, true, hubSiteThemeFolderName);
							}
							theme.BackgroundImageUri = backgroundImageUri;
						}
					}
					spreliabilityMonitor.Success(null);
				}
			}
		}

		// Token: 0x04007401 RID: 29697
		private const string GET_HUBSITES_BY_ID_API = "/_api/web/HubSiteData";

		// Token: 0x04007402 RID: 29698
		private const string GET_REQUEST = "GET";

		// Token: 0x04007403 RID: 29699
		private const string APPLICATION_JSON = "application/json";

		// Token: 0x04007404 RID: 29700
		private const string HubSiteListServerRelativeUrl = "_catalogs/hubsite";

		// Token: 0x04007405 RID: 29701
		private static Guid s_guidPublishingFeatureId = new Guid("F6924D36-2FA8-4f0b-B16D-06B7250180FA");

		// Token: 0x0200133B RID: 4923
		private class HubSiteData
		{
			// Token: 0x0600C516 RID: 50454 RVA: 0x004F845C File Offset: 0x004F665C
			public HubSiteData(SPHubSite hubSite, SPWeb web)
			{
				if (!string.IsNullOrEmpty(web.ThemedCssFolderUrl))
				{
					string[] array = web.ThemedCssFolderUrl.Split(new char[] { '/' });
					this.themeKey = array[array.Length - 1];
				}
				this.name = hubSite.Title ?? web.Title;
				this.url = hubSite.SiteUrl ?? web.Url;
				string text = (SPKillSwitch.IsActivated(SPHubSite.DefaultNoHubLogoKillSwitch, "2/5/2018", "Hubs default to no logo") ? web.SiteLogoUrl : null);
				this.logoUrl = hubSite.LogoUrl ?? text;
				this.usesMetadataNavigation = web.Site.Features[SPHubSiteData.s_guidPublishingFeatureId] != null;
				if (!this.usesMetadataNavigation)
				{
					SPWeb.SerializableNavigationNode serializableNavigationNodeStructure = web.GetSerializableNavigationNodeStructure(1002, 3);
					this.navigation = ((serializableNavigationNodeStructure != null) ? serializableNavigationNodeStructure.Children : null);
				}
				this.siteDesignId = hubSite.SiteDesignId;
			}

			// Token: 0x17003B62 RID: 15202
			// (get) Token: 0x0600C517 RID: 50455 RVA: 0x004F8553 File Offset: 0x004F6753
			// (set) Token: 0x0600C518 RID: 50456 RVA: 0x004F855B File Offset: 0x004F675B
			public string themeKey { get; set; }

			// Token: 0x17003B63 RID: 15203
			// (get) Token: 0x0600C519 RID: 50457 RVA: 0x004F8564 File Offset: 0x004F6764
			// (set) Token: 0x0600C51A RID: 50458 RVA: 0x004F856C File Offset: 0x004F676C
			public string name { get; set; }

			// Token: 0x17003B64 RID: 15204
			// (get) Token: 0x0600C51B RID: 50459 RVA: 0x004F8575 File Offset: 0x004F6775
			// (set) Token: 0x0600C51C RID: 50460 RVA: 0x004F857D File Offset: 0x004F677D
			public string url { get; set; }

			// Token: 0x17003B65 RID: 15205
			// (get) Token: 0x0600C51D RID: 50461 RVA: 0x004F8586 File Offset: 0x004F6786
			// (set) Token: 0x0600C51E RID: 50462 RVA: 0x004F858E File Offset: 0x004F678E
			public string logoUrl { get; set; }

			// Token: 0x17003B66 RID: 15206
			// (get) Token: 0x0600C51F RID: 50463 RVA: 0x004F8597 File Offset: 0x004F6797
			// (set) Token: 0x0600C520 RID: 50464 RVA: 0x004F859F File Offset: 0x004F679F
			public bool usesMetadataNavigation { get; set; }

			// Token: 0x17003B67 RID: 15207
			// (get) Token: 0x0600C521 RID: 50465 RVA: 0x004F85A8 File Offset: 0x004F67A8
			// (set) Token: 0x0600C522 RID: 50466 RVA: 0x004F85B0 File Offset: 0x004F67B0
			public List<SPWeb.SerializableNavigationNode> navigation { get; set; }

			// Token: 0x17003B68 RID: 15208
			// (get) Token: 0x0600C523 RID: 50467 RVA: 0x004F85B9 File Offset: 0x004F67B9
			// (set) Token: 0x0600C524 RID: 50468 RVA: 0x004F85C1 File Offset: 0x004F67C1
			public Guid siteDesignId { get; set; }
		}
	}
}
