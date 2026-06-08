using System.Web;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public struct PrivacyDialogSettings
{
	public bool ShowDialog { get; }

	public string PrivacyDialogText { get; }

	public string PrivacyDialogLinkText { get; }

	public string PrivacyDialogTitleText { get; }

	public string PrivacyDialogFwlinkId { get; }

	public string PrivacyCookieDomain { get; }

	public bool ShouldCheckRoaming { get; }

	public bool CanWriteServerSettings { get; }

	public uint CurrentVersion { get; }

	public bool PrivacyDialogAlreadySeen { get; }

	public PrivacyDialogSettings(BaseDocument baseDoc, HttpContext context)
		: this(baseDoc, new HttpContextWrapper(context))
	{
	}

	public PrivacyDialogSettings(BaseDocument baseDoc, HttpContextBase context)
	{
		bool flag = false;
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		string text5 = "";
		bool flag2 = false;
		bool flag3 = false;
		uint clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("O365PrivacyDialogCurrentVersion", 1u);
		bool flag4 = false;
		if (baseDoc != null)
		{
			if (baseDoc.SupportsUserInfo && baseDoc.PrivacyNoticeVersionSeen.HasValue && baseDoc.PrivacyNoticeVersionSeen.Value >= clusterSpecificValueWithFallback)
			{
				flag4 = true;
			}
			bool clusterSpecificValueWithFallback2 = Config.GetClusterSpecificValueWithFallback("O365PrivacyDialogEnabled", defaultValue: false);
			bool clusterSpecificValueWithFallback3 = Config.GetClusterSpecificValueWithFallback("O365PrivacyDialogEnabledForAnonymousUsers", defaultValue: false);
			bool clusterSpecificValueWithFallback4 = Config.GetClusterSpecificValueWithFallback("O365PrivacyDialogEnabledForThirdPartyHosts", defaultValue: false);
			bool flag5 = ConfigSettingsUtil.ListValueContainsEntry("ShowO365PrivacyDialogAllowList", baseDoc.FileSource);
			bool licenseCheckForEditIsEnabled = baseDoc.LicenseCheckForEditIsEnabled;
			bool flag6 = context != null && context.Request != null && (context.Request.QueryString["wd_pn"] == "1" || context.Request.QueryString["wd_pn"] == "2");
			bool flag7 = flag5 || (clusterSpecificValueWithFallback4 && licenseCheckForEditIsEnabled);
			bool flag8 = clusterSpecificValueWithFallback3 || !baseDoc.IsAnonymousUser;
			flag = flag6 || (clusterSpecificValueWithFallback2 && flag7 && flag8);
			bool clusterSpecificValueWithFallback5 = Config.GetClusterSpecificValueWithFallback("O365PrivacyDialogRoamingSettingsEnabled", defaultValue: false);
			flag2 = clusterSpecificValueWithFallback5 && baseDoc.CanUseRoamingSettings;
			flag3 = flag2 || baseDoc.SupportsUserInfo;
			Log.TraceTag(37326863u, (LogCategory)385, Log.Level.Verbose, "Privacy dialog controls: config:{0}, host:{1}, business:{2}, forced:{3}, thirdPartyConfig:{4}, anonymousConfig:{5}, roamingConfig:{6}, canCheckRoaming:{7}, canWriteServerSettings:{8}, currentVersion:{9}, alreadySeen:{10}", clusterSpecificValueWithFallback2, flag5, licenseCheckForEditIsEnabled, flag6, clusterSpecificValueWithFallback4, clusterSpecificValueWithFallback3, clusterSpecificValueWithFallback5, flag2, flag3, clusterSpecificValueWithFallback, flag4);
			if (flag)
			{
				text = AApplication.GetResourceString("PrivacyNoticeDialogText", baseDoc.PinnedUser.RegionalSettings.UICultureForResx);
				text2 = AApplication.GetResourceString("PrivacyNoticeDialogLinkText", baseDoc.PinnedUser.RegionalSettings.UICultureForResx);
				text5 = AApplication.GetResourceString("PrivacyNoticeDialogTitleText", baseDoc.PinnedUser.RegionalSettings.UICultureForResx);
				text3 = Config.GetClusterSpecificValueWithFallback("O365PrivacyDialogFwlinkId", "874529");
				text4 = Config.GetClusterSpecificValueWithFallback("WacAppCluster", "");
			}
		}
		ShowDialog = flag;
		PrivacyDialogText = text;
		PrivacyDialogLinkText = text2;
		PrivacyDialogFwlinkId = text3;
		PrivacyCookieDomain = text4;
		PrivacyDialogTitleText = text5;
		ShouldCheckRoaming = flag2;
		CanWriteServerSettings = flag3;
		CurrentVersion = clusterSpecificValueWithFallback;
		PrivacyDialogAlreadySeen = flag4;
	}
}
