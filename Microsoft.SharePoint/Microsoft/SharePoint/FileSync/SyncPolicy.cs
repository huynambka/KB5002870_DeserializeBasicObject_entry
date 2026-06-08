using System;
using System.Globalization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003459 RID: 13401
	internal class SyncPolicy
	{
		// Token: 0x0601F3F9 RID: 127993 RVA: 0x00AC0028 File Offset: 0x00ABE228
		[SuppressPoundPercentUnsafeRef(new string[] { "decd4a3a-b1c8-4e9f-951a-fb21dbc1cd94" })]
		public SyncPolicy(SyncContext context)
		{
			SPList list = context.List;
			if (list == null)
			{
				throw new SyncArgumentNullException("list");
			}
			bool flag = context.SyncRequestContext != null && context.SyncRequestContext.EncodeUrls;
			string text = list.ParentWeb.Url;
			if (flag)
			{
				text = SPHttpUtility.UrlPathEncode(text, false);
			}
			string text2 = string.Format(CultureInfo.InvariantCulture, "sync/{0}/", new object[] { list.ID.ToString("n") });
			string text3 = SPUrlUtility.CombineUrl(text, "_api/SPFileSync");
			string text4 = SPUrlUtility.CombineUrl(text3, text2);
			this.SkyDriveURI = SPUrlUtility.CombineUrl(text4, "RootFolder");
			this.SkyDriveItemsURI = SPUrlUtility.CombineUrl(text4, "Items/{ResourceID}");
			this.CollabVectorClockURI = SPUrlUtility.CombineUrl(text4, "CollabVectorClock/{ResourceID}");
			this.MaxUrlLength = SPGlobal.MAX_FULL_URL_LENGTH;
			this.StorageManagementURI = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/storman.aspx");
			this.ShareUrlTemplate = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/SkySyncRedir.aspx?Type=1&ResourceId={ResourceID}");
			this.ViewOnlineUrlTemplate = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/SkySyncRedir.aspx?Type=2&ResourceId={ResourceID}");
			this.DownloadUrlTemplate = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/download.aspx?UniqueId={ResourceID}");
			this.ShareUrlTemplateV2 = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/SkySyncRedir.aspx?Type=3&ResourceId={ResourceID}");
			string text5 = list.ParentWeb.Site.MakeFullUrl(list.RootFolder.ServerRelativeUrl);
			if (flag)
			{
				text5 = SPHttpUtility.UrlPathEncode(text5, false);
			}
			this.DavUrlTemplate = SPUrlUtility.CombineUrl(text5, "{Path}");
			this.WacUrlTemplate = SPUrlUtility.CombineUrl(text, "?d=w{ResourceID}&cid={hexcid}");
			this.DavUrlNamespace = text5 + "/";
			this.DavUrlMatchRegex = this.EscapeUrlForRegex(text5);
			this.RecycleBinURI = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb));
			this.RecycleBinURI += ((list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "/onedrive.aspx?view=5" : "/RecycleBin.aspx");
			if (context.SyncRequestContext != null && context.SyncRequestContext.EmitIrm)
			{
				this.IrmLibraryId = list.ID.ToString("B").ToUpperInvariant();
				this.IrmSupportedFileExtensions = SPInformationRightsManagementSettingsCommon.SupportedExtensions;
			}
			if (!SyncUtils.DisableOfficeMain3418007Fix)
			{
				this.SiteTitle = list.ParentWeb.Title;
				this.LibraryTitle = list.Title;
			}
			SPWebApplication webApplication = list.ParentWeb.Site.WebApplication;
			this.ReadSettingsFromWebApplication(webApplication, list.ParentWeb, context);
			SyncPolicy.TryParserOff(list);
		}

		// Token: 0x0601F3FA RID: 127994 RVA: 0x00AC02E8 File Offset: 0x00ABE4E8
		private string EscapeUrlForRegex(string url)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append('^');
			foreach (char c in url)
			{
				if (c == '/')
				{
					stringBuilder.Append("\\");
				}
				stringBuilder.Append(c);
			}
			stringBuilder.Append("((\\/.*)?)");
			return stringBuilder.ToString();
		}

		// Token: 0x0601F3FB RID: 127995 RVA: 0x00AC034C File Offset: 0x00ABE54C
		private void ReadSettingsFromWebApplication(SPWebApplication webApp, SPWeb web, SyncContext context)
		{
			if (null == webApp)
			{
				throw new SyncArgumentNullException("webApp");
			}
			if (web == null)
			{
				throw new SyncArgumentNullException("web");
			}
			long num = (long)webApp.MaximumFileSize * 1024L * 1024L;
			SyncPolicySettings policySettings = context.PolicySettings;
			this.DisableReportProblemDialog = policySettings.DisableReportProblemDialog;
			this.TelemetryId = SPUtility.GetSyncTelemetryId();
			this.PolicyDocumentPollIntervalSeconds = new PolicyValueRange(policySettings.PolicyDocumentPollIntervalSecondsStart, policySettings.PolicyDocumentPollIntervalSecondsEnd);
			this.PolicyDocumentPrefetchIntervalSeconds = new PolicyValueRange(policySettings.PolicyDocumentPrefetchIntervalSecondsStart, policySettings.PolicyDocumentPrefetchIntervalSecondsEnd);
			this.BackgroundPollShortIntervalSeconds = new PolicyValueRange(policySettings.BackgroundPollShortIntervalSecondsStart, policySettings.BackgroundPollShortIntervalSecondsEnd);
			SPUser owner;
			if (SPUtility.IsMySiteDocumentLibrary(context.List.BaseTemplate) && web.CurrentUser != null && (owner = web.Site.GetOwner(true)) != null && web.CurrentUser.ID == owner.ID)
			{
				this.BackgroundPollLongIntervalSeconds = new PolicyValueRange(policySettings.BackgroundPollLongIntervalSecondsStart, policySettings.BackgroundPollLongIntervalSecondsEnd);
			}
			else
			{
				this.BackgroundPollLongIntervalSeconds = new PolicyValueRange(policySettings.BackgroundPollLongIntervalSecondsForPermissionsStart, policySettings.BackgroundPollLongIntervalSecondsForPermissionsEnd);
			}
			this.UploadBlockSizeKB = policySettings.UploadBlockSizeKB;
			this.DownloadBlockSizeKB = policySettings.DownloadBlockSizeKB;
			this.MaxClientRequestsPerDay = policySettings.MaxClientRequestsPerDay;
			this.MaxClientMBTransferredPerDay = policySettings.MaxClientMBTransferredPerDay;
			this.MaxFileSizeBytes = num;
			this.HighVisibilityFileExclusionList = policySettings.CalculateHighVisibilityFileExclusionList(context.List);
			this.OfficeExcludeList = policySettings.OfficeExcludeList;
			this.QosCollectionEnabled = policySettings.QosCollectionEnabled;
			this.HashAlgorithm = "XORHash";
			this.MaxInlineUploadSizeKB = policySettings.MaxInlineUploadSizeKB;
			this.DownloadStreamingMaxStreamSizeKB = policySettings.DownloadStreamingMaxStreamSizeKB;
			this.IrmDownloadBlockSizeKB = policySettings.IrmDownloadBlockSizeKB;
			this.WebPushAppServerPublicKey = SyncPolicy.GetWebPushAppServerPublicKey(webApp);
		}

		// Token: 0x0601F3FC RID: 127996 RVA: 0x00AC0500 File Offset: 0x00ABE700
		private static void TryParserOff(SPList list)
		{
			if (SyncPolicy.ShouldMySiteDocumentListParserBeTurnedOff(list))
			{
				bool allowUnsafeUpdates = list.ParentWeb.AllowUnsafeUpdates;
				try
				{
					ULS.SendTraceTag(17110297U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SyncPolicy: Turning parser off. SiteId: {0}, ListId: {1}", new object[]
					{
						list.ParentWeb.Site.ID,
						list.ID
					});
					list.ParentWeb.AllowUnsafeUpdates = true;
					list.ParserDisabled = true;
					list.Update();
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17110298U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "TryParserOff: threw an exception updating list {0}", new object[] { ex.Message });
				}
				finally
				{
					list.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
				}
			}
		}

		// Token: 0x0601F3FD RID: 127997 RVA: 0x00AC05D8 File Offset: 0x00ABE7D8
		private static bool ShouldMySiteDocumentListParserBeTurnedOff(SPList list)
		{
			if (list.ParserDisabled)
			{
				return false;
			}
			if (list.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
			{
				ULS.SendTraceTag(17110299U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Don't turn parser off because list is not a MySite library. SiteId: {0}, ListId: {1} Template: {2}", new object[]
				{
					list.ParentWeb.Site.ID,
					list.ID,
					list.BaseTemplate
				});
				return false;
			}
			if (list.ParentWeb.CurrentUser == null)
			{
				ULS.SendTraceTag(17110300U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Don't turn parser off because current user is null.");
				return false;
			}
			if (!list.ParentWeb.CurrentUser.IsSiteAdmin)
			{
				ULS.SendTraceTag(17110301U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Don't turn parser off because current user is not a site admin.");
				return false;
			}
			ULS.SendTraceTag(17110302U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Parser is enabled on a MySite library.  See if we can turn it off. SiteId: {0}, ListId: {1}", new object[]
			{
				list.ParentWeb.Site.ID,
				list.ID
			});
			return true;
		}

		// Token: 0x0601F3FE RID: 127998 RVA: 0x00AC06E4 File Offset: 0x00ABE8E4
		private static bool IsDefaultParserField(SPField field)
		{
			return field.Id == SPUtilityInternal.Name_FieldID || field.Id == SPUtilityInternal.Title_FieldID || field.Id == SPUtilityInternal.IsMyDocuments_FieldID || field.Id == SPUtilityInternal.SharedWithInternal_FieldID || field.Id == SPUtilityInternal.ContentType_FieldID;
		}

		// Token: 0x0601F3FF RID: 127999 RVA: 0x00AC0750 File Offset: 0x00ABE950
		private static bool EnableBlockNewDevices(SPSite site)
		{
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableBlockNewDevices))
			{
				return true;
			}
			if (SPFarm.CheckFlag(ServerDebugFlags.EnableBlockNewDevicesTenant) && site.SiteSubscription != null)
			{
				try
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(site.SiteSubscription);
					if (settings != null)
					{
						bool flag = false;
						if (settings.TryGetProperty("BlockNewSyncDevices", out flag) && flag)
						{
							return true;
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(9240970U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Calling the subscription settings service failed in a bad way. Site: {0} Subscription: {1} - {2}", new object[]
					{
						site.ID,
						site.SafeSubScriptionId,
						ex.ToString()
					});
				}
				return false;
			}
			return false;
		}

		// Token: 0x0601F400 RID: 128000 RVA: 0x00AC0808 File Offset: 0x00ABEA08
		private static bool IsDisableGrooveTakeoverEnabled()
		{
			return SPFarm.CheckFlag(ServerDebugFlags.DisableGrooveTakeover) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisableGrooveTakeover));
		}

		// Token: 0x0601F401 RID: 128001 RVA: 0x00AC0830 File Offset: 0x00ABEA30
		private static bool IsAllowWnsSubscriptionsEnabled()
		{
			return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowWnsSubscriptions);
		}

		// Token: 0x0601F402 RID: 128002 RVA: 0x00AC085C File Offset: 0x00ABEA5C
		private static string GetWebPushAppServerPublicKey(SPWebApplication webApp)
		{
			if (!webApp.WnsConfigurationSettings.WebPushEnabled)
			{
				return null;
			}
			string webPushAppServerPublicKey = webApp.WnsConfigurationSettings.WebPushAppServerPublicKey;
			return WebPushAppServerPublicKeyUtility.ToChannelCreateFormat(webPushAppServerPublicKey);
		}

		// Token: 0x1700A113 RID: 41235
		// (get) Token: 0x0601F403 RID: 128003 RVA: 0x00AC088A File Offset: 0x00ABEA8A
		// (set) Token: 0x0601F404 RID: 128004 RVA: 0x00AC0892 File Offset: 0x00ABEA92
		internal Version UserAgentVersion { get; set; }

		// Token: 0x1700A114 RID: 41236
		// (get) Token: 0x0601F405 RID: 128005 RVA: 0x00AC089B File Offset: 0x00ABEA9B
		// (set) Token: 0x0601F406 RID: 128006 RVA: 0x00AC08A3 File Offset: 0x00ABEAA3
		internal SyncUserAgentType UserAgentType { get; set; }

		// Token: 0x1700A115 RID: 41237
		// (get) Token: 0x0601F407 RID: 128007 RVA: 0x00AC08AC File Offset: 0x00ABEAAC
		// (set) Token: 0x0601F408 RID: 128008 RVA: 0x00AC08B4 File Offset: 0x00ABEAB4
		public PolicyValueRange PolicyDocumentPollIntervalSeconds { get; private set; }

		// Token: 0x1700A116 RID: 41238
		// (get) Token: 0x0601F409 RID: 128009 RVA: 0x00AC08BD File Offset: 0x00ABEABD
		// (set) Token: 0x0601F40A RID: 128010 RVA: 0x00AC08C5 File Offset: 0x00ABEAC5
		public PolicyValueRange PolicyDocumentPrefetchIntervalSeconds { get; private set; }

		// Token: 0x1700A117 RID: 41239
		// (get) Token: 0x0601F40B RID: 128011 RVA: 0x00AC08CE File Offset: 0x00ABEACE
		// (set) Token: 0x0601F40C RID: 128012 RVA: 0x00AC08D6 File Offset: 0x00ABEAD6
		public PolicyValueRange BackgroundPollShortIntervalSeconds { get; private set; }

		// Token: 0x1700A118 RID: 41240
		// (get) Token: 0x0601F40D RID: 128013 RVA: 0x00AC08DF File Offset: 0x00ABEADF
		// (set) Token: 0x0601F40E RID: 128014 RVA: 0x00AC08E7 File Offset: 0x00ABEAE7
		public PolicyValueRange BackgroundPollLongIntervalSeconds { get; private set; }

		// Token: 0x1700A119 RID: 41241
		// (get) Token: 0x0601F40F RID: 128015 RVA: 0x00AC08F0 File Offset: 0x00ABEAF0
		// (set) Token: 0x0601F410 RID: 128016 RVA: 0x00AC08F8 File Offset: 0x00ABEAF8
		public int UploadBlockSizeKB { get; private set; }

		// Token: 0x1700A11A RID: 41242
		// (get) Token: 0x0601F411 RID: 128017 RVA: 0x00AC0901 File Offset: 0x00ABEB01
		// (set) Token: 0x0601F412 RID: 128018 RVA: 0x00AC0909 File Offset: 0x00ABEB09
		public int DownloadBlockSizeKB { get; private set; }

		// Token: 0x1700A11B RID: 41243
		// (get) Token: 0x0601F413 RID: 128019 RVA: 0x00AC0912 File Offset: 0x00ABEB12
		// (set) Token: 0x0601F414 RID: 128020 RVA: 0x00AC091A File Offset: 0x00ABEB1A
		public int MaxClientRequestsPerDay { get; private set; }

		// Token: 0x1700A11C RID: 41244
		// (get) Token: 0x0601F415 RID: 128021 RVA: 0x00AC0923 File Offset: 0x00ABEB23
		// (set) Token: 0x0601F416 RID: 128022 RVA: 0x00AC092B File Offset: 0x00ABEB2B
		public int MaxClientMBTransferredPerDay { get; private set; }

		// Token: 0x1700A11D RID: 41245
		// (get) Token: 0x0601F417 RID: 128023 RVA: 0x00AC0934 File Offset: 0x00ABEB34
		// (set) Token: 0x0601F418 RID: 128024 RVA: 0x00AC093C File Offset: 0x00ABEB3C
		public long MaxFileSizeBytes { get; private set; }

		// Token: 0x1700A11E RID: 41246
		// (get) Token: 0x0601F419 RID: 128025 RVA: 0x00AC0945 File Offset: 0x00ABEB45
		// (set) Token: 0x0601F41A RID: 128026 RVA: 0x00AC094D File Offset: 0x00ABEB4D
		public string HighVisibilityFileExclusionList { get; private set; }

		// Token: 0x1700A11F RID: 41247
		// (get) Token: 0x0601F41B RID: 128027 RVA: 0x00AC0956 File Offset: 0x00ABEB56
		// (set) Token: 0x0601F41C RID: 128028 RVA: 0x00AC095E File Offset: 0x00ABEB5E
		public string DavUrlTemplate { get; private set; }

		// Token: 0x1700A120 RID: 41248
		// (get) Token: 0x0601F41D RID: 128029 RVA: 0x00AC0967 File Offset: 0x00ABEB67
		// (set) Token: 0x0601F41E RID: 128030 RVA: 0x00AC096F File Offset: 0x00ABEB6F
		internal string ShareUrlTemplate { get; private set; }

		// Token: 0x1700A121 RID: 41249
		// (get) Token: 0x0601F41F RID: 128031 RVA: 0x00AC0978 File Offset: 0x00ABEB78
		// (set) Token: 0x0601F420 RID: 128032 RVA: 0x00AC0980 File Offset: 0x00ABEB80
		internal string ShareUrlTemplateV2 { get; private set; }

		// Token: 0x1700A122 RID: 41250
		// (get) Token: 0x0601F421 RID: 128033 RVA: 0x00AC0989 File Offset: 0x00ABEB89
		// (set) Token: 0x0601F422 RID: 128034 RVA: 0x00AC0991 File Offset: 0x00ABEB91
		public string OfficeExcludeList { get; private set; }

		// Token: 0x1700A123 RID: 41251
		// (get) Token: 0x0601F423 RID: 128035 RVA: 0x00AC099A File Offset: 0x00ABEB9A
		// (set) Token: 0x0601F424 RID: 128036 RVA: 0x00AC09A2 File Offset: 0x00ABEBA2
		public string WacUrlTemplate { get; private set; }

		// Token: 0x1700A124 RID: 41252
		// (get) Token: 0x0601F425 RID: 128037 RVA: 0x00AC09AB File Offset: 0x00ABEBAB
		// (set) Token: 0x0601F426 RID: 128038 RVA: 0x00AC09B3 File Offset: 0x00ABEBB3
		public string SkyDriveURI { get; private set; }

		// Token: 0x1700A125 RID: 41253
		// (get) Token: 0x0601F427 RID: 128039 RVA: 0x00AC09BC File Offset: 0x00ABEBBC
		// (set) Token: 0x0601F428 RID: 128040 RVA: 0x00AC09C4 File Offset: 0x00ABEBC4
		public string SkyDriveItemsURI { get; private set; }

		// Token: 0x1700A126 RID: 41254
		// (get) Token: 0x0601F429 RID: 128041 RVA: 0x00AC09CD File Offset: 0x00ABEBCD
		// (set) Token: 0x0601F42A RID: 128042 RVA: 0x00AC09D5 File Offset: 0x00ABEBD5
		public bool QosCollectionEnabled { get; private set; }

		// Token: 0x1700A127 RID: 41255
		// (get) Token: 0x0601F42B RID: 128043 RVA: 0x00AC09DE File Offset: 0x00ABEBDE
		// (set) Token: 0x0601F42C RID: 128044 RVA: 0x00AC09E6 File Offset: 0x00ABEBE6
		public string HashAlgorithm { get; private set; }

		// Token: 0x1700A128 RID: 41256
		// (get) Token: 0x0601F42D RID: 128045 RVA: 0x00AC09EF File Offset: 0x00ABEBEF
		// (set) Token: 0x0601F42E RID: 128046 RVA: 0x00AC09F7 File Offset: 0x00ABEBF7
		internal string DavUrlNamespace { get; private set; }

		// Token: 0x1700A129 RID: 41257
		// (get) Token: 0x0601F42F RID: 128047 RVA: 0x00AC0A00 File Offset: 0x00ABEC00
		// (set) Token: 0x0601F430 RID: 128048 RVA: 0x00AC0A08 File Offset: 0x00ABEC08
		internal string DavUrlMatchRegex { get; private set; }

		// Token: 0x1700A12A RID: 41258
		// (get) Token: 0x0601F431 RID: 128049 RVA: 0x00AC0A11 File Offset: 0x00ABEC11
		// (set) Token: 0x0601F432 RID: 128050 RVA: 0x00AC0A19 File Offset: 0x00ABEC19
		public int MaxUrlLength { get; private set; }

		// Token: 0x1700A12B RID: 41259
		// (get) Token: 0x0601F433 RID: 128051 RVA: 0x00AC0A22 File Offset: 0x00ABEC22
		// (set) Token: 0x0601F434 RID: 128052 RVA: 0x00AC0A2A File Offset: 0x00ABEC2A
		internal int MaxInlineUploadSizeKB { get; private set; }

		// Token: 0x1700A12C RID: 41260
		// (get) Token: 0x0601F435 RID: 128053 RVA: 0x00AC0A33 File Offset: 0x00ABEC33
		// (set) Token: 0x0601F436 RID: 128054 RVA: 0x00AC0A3B File Offset: 0x00ABEC3B
		internal string StorageManagementURI { get; private set; }

		// Token: 0x1700A12D RID: 41261
		// (get) Token: 0x0601F437 RID: 128055 RVA: 0x00AC0A44 File Offset: 0x00ABEC44
		// (set) Token: 0x0601F438 RID: 128056 RVA: 0x00AC0A4C File Offset: 0x00ABEC4C
		internal string ViewOnlineUrlTemplate { get; private set; }

		// Token: 0x1700A12E RID: 41262
		// (get) Token: 0x0601F439 RID: 128057 RVA: 0x00AC0A55 File Offset: 0x00ABEC55
		// (set) Token: 0x0601F43A RID: 128058 RVA: 0x00AC0A5D File Offset: 0x00ABEC5D
		internal string DownloadUrlTemplate { get; private set; }

		// Token: 0x1700A12F RID: 41263
		// (get) Token: 0x0601F43B RID: 128059 RVA: 0x00AC0A66 File Offset: 0x00ABEC66
		// (set) Token: 0x0601F43C RID: 128060 RVA: 0x00AC0A6E File Offset: 0x00ABEC6E
		internal int DownloadStreamingMaxStreamSizeKB { get; private set; }

		// Token: 0x1700A130 RID: 41264
		// (get) Token: 0x0601F43D RID: 128061 RVA: 0x00AC0A77 File Offset: 0x00ABEC77
		// (set) Token: 0x0601F43E RID: 128062 RVA: 0x00AC0A7F File Offset: 0x00ABEC7F
		internal string IrmLibraryId { get; private set; }

		// Token: 0x1700A131 RID: 41265
		// (get) Token: 0x0601F43F RID: 128063 RVA: 0x00AC0A88 File Offset: 0x00ABEC88
		// (set) Token: 0x0601F440 RID: 128064 RVA: 0x00AC0A90 File Offset: 0x00ABEC90
		internal string IrmSupportedFileExtensions { get; private set; }

		// Token: 0x1700A132 RID: 41266
		// (get) Token: 0x0601F441 RID: 128065 RVA: 0x00AC0A99 File Offset: 0x00ABEC99
		// (set) Token: 0x0601F442 RID: 128066 RVA: 0x00AC0AA1 File Offset: 0x00ABECA1
		internal int IrmDownloadBlockSizeKB { get; private set; }

		// Token: 0x1700A133 RID: 41267
		// (get) Token: 0x0601F443 RID: 128067 RVA: 0x00AC0AAA File Offset: 0x00ABECAA
		// (set) Token: 0x0601F444 RID: 128068 RVA: 0x00AC0AB2 File Offset: 0x00ABECB2
		internal string RecycleBinURI { get; private set; }

		// Token: 0x1700A134 RID: 41268
		// (get) Token: 0x0601F445 RID: 128069 RVA: 0x00AC0ABB File Offset: 0x00ABECBB
		// (set) Token: 0x0601F446 RID: 128070 RVA: 0x00AC0AC3 File Offset: 0x00ABECC3
		internal bool DisableReportProblemDialog { get; private set; }

		// Token: 0x1700A135 RID: 41269
		// (get) Token: 0x0601F447 RID: 128071 RVA: 0x00AC0ACC File Offset: 0x00ABECCC
		// (set) Token: 0x0601F448 RID: 128072 RVA: 0x00AC0AD4 File Offset: 0x00ABECD4
		internal string WebPushAppServerPublicKey { get; private set; }

		// Token: 0x1700A136 RID: 41270
		// (get) Token: 0x0601F449 RID: 128073 RVA: 0x00AC0ADD File Offset: 0x00ABECDD
		// (set) Token: 0x0601F44A RID: 128074 RVA: 0x00AC0AE5 File Offset: 0x00ABECE5
		public string CollabVectorClockURI { get; private set; }

		// Token: 0x1700A137 RID: 41271
		// (get) Token: 0x0601F44B RID: 128075 RVA: 0x00AC0AEE File Offset: 0x00ABECEE
		// (set) Token: 0x0601F44C RID: 128076 RVA: 0x00AC0AF6 File Offset: 0x00ABECF6
		internal string SiteTitle { get; private set; }

		// Token: 0x1700A138 RID: 41272
		// (get) Token: 0x0601F44D RID: 128077 RVA: 0x00AC0AFF File Offset: 0x00ABECFF
		// (set) Token: 0x0601F44E RID: 128078 RVA: 0x00AC0B07 File Offset: 0x00ABED07
		internal string LibraryTitle { get; private set; }

		// Token: 0x1700A139 RID: 41273
		// (get) Token: 0x0601F44F RID: 128079 RVA: 0x00AC0B10 File Offset: 0x00ABED10
		// (set) Token: 0x0601F450 RID: 128080 RVA: 0x00AC0B18 File Offset: 0x00ABED18
		internal string TelemetryId { get; private set; }

		// Token: 0x04019B2E RID: 105262
		private const string Namespace = "_api/SPFileSync";

		// Token: 0x04019B2F RID: 105263
		private const string SyncPathFormat = "sync/{0}/";

		// Token: 0x04019B30 RID: 105264
		private const string RootFolderPath = "RootFolder";

		// Token: 0x04019B31 RID: 105265
		private const string ItemsPath = "Items/{ResourceID}";

		// Token: 0x04019B32 RID: 105266
		private const string SignaturePath = "Signature/{ResourceID}";

		// Token: 0x04019B33 RID: 105267
		private const string SubscriptionPath = "Subscription";

		// Token: 0x04019B34 RID: 105268
		private const string StatsPath = "Stats";

		// Token: 0x04019B35 RID: 105269
		private const string DavPath = "{Path}";

		// Token: 0x04019B36 RID: 105270
		private const string s_BlockNewDevicesSubscriptionKey = "BlockNewSyncDevices";

		// Token: 0x04019B37 RID: 105271
		private const string CollabVectorClockPath = "CollabVectorClock/{ResourceID}";
	}
}
