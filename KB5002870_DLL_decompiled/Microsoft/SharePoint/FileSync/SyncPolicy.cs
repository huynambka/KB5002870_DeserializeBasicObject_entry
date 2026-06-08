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

namespace Microsoft.SharePoint.FileSync;

internal class SyncPolicy
{
	private const string Namespace = "_api/SPFileSync";

	private const string SyncPathFormat = "sync/{0}/";

	private const string RootFolderPath = "RootFolder";

	private const string ItemsPath = "Items/{ResourceID}";

	private const string SignaturePath = "Signature/{ResourceID}";

	private const string SubscriptionPath = "Subscription";

	private const string StatsPath = "Stats";

	private const string DavPath = "{Path}";

	private const string s_BlockNewDevicesSubscriptionKey = "BlockNewSyncDevices";

	private const string CollabVectorClockPath = "CollabVectorClock/{ResourceID}";

	internal Version UserAgentVersion { get; set; }

	internal SyncUserAgentType UserAgentType { get; set; }

	public PolicyValueRange PolicyDocumentPollIntervalSeconds { get; private set; }

	public PolicyValueRange PolicyDocumentPrefetchIntervalSeconds { get; private set; }

	public PolicyValueRange BackgroundPollShortIntervalSeconds { get; private set; }

	public PolicyValueRange BackgroundPollLongIntervalSeconds { get; private set; }

	public int UploadBlockSizeKB { get; private set; }

	public int DownloadBlockSizeKB { get; private set; }

	public int MaxClientRequestsPerDay { get; private set; }

	public int MaxClientMBTransferredPerDay { get; private set; }

	public long MaxFileSizeBytes { get; private set; }

	public string HighVisibilityFileExclusionList { get; private set; }

	public string DavUrlTemplate { get; private set; }

	internal string ShareUrlTemplate { get; private set; }

	internal string ShareUrlTemplateV2 { get; private set; }

	public string OfficeExcludeList { get; private set; }

	public string WacUrlTemplate { get; private set; }

	public string SkyDriveURI { get; private set; }

	public string SkyDriveItemsURI { get; private set; }

	public bool QosCollectionEnabled { get; private set; }

	public string HashAlgorithm { get; private set; }

	internal string DavUrlNamespace { get; private set; }

	internal string DavUrlMatchRegex { get; private set; }

	public int MaxUrlLength { get; private set; }

	internal int MaxInlineUploadSizeKB { get; private set; }

	internal string StorageManagementURI { get; private set; }

	internal string ViewOnlineUrlTemplate { get; private set; }

	internal string DownloadUrlTemplate { get; private set; }

	internal int DownloadStreamingMaxStreamSizeKB { get; private set; }

	internal string IrmLibraryId { get; private set; }

	internal string IrmSupportedFileExtensions { get; private set; }

	internal int IrmDownloadBlockSizeKB { get; private set; }

	internal string RecycleBinURI { get; private set; }

	internal bool DisableReportProblemDialog { get; private set; }

	internal string WebPushAppServerPublicKey { get; private set; }

	public string CollabVectorClockURI { get; private set; }

	internal string SiteTitle { get; private set; }

	internal string LibraryTitle { get; private set; }

	internal string TelemetryId { get; private set; }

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
			text = SPHttpUtility.UrlPathEncode(text, allowHashParameter: false);
		}
		string additionalNodes = string.Format(CultureInfo.InvariantCulture, "sync/{0}/", new object[1] { list.ID.ToString("n") });
		string baseUrlPath = SPUrlUtility.CombineUrl(text, "_api/SPFileSync");
		string baseUrlPath2 = SPUrlUtility.CombineUrl(baseUrlPath, additionalNodes);
		SkyDriveURI = SPUrlUtility.CombineUrl(baseUrlPath2, "RootFolder");
		SkyDriveItemsURI = SPUrlUtility.CombineUrl(baseUrlPath2, "Items/{ResourceID}");
		CollabVectorClockURI = SPUrlUtility.CombineUrl(baseUrlPath2, "CollabVectorClock/{ResourceID}");
		MaxUrlLength = SPGlobal.MAX_FULL_URL_LENGTH;
		StorageManagementURI = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/storman.aspx");
		ShareUrlTemplate = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/SkySyncRedir.aspx?Type=1&ResourceId={ResourceID}");
		ViewOnlineUrlTemplate = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/SkySyncRedir.aspx?Type=2&ResourceId={ResourceID}");
		DownloadUrlTemplate = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/download.aspx?UniqueId={ResourceID}");
		ShareUrlTemplateV2 = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb) + "/SkySyncRedir.aspx?Type=3&ResourceId={ResourceID}");
		string text2 = list.ParentWeb.Site.MakeFullUrl(list.RootFolder.ServerRelativeUrl);
		if (flag)
		{
			text2 = SPHttpUtility.UrlPathEncode(text2, allowHashParameter: false);
		}
		DavUrlTemplate = SPUrlUtility.CombineUrl(text2, "{Path}");
		WacUrlTemplate = SPUrlUtility.CombineUrl(text, "?d=w{ResourceID}&cid={hexcid}");
		DavUrlNamespace = text2 + "/";
		DavUrlMatchRegex = EscapeUrlForRegex(text2);
		RecycleBinURI = SPUrlUtility.CombineUrl(text, SPUtility.GetLayoutsFolder(list.ParentWeb));
		RecycleBinURI += ((list.BaseTemplate == SPListTemplateType.MySiteDocumentLibrary) ? "/onedrive.aspx?view=5" : "/RecycleBin.aspx");
		if (context.SyncRequestContext != null && context.SyncRequestContext.EmitIrm)
		{
			IrmLibraryId = list.ID.ToString("B").ToUpperInvariant();
			IrmSupportedFileExtensions = SPInformationRightsManagementSettingsCommon.SupportedExtensions;
		}
		if (!SyncUtils.DisableOfficeMain3418007Fix)
		{
			SiteTitle = list.ParentWeb.Title;
			LibraryTitle = list.Title;
		}
		SPWebApplication webApplication = list.ParentWeb.Site.WebApplication;
		ReadSettingsFromWebApplication(webApplication, list.ParentWeb, context);
		TryParserOff(list);
	}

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
		long maxFileSizeBytes = (long)webApp.MaximumFileSize * 1024L * 1024;
		SyncPolicySettings policySettings = context.PolicySettings;
		DisableReportProblemDialog = policySettings.DisableReportProblemDialog;
		TelemetryId = SPUtility.GetSyncTelemetryId();
		PolicyDocumentPollIntervalSeconds = new PolicyValueRange(policySettings.PolicyDocumentPollIntervalSecondsStart, policySettings.PolicyDocumentPollIntervalSecondsEnd);
		PolicyDocumentPrefetchIntervalSeconds = new PolicyValueRange(policySettings.PolicyDocumentPrefetchIntervalSecondsStart, policySettings.PolicyDocumentPrefetchIntervalSecondsEnd);
		BackgroundPollShortIntervalSeconds = new PolicyValueRange(policySettings.BackgroundPollShortIntervalSecondsStart, policySettings.BackgroundPollShortIntervalSecondsEnd);
		SPUser sPUser = null;
		if (SPUtility.IsMySiteDocumentLibrary(context.List.BaseTemplate) && web.CurrentUser != null && (sPUser = web.Site.GetOwner(bNoAdminCheck: true)) != null && web.CurrentUser.ID == sPUser.ID)
		{
			BackgroundPollLongIntervalSeconds = new PolicyValueRange(policySettings.BackgroundPollLongIntervalSecondsStart, policySettings.BackgroundPollLongIntervalSecondsEnd);
		}
		else
		{
			BackgroundPollLongIntervalSeconds = new PolicyValueRange(policySettings.BackgroundPollLongIntervalSecondsForPermissionsStart, policySettings.BackgroundPollLongIntervalSecondsForPermissionsEnd);
		}
		UploadBlockSizeKB = policySettings.UploadBlockSizeKB;
		DownloadBlockSizeKB = policySettings.DownloadBlockSizeKB;
		MaxClientRequestsPerDay = policySettings.MaxClientRequestsPerDay;
		MaxClientMBTransferredPerDay = policySettings.MaxClientMBTransferredPerDay;
		MaxFileSizeBytes = maxFileSizeBytes;
		HighVisibilityFileExclusionList = policySettings.CalculateHighVisibilityFileExclusionList(context.List);
		OfficeExcludeList = policySettings.OfficeExcludeList;
		QosCollectionEnabled = policySettings.QosCollectionEnabled;
		HashAlgorithm = "XORHash";
		MaxInlineUploadSizeKB = policySettings.MaxInlineUploadSizeKB;
		DownloadStreamingMaxStreamSizeKB = policySettings.DownloadStreamingMaxStreamSizeKB;
		IrmDownloadBlockSizeKB = policySettings.IrmDownloadBlockSizeKB;
		WebPushAppServerPublicKey = GetWebPushAppServerPublicKey(webApp);
	}

	private static void TryParserOff(SPList list)
	{
		if (!ShouldMySiteDocumentListParserBeTurnedOff(list))
		{
			return;
		}
		bool allowUnsafeUpdates = list.ParentWeb.AllowUnsafeUpdates;
		try
		{
			ULS.SendTraceTag(17110297u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SyncPolicy: Turning parser off. SiteId: {0}, ListId: {1}", list.ParentWeb.Site.ID, list.ID);
			list.ParentWeb.AllowUnsafeUpdates = true;
			list.ParserDisabled = true;
			list.Update();
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(17110298u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "TryParserOff: threw an exception updating list {0}", ex.Message);
		}
		finally
		{
			list.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
		}
	}

	private static bool ShouldMySiteDocumentListParserBeTurnedOff(SPList list)
	{
		if (list.ParserDisabled)
		{
			return false;
		}
		if (list.BaseTemplate != SPListTemplateType.MySiteDocumentLibrary)
		{
			ULS.SendTraceTag(17110299u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Don't turn parser off because list is not a MySite library. SiteId: {0}, ListId: {1} Template: {2}", list.ParentWeb.Site.ID, list.ID, list.BaseTemplate);
			return false;
		}
		if (list.ParentWeb.CurrentUser == null)
		{
			ULS.SendTraceTag(17110300u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Don't turn parser off because current user is null.");
			return false;
		}
		if (!list.ParentWeb.CurrentUser.IsSiteAdmin)
		{
			ULS.SendTraceTag(17110301u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Don't turn parser off because current user is not a site admin.");
			return false;
		}
		ULS.SendTraceTag(17110302u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Parser is enabled on a MySite library.  See if we can turn it off. SiteId: {0}, ListId: {1}", list.ParentWeb.Site.ID, list.ID);
		return true;
	}

	private static bool IsDefaultParserField(SPField field)
	{
		if (field.Id == SPUtilityInternal.Name_FieldID || field.Id == SPUtilityInternal.Title_FieldID || field.Id == SPUtilityInternal.IsMyDocuments_FieldID || field.Id == SPUtilityInternal.SharedWithInternal_FieldID || field.Id == SPUtilityInternal.ContentType_FieldID)
		{
			return true;
		}
		return false;
	}

	private static bool EnableBlockNewDevices(SPSite site)
	{
		if (SPFarm.CheckFlag((ServerDebugFlags)1054))
		{
			return true;
		}
		if (SPFarm.CheckFlag((ServerDebugFlags)1055) && site.SiteSubscription != null)
		{
			try
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(site.SiteSubscription);
				if (settings != null)
				{
					bool value = false;
					if (settings.TryGetProperty("BlockNewSyncDevices", out value) && value)
					{
						return true;
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(9240970u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.Unexpected, "Calling the subscription settings service failed in a bad way. Site: {0} Subscription: {1} - {2}", site.ID, site.SafeSubScriptionId, ex.ToString());
			}
		}
		return false;
	}

	private static bool IsDisableGrooveTakeoverEnabled()
	{
		if (!SPFarm.CheckFlag((ServerDebugFlags)1076))
		{
			if (SPContext.Current != null)
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.DisableGrooveTakeover);
			}
			return false;
		}
		return true;
	}

	private static bool IsAllowWnsSubscriptionsEnabled()
	{
		bool flag = false;
		return SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AllowWnsSubscriptions);
	}

	private static string GetWebPushAppServerPublicKey(SPWebApplication webApp)
	{
		if (!webApp.WnsConfigurationSettings.WebPushEnabled)
		{
			return null;
		}
		string webPushAppServerPublicKey = webApp.WnsConfigurationSettings.WebPushAppServerPublicKey;
		return WebPushAppServerPublicKeyUtility.ToChannelCreateFormat(webPushAppServerPublicKey);
	}
}
