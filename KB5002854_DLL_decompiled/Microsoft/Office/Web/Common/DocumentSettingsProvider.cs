using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using Microsoft.Office.Web.Common.AppSettingsProviders;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Flighting;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common;

public class DocumentSettingsProvider
{
	private const string Unknown = "Unknown";

	private const string OneDriveWshiHostName = "SkyDrive";

	private const string OneDriveWopiHostName = "OneDriveWOPI";

	public const string AdvertisementPaneEnabledParameter = "wdAdPaneIsEnabled";

	private static readonly Dictionary<BaseDocumentRights, string> _clientUserRightsMapping = new Dictionary<BaseDocumentRights, string>
	{
		{
			BaseDocumentRights.Write,
			"W"
		},
		{
			BaseDocumentRights.Publish,
			"P"
		},
		{
			BaseDocumentRights.Review,
			"R"
		}
	};

	private readonly HttpContext _context;

	private readonly ApplicationSettingsProvider _applicationSettingsProvider;

	public int HostOperationHttpStatusCode { get; set; }

	public int FileSourceId { get; set; }

	public int ClusterId { get; set; }

	public bool IsHostCanaryInvalid { get; set; }

	public string HostViewUrl { get; set; }

	public string HostEditUrl { get; set; }

	public bool HasConfigError { get; set; }

	public string ExtraErrorInfo { get; set; }

	public long CheckFileInfoStartTime { get; set; }

	public long CheckFileInfoEndTime { get; set; }

	public bool AreRoamingAppsEnabled { get; set; }

	protected virtual bool SwitcherEnabledForEnvironment => Config.GetClusterSpecificValueWithFallback("SwitcherEnabledForEnvironment", defaultValue: false);

	protected HttpRequest Request => _context.Request;

	public DocumentSettingsProvider(HttpContext context, ApplicationSettingsProvider applicationSettingsProvider)
	{
		_context = context ?? HttpContext.Current;
		_applicationSettingsProvider = applicationSettingsProvider;
	}

	public virtual Dictionary<string, string> GetDocumentCommonSettings(BaseDocument baseDoc, BaseUser user, OfficeApplicationId applicationId)
	{
		Dictionary<string, string> commonMiniCheckedDocumentAndUserSettings = GetCommonMiniCheckedDocumentAndUserSettings(baseDoc, user);
		Dictionary<string, string> flightedAppSettings = GetFlightedAppSettings(baseDoc);
		Dictionary<string, string> sourceDictionary = new Dictionary<string, string>();
		if (baseDoc != null && baseDoc.IsChecked)
		{
			sourceDictionary = GetFullCheckedDocumentSettings(baseDoc, user);
		}
		Dictionary<string, string> otherDocumentSettings = GetOtherDocumentSettings(baseDoc, user, applicationId);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ConfigSettingsUtil.MergeDictionaries(dictionary, commonMiniCheckedDocumentAndUserSettings);
		ConfigSettingsUtil.MergeDictionaries(dictionary, sourceDictionary);
		ConfigSettingsUtil.MergeDictionaries(dictionary, flightedAppSettings);
		ConfigSettingsUtil.MergeDictionaries(dictionary, otherDocumentSettings);
		dictionary.Add("CheckFileInfoStartTime", CheckFileInfoStartTime.ToString());
		dictionary.Add("CheckFileInfoEndTime", CheckFileInfoEndTime.ToString());
		return dictionary;
	}

	public virtual Dictionary<string, string> GetFullCheckedDocumentSettings(BaseDocument baseDoc, BaseUser user)
	{
		return GetCommonFullCheckedDocumentSettings(baseDoc);
	}

	public Dictionary<string, string> GetOtherDocumentSettings(BaseDocument baseDoc, BaseUser user, OfficeApplicationId applicationId)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("WsaData", GenerateBrowserSqmArguments(baseDoc, user, applicationId, _applicationSettingsProvider.IsEmbedPreview, FileSourceId, ClusterId));
		dictionary.Add("DocChatIsEnabled", AApplication.DocChatIsEnabledWithBrsAndHost(baseDoc, ConfigSettingsUtil.IsHeaderHidden(_context.Request.QueryString), _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.BasicChatIsBrsEnabled), _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.DocChatIsBrsEnabled), _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.BasicChatAvailabilityRestrictedByAppAndHost), _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.DocChatIsEditorsTableDependent)).ToString().ToLowerInvariant());
		dictionary.Add("BasicChatIsEnabled", AApplication.BasicChatIsEnabledWithBrsAndHost(baseDoc, ConfigSettingsUtil.IsHeaderHidden(_context.Request.QueryString), _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.BasicChatIsBrsEnabled), _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.BasicChatAvailabilityRestrictedByAppAndHost)).ToString().ToLowerInvariant());
		dictionary.Add("InsightsIsEnabled", InsightsIsEnabledBrsAndHost(_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.IsInsightsEnabled), baseDoc).ToString());
		if (IsHostCanaryInvalid)
		{
			dictionary.Add("InvalidHostCanary", "true");
		}
		AddSwitcherControlAppSettings(baseDoc, dictionary);
		AddPrivacyDialogAppSettings(baseDoc, dictionary);
		return dictionary;
	}

	public bool ShouldShowSwitcher(BaseDocument baseDoc)
	{
		if (SwitcherEnabledForEnvironment && _applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.SwitcherEnabledForApp))
		{
			return SwitcherEnabledForHost(baseDoc);
		}
		return false;
	}

	public virtual bool SkipTemplateUploadInCreateNew(BaseDocument baseDoc)
	{
		return false;
	}

	public static Dictionary<string, string> GetCommonFullCheckedDocumentSettings(BaseDocument baseDoc)
	{
		if (baseDoc != null && !baseDoc.IsChecked)
		{
			Log.TraceTag(23210125u, (LogCategory)385, Log.Level.Warning, "baseDoc should be full-checked.");
		}
		bool flag = false;
		if (baseDoc != null && !string.IsNullOrEmpty(baseDoc.FileSource) && Config.TryGetValue<List<string>>("OfficeTrialOfferHostsEnableList", out var value))
		{
			foreach (string item in value)
			{
				if (item.Equals(baseDoc.FileSource, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					break;
				}
			}
		}
		return new Dictionary<string, string>
		{
			{
				"FileSource",
				(baseDoc == null) ? string.Empty : baseDoc.FileSource
			},
			{
				"HostNameToIncludeInSavedStatus",
				baseDoc?.HostNameToIncludeInSavedStatus
			},
			{
				"PrivacyUrl",
				(baseDoc == null) ? string.Empty : baseDoc.PrivacyUrl
			},
			{
				"TermsUrl",
				(baseDoc == null) ? string.Empty : baseDoc.TermsOfUseUrl
			},
			{
				"CloseUrl",
				(baseDoc == null) ? string.Empty : baseDoc.CloseUrl
			},
			{
				"CloseButtonClosesWindow",
				(baseDoc == null) ? "false" : baseDoc.CloseButtonClosesWindow.ToString()
			},
			{
				"OpenInClientEditOnly",
				(baseDoc == null) ? "false" : baseDoc.OpenInClientEditOnly.ToString().ToLowerInvariant()
			},
			{
				"FilePropertiesUrl",
				(baseDoc == null) ? string.Empty : baseDoc.FilePropertiesUrl
			},
			{
				"FilePropertiesPostMessage",
				(baseDoc == null) ? "false" : baseDoc.FilePropertiesPostMessage.ToString().ToLowerInvariant()
			},
			{
				"FileSharingUrl",
				(baseDoc == null) ? string.Empty : baseDoc.FileSharingUrl
			},
			{
				"FileSharingPostMessage",
				(baseDoc == null) ? "false" : baseDoc.FileSharingPostMessage.ToString().ToLowerInvariant()
			},
			{
				"WorkflowType",
				(baseDoc == null) ? WorkflowType.None.ToString() : baseDoc.WorkflowType.ToString()
			},
			{
				"WorkflowPostMessage",
				(baseDoc == null) ? "false" : baseDoc.WorkflowPostMessage.ToString().ToLowerInvariant()
			},
			{
				"WorkflowUrl",
				(baseDoc == null) ? string.Empty : baseDoc.WorkflowUrl
			},
			{
				"CopyAndEditUrl",
				(baseDoc == null) ? string.Empty : baseDoc.CopyAndEditUrl
			},
			{
				"CopyAndEditPostMessage",
				(baseDoc == null) ? "false" : baseDoc.CopyAndEditPostMessage.ToString().ToLowerInvariant()
			},
			{
				"EditModePostMessage",
				(baseDoc == null) ? "false" : baseDoc.EditModePostMessage.ToString().ToLowerInvariant()
			},
			{
				"EditNotificationIsEnabled",
				Config.GetValue("EditNotificationIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"EditNotificationPostMessageIsEnabled",
				(baseDoc == null) ? "false" : baseDoc.EditNotificationPostMessage.ToString().ToLowerInvariant()
			},
			{
				"RedeemForCommentingPostMessage",
				(baseDoc == null) ? "false" : baseDoc.RedeemForCommentingPostMessage.ToString().ToLowerInvariant()
			},
			{
				"SignInCommandPostMessage",
				(baseDoc == null) ? "false" : baseDoc.SignInCommandPostMessage.ToString().ToLowerInvariant()
			},
			{
				"AppCatalogUrl",
				(baseDoc == null) ? string.Empty : baseDoc.AppCatalogUrl
			},
			{
				"DownloadACopyUrl",
				(baseDoc == null) ? string.Empty : baseDoc.DownloadACopyUrl
			},
			{
				"DirectInvokeDAVUrl",
				(baseDoc == null) ? string.Empty : baseDoc.DirectInvokeDAVUrl
			},
			{
				"OfficeTrialOfferEnabled",
				(flag && Config.GetValue("OfficeTrialOfferEnabled", defaultValue: false)).ToString()
			},
			{
				"OICEncodeUrlIsEnabled",
				(baseDoc?.IsOICEncodeUrlAllowed ?? false).ToString()
			},
			{
				"MacOfficeTrialOfferEnabled",
				(flag && Config.GetValue("MacOfficeTrialOfferEnabled", defaultValue: false)).ToString()
			},
			{
				"DownloadCopyOnOpenInClient",
				(baseDoc == null) ? "false" : baseDoc.DownloadCopyOnOpenInClient.ToString().ToLowerInvariant()
			},
			{
				"BreadcrumbBrandName",
				(baseDoc == null) ? string.Empty : baseDoc.BreadcrumbBrandName
			},
			{
				"BreadcrumbBrandUrl",
				(baseDoc == null) ? string.Empty : baseDoc.BreadcrumbBrandUrl
			},
			{
				"BreadcrumbFolderName",
				(baseDoc == null) ? string.Empty : baseDoc.BreadcrumbFolderName
			},
			{
				"BreadcrumbFolderUrl",
				(baseDoc == null) ? string.Empty : baseDoc.BreadcrumbFolderUrl
			},
			{
				"BreadcrumbDocName",
				(baseDoc == null) ? string.Empty : baseDoc.BreadcrumbDocName
			},
			{
				"SignoutUrl",
				(baseDoc == null) ? string.Empty : baseDoc.SignoutUrl
			},
			{
				"SignInUrl",
				(baseDoc == null) ? string.Empty : baseDoc.SignInUrl
			},
			{
				"FileEmbedCommandUrl",
				(baseDoc == null) ? string.Empty : baseDoc.FileEmbedCommandUrl
			},
			{
				"HostEmbeddedViewUrl",
				(baseDoc == null) ? string.Empty : baseDoc.HostEmbeddedViewUrl
			},
			{
				"FileEmbedCommandPostMessage",
				(baseDoc == null) ? "false" : baseDoc.FileEmbedCommandPostMessage.ToString().ToLowerInvariant()
			},
			{
				"FileVersionUrl",
				(baseDoc == null) ? string.Empty : baseDoc.FileVersionUrl
			},
			{
				"FileVersionPostMessage",
				(baseDoc == null) ? "false" : baseDoc.FileVersionPostMessage.ToString().ToLowerInvariant()
			},
			{
				"ReplyWithChangesUrl",
				(baseDoc == null) ? string.Empty : baseDoc.ReplyWithChangesUrl
			},
			{
				"ReplyWithChangesPostMessage",
				(baseDoc == null) ? "false" : baseDoc.ReplyWithChangesPostMessage.ToString().ToLowerInvariant()
			},
			{
				"OpenInClientCommandUrl",
				(baseDoc == null) ? string.Empty : baseDoc.OpenInClientCommandUrl
			},
			{
				"OpenInClientPostMessage",
				(baseDoc == null) ? "false" : baseDoc.OpenInClientPostMessage.ToString().ToLowerInvariant()
			},
			{
				"PreferPostMessageOverCommandUrlForOpenInClient",
				Config.GetValue("PreferPostMessageOverCommandUrlForOpenInClient", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"ClosePostMessage",
				(baseDoc == null) ? "false" : baseDoc.ClosePostMessage.ToString().ToLowerInvariant()
			},
			{
				"ReportAbuseUrl",
				(baseDoc == null) ? string.Empty : baseDoc.ReportAbuseUrl
			},
			{
				"IrmPolicyTitle",
				(baseDoc == null) ? string.Empty : baseDoc.IrmPolicyTitle
			},
			{
				"IrmPolicyDescription",
				(baseDoc == null) ? string.Empty : baseDoc.IrmPolicyDescription
			},
			{
				"PostMessageOrigin",
				(baseDoc == null) ? string.Empty : baseDoc.PostMessageOrigin
			},
			{
				"HostSupportsFileRename",
				(Config.GetClusterSpecificValueWithFallback("RenameFileIsEnabled", defaultValue: false) && baseDoc != null && baseDoc.SupportsRename).ToString().ToLowerInvariant()
			},
			{
				"HostSupportsInsertOnlinePictureFromHost",
				(Config.GetClusterSpecificValueWithFallback("InsertOnlinePictureFromHostEnabled", defaultValue: false) && baseDoc != null && baseDoc.InsertOnlinePicturePostMessage).ToString().ToLowerInvariant()
			},
			{
				"UserCanRenameFile",
				(baseDoc?.UserCanRename ?? false).ToString().ToLowerInvariant()
			},
			{
				"FileNameMaxLength",
				(baseDoc == null) ? "250" : baseDoc.FileNameMaxLength.ToString()
			},
			{
				"IsFullAppSettings",
				(baseDoc == null) ? "false" : baseDoc.IsChecked.ToString()
			},
			{
				"IsEditAndReplyFlow",
				(baseDoc == null) ? "false" : baseDoc.IsEditAndReplyFlow.ToString()
			},
			{
				"UserCanWriteRelative",
				(baseDoc?.UserCanWriteRelative ?? false).ToString().ToLowerInvariant()
			},
			{
				"SupportsEditing",
				(baseDoc?.SupportsEditing ?? false).ToString().ToLowerInvariant()
			},
			{
				"LoggableUserId",
				(baseDoc == null) ? string.Empty : baseDoc.LoggableUserId
			},
			{
				"LoggableOwnerId",
				(baseDoc == null) ? string.Empty : baseDoc.LoggableOwnerId
			},
			{
				"IsAnonymousUser",
				(baseDoc?.IsAnonymousUser ?? false).ToString().ToLowerInvariant()
			},
			{
				"IsAppsForOfficeSingleSignOnSupportedOnHost",
				(baseDoc == null) ? "false" : baseDoc.IsAppsForOfficeSingleSignOnSupportedOnHost.ToString().ToLowerInvariant()
			},
			{
				"SafeLinksHashedUserId",
				(baseDoc == null) ? "" : baseDoc.GetSafeLinksHashedLoggableUserId
			},
			{
				"IsContactsResolutionEnabled",
				IsContactsResolutionEnabled(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"SupportsCheckUserAccess",
				(baseDoc == null) ? "false" : baseDoc.SupportsCheckUserAccess.ToString().ToLowerInvariant()
			},
			{
				"SupportsGrantUserAccess",
				(baseDoc == null) ? "false" : baseDoc.SupportsGrantUserAccess.ToString().ToLowerInvariant()
			},
			{
				"PermissionsPostMessage",
				(baseDoc == null) ? "false" : baseDoc.PermissionsPostMessage.ToString().ToLowerInvariant()
			},
			{
				"PeopleEndPointIsEnabled",
				Config.GetClusterSpecificValueWithFallback("PeopleEndPointIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"AtMentionsFloodGateCampaignIsEnabled",
				Config.GetClusterSpecificValueWithFallback("AtMentionsFloodGateCampaignIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"IsDataLossPreventionEnabledForUser",
				(baseDoc == null) ? "false" : baseDoc.GetDataLossPreventionEnabledStatus.ToString().ToLowerInvariant()
			},
			{
				"IsSafeLinksEnabledForUser",
				(baseDoc == null) ? "false" : baseDoc.GetSafeLinksEnabledStatus.ToString().ToLowerInvariant()
			},
			{
				"DisableWholeAppsForOfficeFeature",
				Config.GetClusterSpecificValueWithFallback("DisableWholeAppsForOfficeFeature", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"FreemiumUpsellMode",
				CalculateFreemiumUpsellMode(baseDoc)
			},
			{
				"RenamedFileCheckerMaxCachedAgeInMs",
				Config.GetValue("RenamedFileCheckerMaxCachedAgeInMs", 360000).ToString().ToLowerInvariant()
			},
			{
				"RenamedFileCheckerPingIntervalInMs",
				Config.GetValue("RenamedFileCheckerPingIntervalInMs", 120000).ToString().ToLowerInvariant()
			}
		};
	}

	private static string CalculateFreemiumUpsellMode(BaseDocument baseDoc)
	{
		bool num = baseDoc.ApplicationFeatureIsEnabled("UpsellFeature_ShowFreemiumUpsellButton");
		bool flag = baseDoc.ApplicationFeatureIsEnabled("UpsellFeature_ShowPremiumBadgeButton");
		string result = "ShowNothing";
		if (num)
		{
			result = "ShowUpsell";
		}
		else if (flag)
		{
			result = "ShowBadge";
		}
		return result;
	}

	private static bool IsContactsResolutionEnabled(BaseDocument baseDoc)
	{
		if (baseDoc == null)
		{
			return false;
		}
		return baseDoc.HostContactsResolutionMode != BaseDocument.ContactsResolutionMode.Unknown;
	}

	protected virtual IList<IAppSettingsProvider> GetFlightedAppSettingsProviders(BaseDocument baseDoc)
	{
		return new List<IAppSettingsProvider>
		{
			(IAppSettingsProvider)new UnifiedHeaderAppSettingsProvider(),
			(IAppSettingsProvider)new TellMeCommandHookFlightingAttendant(),
			(IAppSettingsProvider)new WacLiveBooksSafeLinksFlightingAttendant(),
			(IAppSettingsProvider)new WacLabelingPoliciesFlightingAttendant(),
			(IAppSettingsProvider)new LogUniqueIdOnStaticContentRequestFlightingAttendant(),
			(IAppSettingsProvider)new WacRenamedFileCheckerFlightingAttendant()
		};
	}

	protected virtual bool ShowFeedbackButtonEnabled(BaseDocument baseDoc, BaseUser user)
	{
		if (CustomerFeedbackUtil.IsFeedbackEnabled(baseDoc, user.RegionalSettings.UICulture))
		{
			return !_applicationSettingsProvider.IsNoChrome;
		}
		return false;
	}

	protected virtual bool IsHelpDisabled(BaseDocument baseDoc)
	{
		if (baseDoc != null)
		{
			if (baseDoc.TenantId.Length <= 0 || !ConfigSettingsUtil.ListValueContainsEntry("AssistancePaneTenantOptoutList", baseDoc.TenantId))
			{
				return baseDoc.SuppressHelp;
			}
			return true;
		}
		return false;
	}

	protected virtual bool ReadFromMruIsEnabled(BaseDocument baseDoc)
	{
		if (_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.OpenDocumentUIBRSSettingIsEnabled) && !_applicationSettingsProvider.IsEmbedded && baseDoc != null)
		{
			return baseDoc.SupportsMruServiceRead;
		}
		return false;
	}

	protected virtual Dictionary<string, string> GetCommonMiniCheckedDocumentAndUserSettings(BaseDocument baseDoc, BaseUser user)
	{
		if (baseDoc != null && !baseDoc.IsMiniChecked && !baseDoc.IsChecked)
		{
			Log.TraceTag(23210126u, (LogCategory)385, Log.Level.Warning, "baseDoc should be mini-checked or full-checked.");
		}
		string empty = string.Empty;
		bool flag = false;
		if (baseDoc != null)
		{
			empty = baseDoc.BestGuessUserFriendlyName;
			flag = baseDoc.UserNameUnknown;
		}
		else
		{
			empty = AApplication.GetResourceString("UnknownUserUsername", user.RegionalSettings.UICultureForResx);
			flag = true;
		}
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{
				"BaseDocQuerySignatureWithoutVersion",
				(baseDoc == null) ? string.Empty : baseDoc.QuerySignatureWithoutVersion
			},
			{
				"RequiresCheckout",
				(baseDoc != null) ? baseDoc.RequiresCheckout.ToString().ToLowerInvariant() : "false"
			},
			{
				"SuppressHelp",
				IsHelpDisabled(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"ShowFeedback",
				ShowFeedbackButtonEnabled(baseDoc, user).ToString()
			},
			{
				"SystemInitiatedFeedbackIsEnabled",
				Config.GetValue("SystemInitiatedFeedbackIsEnabled", defaultValue: false).ToString()
			},
			{
				"WebEditingEnabled",
				(baseDoc?.WebEditingEnabled ?? true).ToString().ToLowerInvariant()
			},
			{
				"NeedsSignOutChecking",
				user.NeedsSignOutChecking.ToString().ToLowerInvariant()
			},
			{
				"FeedbackDescription",
				(baseDoc == null) ? "Unknown" : baseDoc.FeedbackDescription
			},
			{ "UserName", empty },
			{
				"UserNameUnknown",
				flag.ToString().ToLowerInvariant()
			},
			{
				"ProtectInClient",
				(baseDoc?.ProtectInClient ?? false).ToString().ToLowerInvariant()
			},
			{
				"RoamingAppsAreEnabled",
				AreRoamingAppsEnabled.ToString().ToLowerInvariant()
			},
			{
				"AccessTokenParam",
				(baseDoc == null) ? string.Empty : baseDoc.AccessTokenParamName
			},
			{ "ExtraErrorInfo", ExtraErrorInfo },
			{
				"ConfigError",
				HasConfigError.ToString(CultureInfo.InvariantCulture)
			},
			{
				"DocumentPermissions",
				GetClientPermissionsList(baseDoc)
			},
			{
				"LimitedEdit",
				(baseDoc == null) ? "false" : baseDoc.LimitedEdit.ToString().ToLowerInvariant()
			},
			{
				"HostAuthenticatesUsersDuringOpenInClient",
				(baseDoc == null) ? "false" : baseDoc.HostAuthenticatesUsersDuringOpenInClient.ToString().ToLowerInvariant()
			},
			{
				"NewDocumentDestinationHost",
				GetNewDocumentDestinationHost(baseDoc)
			},
			{
				"IsNewDocumentTemplateUIEnabled",
				IsNewDocumentTemplateUIEnabled(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"IsTellMeUpSellEnterpriseEnabled",
				IsTellMeUpSellEnterpriseEnabled(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"ReadFromMruIsEnabled",
				ReadFromMruIsEnabled(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"UpdateMruIsEnabled",
				UpdateMruIsEnabled(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"OpenMenuBrowseMoreHostUrl",
				AApplication.GetOpenMenuBrowseMoreHostUrl(baseDoc)
			},
			{
				"OpenMenuBrowseMoreHostName",
				AApplication.GetOpenMenuBrowseMoreHostName(baseDoc, user.RegionalSettings.UICultureForResx)
			},
			{
				"SupportsGetMoreInfoForPersonalStorage",
				AApplication.SupportsGetMoreInfoForPersonalStorage(baseDoc).ToString()
			},
			{
				"ShouldShowSwitcher",
				ShouldShowSwitcher(baseDoc).ToString().ToLowerInvariant()
			},
			{
				"FlightId",
				(baseDoc == null) ? string.Empty : baseDoc.FlightId
			},
			{
				"HostSendReadyToAcceptPostMessage",
				AApplication.ConfigSettingListValueContainsEntry("HostSendReadyToAcceptPostMessage", baseDoc).ToString().ToLowerInvariant()
			},
			{
				"FileName",
				GetFileName(baseDoc)
			},
			{
				"IsSkyDrive",
				(baseDoc == null) ? "false" : (baseDoc.FileSource.Equals("SkyDrive", StringComparison.OrdinalIgnoreCase) || baseDoc.FileSource.Equals("OneDriveWOPI", StringComparison.OrdinalIgnoreCase)).ToString().ToLowerInvariant()
			},
			{
				"HideAppsExtensionUrl",
				(baseDoc == null) ? "" : baseDoc.HideAppsExtensionUrl
			},
			{
				"TenantId",
				(baseDoc == null) ? "" : baseDoc.TenantId
			}
		};
		int value = Config.GetValue("FloodgateUIAutoDismissTimeEnum", -1);
		if (value >= 0)
		{
			dictionary["FloodgateUIAutoDismissTimeEnum"] = value.ToString();
		}
		if (IsShowAdvertisementPaneEnabled(baseDoc) && IsAdvertisementPaneEnabled())
		{
			dictionary["IsShowAdvertisementPaneEnabled"] = IsShowAdvertisementPaneEnabled(baseDoc).ToString().ToLowerInvariant();
			dictionary["O365AdPaneShowingDuration"] = Config.GetValue("O365AdPaneShowingDuration", 60).ToString(CultureInfo.InvariantCulture);
			dictionary["O365PromotionHasStarted"] = IsGallatinPromotionStarted().ToString().ToLowerInvariant();
			dictionary["O365AdvertisementIsEnabled"] = IsAdvertisementPaneEnabled().ToString().ToLowerInvariant();
			dictionary["O365AdPaneRedirectedURL"] = Config.GetClusterSpecificValueWithFallback("O365AdPaneRedirectedURL", string.Empty).ToString(CultureInfo.InvariantCulture);
		}
		return dictionary;
	}

	private Dictionary<string, string> GetFlightedAppSettings(BaseDocument baseDoc)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (baseDoc != null)
		{
			foreach (IAppSettingsProvider flightedAppSettingsProvider in GetFlightedAppSettingsProviders(baseDoc))
			{
				Dictionary<string, string> appSettings = flightedAppSettingsProvider.GetAppSettings(baseDoc);
				dictionary = dictionary.Union(appSettings).ToDictionary((KeyValuePair<string, string> pair) => pair.Key, (KeyValuePair<string, string> pair) => pair.Value);
			}
		}
		return dictionary;
	}

	private string GetNewDocumentDestinationHost(BaseDocument baseDoc)
	{
		if (baseDoc == null || !_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.NewDocumentUIBRSSettingIsEnabled) || _applicationSettingsProvider.IsEmbedded)
		{
			return string.Empty;
		}
		return baseDoc.NewDocumentDestinationHost;
	}

	private bool IsNewDocumentTemplateUIEnabled(BaseDocument baseDoc)
	{
		if (_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.NewDocumentTemplateUIBRSSettingIsEnabled) && baseDoc != null)
		{
			return baseDoc.NewDocumentTemplateUIEnabled;
		}
		return false;
	}

	private bool IsTellMeUpSellEnterpriseEnabled(BaseDocument baseDoc)
	{
		return baseDoc?.IsTellMeUpSellEnterpriseAllowed ?? false;
	}

	private bool UpdateMruIsEnabled(BaseDocument baseDoc)
	{
		if (_applicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.MruUpdateRequestBRSSettingIsEnabled) && (!_applicationSettingsProvider.IsEmbedded || baseDoc.ApplicationId == OfficeApplicationId.WebOneNote) && baseDoc != null)
		{
			return baseDoc.SupportsMruServiceWrite;
		}
		return false;
	}

	private bool SwitcherEnabledForHost(BaseDocument baseDoc)
	{
		if (baseDoc == null)
		{
			return false;
		}
		if (!baseDoc.SwitcherEnabledForHost)
		{
			return UnifiedHeaderAppSettingsProvider.UseO365ShellService(baseDoc);
		}
		return true;
	}

	private static string GetClientPermissionsList(BaseDocument doc)
	{
		if (doc == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<BaseDocumentRights, string> item in _clientUserRightsMapping)
		{
			if ((doc.PinnedUsersRights & item.Key) != BaseDocumentRights.None)
			{
				stringBuilder.Append(item.Value);
			}
		}
		return stringBuilder.ToString();
	}

	public static string GetFileName(BaseDocument baseDoc)
	{
		string text = string.Empty;
		if (baseDoc != null)
		{
			text = baseDoc.FileName;
		}
		if (string.IsNullOrEmpty(text))
		{
			Log.TraceTag(36726296u, (LogCategory)385, Log.Level.Warning, "Unable to retrieve file name from.");
		}
		return text;
	}

	public static string GenerateBrowserSqmArguments(BaseDocument baseDoc, BaseUser user, OfficeApplicationId applicationId, bool isEmbedPreview, int fileSourceId, int clusterId = 0)
	{
		bool bsqmEnabled;
		bool qosEnabled;
		List<uint> qosCriterias;
		if (!isEmbedPreview)
		{
			WacSqmControl.GetSqmSettings(applicationId, user, out bsqmEnabled, out qosEnabled, out qosCriterias);
		}
		else
		{
			bsqmEnabled = false;
			qosEnabled = false;
			qosCriterias = null;
		}
		string value = Config.GetValue("BSqmDispatcherUrl", string.Empty);
		WireSerializer wireSerializer = new WireSerializer();
		wireSerializer.AddValue("Dispatcher", value);
		wireSerializer.AddValue("Enabled", bsqmEnabled);
		wireSerializer.AddValue("StartTime", DateTime.UtcNow.ToFileTimeUtc());
		wireSerializer.AddValue("FlightId", (baseDoc == null) ? string.Empty : baseDoc.FlightId);
		string tohash = string.Empty;
		if (baseDoc != null)
		{
			fileSourceId = baseDoc.FileSourceId;
			clusterId = baseDoc.ClusterId;
			tohash = baseDoc.FileExtension ?? "UnableToParseFileExtension";
		}
		wireSerializer.AddValue("InitialDP", new Dictionary<uint, uint>
		{
			{
				8473u,
				(uint)WacSqmControl.GetWacHostId()
			},
			{
				9104u,
				(uint)fileSourceId
			},
			{
				9902u,
				(uint)clusterId
			},
			{
				9112u,
				(uint)Sqm.HashStringForSqm(tohash)
			},
			{
				9236u,
				(uint)user.RegionalSettings.RequestedUILcid
			}
		});
		wireSerializer.AddValue("SqmQoSEnabled", qosEnabled);
		wireSerializer.AddValue("SqmQoSDataPoints", qosCriterias);
		return "{" + wireSerializer.Serialization + "}";
	}

	private bool InsightsIsEnabledBrsAndHost(bool insightsBrsIsEnabled, BaseDocument baseDoc)
	{
		if (baseDoc == null)
		{
			return false;
		}
		if (Config.GetClusterSpecificValueWithFallback("InsightsAutomationModeIsEnabled", defaultValue: false))
		{
			return true;
		}
		if (insightsBrsIsEnabled)
		{
			if (!AApplication.ConfigSettingListValueContainsEntry("AdditionalMicrosoftServicesHostAllowList", baseDoc))
			{
				return baseDoc.AllowAdditionalMicrosoftServices;
			}
			return true;
		}
		return false;
	}

	private void AddSwitcherControlAppSettings(BaseDocument baseDoc, Dictionary<string, string> appSettings)
	{
		if (ShouldShowSwitcher(baseDoc))
		{
			bool useO365ShellService = UnifiedHeaderAppSettingsProvider.UseO365ShellService(baseDoc);
			AApplication.GetSwitcherHtmlAndCss(AApplication.GetSharedResourcePath(_applicationSettingsProvider.CommonImageBase, string.Empty), useO365ShellService, out var switcherHtml, out var switcherLocalizedCss);
			appSettings.Add("SwitcherHtml", switcherHtml);
			appSettings.Add("SwitcherLocalizedCss", switcherLocalizedCss);
		}
	}

	private void AddPrivacyDialogAppSettings(BaseDocument baseDoc, Dictionary<string, string> appSettings)
	{
		PrivacyDialogSettings privacyDialogSettings = new PrivacyDialogSettings(baseDoc, _context);
		appSettings.Add("ShowPrivacyDialog", privacyDialogSettings.ShowDialog.ToString().ToLowerInvariant());
		appSettings.Add("PrivacyDialogText", privacyDialogSettings.PrivacyDialogText);
		appSettings.Add("PrivacyDialogLinkText", privacyDialogSettings.PrivacyDialogLinkText);
		appSettings.Add("PrivacyDialogTitleText", privacyDialogSettings.PrivacyDialogTitleText);
		appSettings.Add("PrivacyDialogFwlinkId", privacyDialogSettings.PrivacyDialogFwlinkId);
		appSettings.Add("PrivacyCookieDomain", privacyDialogSettings.PrivacyCookieDomain);
		appSettings.Add("PrivacyDialogShouldCheckRoaming", privacyDialogSettings.ShouldCheckRoaming.ToString().ToLowerInvariant());
		appSettings.Add("PrivacyDialogCanWriteServerSettings", privacyDialogSettings.CanWriteServerSettings.ToString().ToLowerInvariant());
		appSettings.Add("PrivacyDialogCurrentVersion", privacyDialogSettings.CurrentVersion.ToString(CultureInfo.InvariantCulture));
		appSettings.Add("PrivacyDialogAlreadySeen", privacyDialogSettings.PrivacyDialogAlreadySeen.ToString().ToLowerInvariant());
		if (IsPowerPointBroadcast(baseDoc))
		{
			appSettings["ShowPrivacyDialog"] = bool.FalseString.ToLowerInvariant();
			appSettings["ShowFeedback"] = bool.FalseString.ToLowerInvariant();
		}
	}

	private bool IsPowerPointBroadcast(BaseDocument baseDoc)
	{
		if (baseDoc != null && _context != null && _context.Request != null && (baseDoc.ApplicationId == OfficeApplicationId.WebPowerPointBroadcast || (string.Equals(_context.Request.QueryString["PowerPointView"], "ChromelessView", StringComparison.OrdinalIgnoreCase) && string.Equals(_context.Request.QueryString["usb"], "false", StringComparison.OrdinalIgnoreCase))))
		{
			return true;
		}
		return false;
	}

	private bool IsShowAdvertisementPaneEnabled(BaseDocument baseDoc)
	{
		return baseDoc?.IsShowAdvertisementPaneAllowed ?? false;
	}

	private bool TryParseGallatinDateToUtc(string dateText, out DateTime dateTime)
	{
		bool num = DateTime.TryParseExact(dateText, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateTime);
		if (num)
		{
			dateTime = dateTime.AddHours(-8.0);
		}
		return num;
	}

	private bool IsGallatinPromotionStarted()
	{
		string value = Config.GetValue("O365GallatinPromotionDuration", string.Empty);
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		string[] array = value.Split(new char[1] { '-' }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || array.Length != 2)
		{
			return false;
		}
		if (!TryParseGallatinDateToUtc(array[0], out var dateTime))
		{
			return false;
		}
		if (!TryParseGallatinDateToUtc(array[1], out var dateTime2))
		{
			return false;
		}
		DateTime utcNow = DateTime.UtcNow;
		if (utcNow >= dateTime)
		{
			return utcNow <= dateTime2;
		}
		return false;
	}

	private bool IsAdvertisementPaneEnabled()
	{
		if (string.Compare(_context.Request.QueryString["wdAdPaneIsEnabled"], "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			return true;
		}
		return Config.GetClusterSpecificValueWithFallback("O365AdvertisementIsEnabled", defaultValue: false);
	}
}
