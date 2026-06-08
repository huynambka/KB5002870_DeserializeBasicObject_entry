using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using System.Web.Script.Serialization;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.CookieCompliance;

namespace Microsoft.Office.Web.Common;

public class ApplicationSettingsProvider
{
	public const string SharedHostNameSetting = "SharedHostNameOverride";

	public const string SharedResourceApplicationRootSetting = "WacSharedResourceApplicationRoot";

	private bool _logHostRequests;

	private bool _logHostRequestsIsSet;

	private string _webAppShortName;

	private string _webAppLongName;

	private readonly ICookieComplianceSettings _cookieComplianceSettings;

	private ApplicationSettings _applicationSettings;

	protected BaseUser BaseUser { get; private set; }

	public bool BootAppFromMiniCheck { get; protected set; }

	public bool LogHostRequests
	{
		get
		{
			if (!_logHostRequestsIsSet)
			{
				_logHostRequests = Config.GetValue("AllowHostRequestLogging", defaultValue: false) && (Config.GetValue("LogHostRequests", defaultValue: false) || string.Compare(WacData["loghostrequests"], "1", StringComparison.OrdinalIgnoreCase) == 0);
				_logHostRequestsIsSet = true;
			}
			return _logHostRequests;
		}
	}

	public string AspNetAjaxScriptsBase { get; private set; }

	public string BrowserWatsonUrl { get; private set; }

	public string BrowserWatsonAdditionalErrorsToReportRegExp { get; private set; }

	public string BrowserWatsonCallstackErrorsToIgnoreRegExp { get; private set; }

	public string BrowserWatsonSkypeErrorsToIgnoreRegExp { get; private set; }

	public string WebServiceBase { get; private set; }

	public string CommonCssBase { get; private set; }

	public string CommonImageBase { get; private set; }

	public string CommonScriptsBase { get; private set; }

	public string CommonScriptsLcidBase { get; private set; }

	public NameValueCollection WacData { get; set; }

	public bool IsEmbedded { get; private set; }

	public bool IsPopout { get; private set; }

	public bool IsNoChrome { get; private set; }

	public bool IsCoreMode { get; private set; }

	public bool DisableFocusOnBoot { get; private set; }

	public bool IsJsApi { get; private set; }

	public bool IsEmbedPreview { get; private set; }

	public virtual bool IsEmbedMode
	{
		get
		{
			if (!IsUIEmbedMode)
			{
				return string.Equals("1", QueryString["embedded"], StringComparison.Ordinal);
			}
			return true;
		}
	}

	public virtual bool IsUIEmbedMode => string.Equals("1", QueryString["uiembed"], StringComparison.Ordinal);

	public virtual string[] UIEmbedDefaultOptions => new string[2] { "hideheader", "enablepostmessage" };

	protected bool HideHeaderInEmbedMode => IsEmbedOptionEnabled("hideheader");

	protected bool HideRibbonInEmbedMode => IsEmbedOptionEnabled("hideribbon");

	protected bool EnablePostMessageInEmbedMode => IsEmbedOptionEnabled("enablepostmessage");

	public PageStatsFlag StatsFlags { get; private set; }

	public string PerfMarkersEnabled { get; private set; }

	public bool CreateNew
	{
		get
		{
			if (!(HttpContext.Current.Request.QueryString["new"] == "1"))
			{
				return HttpContext.Current.Request.QueryString["wdnd"] == "1";
			}
			return true;
		}
	}

	public Dictionary<string, string> BootStrapCommonSettings { get; private set; }

	public Dictionary<string, string> CommonApplicationSettings { get; private set; }

	protected virtual string WebAppShortResourceNameSettingName
	{
		get
		{
			switch (ApplicationId)
			{
			case OfficeApplicationId.WebVisio:
				if (!string.Equals("EditView", QueryString["VisioView"]) || !Config.GetClusterSpecificValueWithFallback("VisioWebEditIsEnabled", defaultValue: false))
				{
					return "VisioWebAppShortResourceName";
				}
				return "VisioWebEditAppShortResourceName";
			case OfficeApplicationId.WebWord:
			case OfficeApplicationId.WebWordBroadcast:
				return "WordWebAppShortResourceName";
			case OfficeApplicationId.WebPowerPoint:
			case OfficeApplicationId.WebPowerPointBroadcast:
				return "PowerPointWebAppShortResourceName";
			default:
				return null;
			}
		}
	}

	protected virtual string WebAppFullResourceNameSettingName
	{
		get
		{
			switch (ApplicationId)
			{
			case OfficeApplicationId.WebVisio:
				if (!string.Equals("EditView", QueryString["VisioView"]) || !Config.GetClusterSpecificValueWithFallback("VisioWebEditIsEnabled", defaultValue: false))
				{
					return "VisioWebAppFullResourceName";
				}
				return "VisioWebEditAppFullResourceName";
			case OfficeApplicationId.WebWord:
			case OfficeApplicationId.WebWordBroadcast:
				return "WordWebAppFullResourceName";
			case OfficeApplicationId.WebPowerPoint:
			case OfficeApplicationId.WebPowerPointBroadcast:
				return "PowerPointWebAppFullResourceName";
			default:
				return null;
			}
		}
	}

	protected virtual string SaveAsToHostWebServiceBase => WebServiceBase;

	protected virtual Dictionary<string, string> StaticContentSettings => new Dictionary<string, string>
	{
		{
			"StaticContentHost",
			HttpHelper.GetStaticContentUrlPrefix()
		},
		{
			"SharedStaticContentHost",
			HttpHelper.GetStaticContentUrlPrefix(includeFixedRelativePath: true, "WacSharedResourceApplicationRoot", "SharedHostNameOverride")
		},
		{
			"StaticContentQueryParameter",
			HttpHelper.StaticContentQueryParameter
		}
	};

	public Lazy<string> Canary => new Lazy<string>(GetCanary);

	public string HostCanarySetting => HostCanary;

	protected virtual string HostCanary => HostEnvironment.MainStorage.GetCanary(HttpContext);

	protected RegionalSettings UserRegionalSettings => BaseUser.RegionalSettings;

	protected NameValueCollection QueryString => HttpContext.Request.QueryString;

	protected HttpContext HttpContext { get; private set; }

	protected string ClientID { get; private set; }

	protected OfficeApplicationId ApplicationId { get; private set; }

	protected string ProofingRequestsBatched { get; private set; }

	public ApplicationSettingsProvider(OfficeApplicationId applicationId, string clientID, HttpContext httpContext = null, BaseUser baseUser = null, ICookieComplianceSettings cookieComplianceSettings = null)
	{
		ApplicationId = applicationId;
		ClientID = clientID;
		HttpContext = httpContext ?? HttpContext.Current;
		BaseUser = baseUser ?? IdentityEnvironment.UserAdapter.GetBaseUser();
		_cookieComplianceSettings = cookieComplianceSettings ?? CookieComplianceBrsSettings.Instance;
	}

	public virtual void Initialize()
	{
		ApplicationSettings.Builder builder = new ApplicationSettings.Builder();
		InitializeApplicationSettings(builder);
		_applicationSettings = builder.GetApplicationSettings();
		IsEmbedded = string.Equals("1", QueryString["embed"]);
		if (IsEmbedded)
		{
			IsEmbedPreview = string.Equals("1", QueryString["wdPreview"]);
		}
		IsPopout = string.Equals("1", QueryString["popout"]);
		IsNoChrome = ConfigSettingsUtil.CheckIsNoChrome(QueryString);
		IsCoreMode = ConfigSettingsUtil.CheckIsCoreMode(QueryString);
		DisableFocusOnBoot = string.Equals("1", QueryString["disableFocusOnBoot"]);
		IsJsApi = string.Equals("1", QueryString["jsApi"]);
		StatsFlags = GetPageStatsFlags(HttpContext.Request);
		WebServiceBase = AApplication.GetConfigurationValue("WebServiceBase");
		AspNetAjaxScriptsBase = AApplication.GetConfigurationValue("AspNetAjaxScriptsBase");
		string configurationValue = AApplication.GetConfigurationValue("CommonCssBase");
		CommonCssBase = string.Format(CultureInfo.InvariantCulture, configurationValue, new object[1] { UserRegionalSettings.UIResourceSubDirectory });
		string configurationValue2 = AApplication.GetConfigurationValue("CommonImageBase");
		CommonImageBase = string.Format(CultureInfo.InvariantCulture, configurationValue2, new object[1] { UserRegionalSettings.UIResourceSubDirectory });
		CommonScriptsBase = AApplication.GetConfigurationValue("CommonScriptsBase");
		string configurationValue3 = AApplication.GetConfigurationValue("CommonScriptsLcidBase");
		CommonScriptsLcidBase = string.Format(CultureInfo.InvariantCulture, configurationValue3, new object[1] { UserRegionalSettings.UIResourceSubDirectory });
		LoadBrowserErrorReporterConfiguration();
		if (WacData == null)
		{
			WacData = MsoSpHttpUtility.ParseWacData(QueryString["wd"]);
		}
		PerfMarkersEnabled = "false";
		if (string.Compare(WacData["perfmarkersenabled"], "true", StringComparison.OrdinalIgnoreCase) == 0)
		{
			PerfMarkersEnabled = "true";
		}
		ProofingRequestsBatched = "10";
	}

	public void InitializeBootstrapSettings(BaseDocument baseDoc)
	{
		if (BootStrapCommonSettings == null)
		{
			BootStrapCommonSettings = GetBootstrapSettings(baseDoc);
		}
	}

	public virtual Dictionary<string, string> GetCommonApplicationSettings(BaseDocument baseDoc)
	{
		if (CommonApplicationSettings != null)
		{
			return CommonApplicationSettings;
		}
		CommonApplicationSettings = new Dictionary<string, string>();
		Dictionary<string, string> commonConfigSettingsNoBaseDocument = GetCommonConfigSettingsNoBaseDocument();
		Dictionary<string, string> clientActivitySettings = GetClientActivitySettings();
		Dictionary<string, string> clientActivityThrottlerSettings = GetClientActivityThrottlerSettings();
		Dictionary<string, string> clientActivityAggregationSettings = GetClientActivityAggregationSettings();
		InitializeBootstrapSettings(baseDoc);
		ConfigSettingsUtil.MergeDictionaries(CommonApplicationSettings, BootStrapCommonSettings);
		ConfigSettingsUtil.MergeDictionaries(CommonApplicationSettings, commonConfigSettingsNoBaseDocument);
		ConfigSettingsUtil.MergeDictionaries(CommonApplicationSettings, clientActivitySettings);
		ConfigSettingsUtil.MergeDictionaries(CommonApplicationSettings, clientActivityThrottlerSettings);
		ConfigSettingsUtil.MergeDictionaries(CommonApplicationSettings, clientActivityAggregationSettings);
		if (baseDoc != null)
		{
			Dictionary<string, string> commonConfigSettingsWithBaseDocument = GetCommonConfigSettingsWithBaseDocument(baseDoc);
			ConfigSettingsUtil.MergeDictionaries(CommonApplicationSettings, commonConfigSettingsWithBaseDocument);
		}
		return CommonApplicationSettings;
	}

	public virtual PageStatsFlag GetPageStatsFlags(HttpRequest httpRequest)
	{
		return PageStatsFlag.None;
	}

	public virtual void SetBootAppFromMiniCheck(BaseDocument baseDocument)
	{
		BootAppFromMiniCheck = false;
	}

	public bool Get(ApplicationSettings.BooleanSettings setting)
	{
		return _applicationSettings.Get(setting);
	}

	public int Get(ApplicationSettings.IntegerSettings setting)
	{
		return _applicationSettings.Get(setting);
	}

	public string GetWebAppBrandedShortName()
	{
		GetWebAppNamesFromKey(out var webAppShortName, out var _);
		string value = null;
		string text = null;
		Config.TryGetValue<string>("WebAppBrandingString", out value);
		if (webAppShortName == null || value == null)
		{
			throw new ArgumentOutOfRangeException("ApplicationId", ApplicationId, "Unsupported application id");
		}
		text = AApplication.GetResourceString(value, UserRegionalSettings.UICultureForResx);
		return webAppShortName.Replace("{brandingstring}", text);
	}

	public void GetWebAppNamesFromKey(out string webAppShortName, out string webAppLongName)
	{
		if (_webAppShortName == null || _webAppLongName == null)
		{
			string value = null;
			string value2 = null;
			Config.TryGetValue<string>(WebAppShortResourceNameSettingName, out value);
			Config.TryGetValue<string>(WebAppFullResourceNameSettingName, out value2);
			if (value2 == null || value == null)
			{
				throw new ArgumentOutOfRangeException("ApplicationId", ApplicationId, "Unsupported application id");
			}
			_webAppShortName = AApplication.GetResourceString(value, UserRegionalSettings.UICultureForResx);
			_webAppLongName = AApplication.GetResourceString(value2, UserRegionalSettings.UICultureForResx);
		}
		webAppShortName = _webAppShortName;
		webAppLongName = _webAppLongName;
	}

	public virtual bool IsEmbedOptionEnabled(string option)
	{
		if (!IsUIEmbedOptionEnabled(option))
		{
			if (IsEmbedMode)
			{
				return string.Equals(QueryString[option], "1", StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return true;
	}

	public virtual bool IsUIEmbedOptionEnabled(string option)
	{
		if (IsUIEmbedMode)
		{
			return Array.IndexOf(UIEmbedDefaultOptions, option) != -1;
		}
		return false;
	}

	protected virtual void InitializeApplicationSettings(ApplicationSettings.Builder builder)
	{
		builder.Set(ApplicationSettings.BooleanSettings.IncludeCommonIntlOnPage, value: true);
	}

	private void LoadBrowserErrorReporterConfiguration()
	{
		BrowserWatsonUrl = AApplication.GetConfigurationValue("BrowserWatsonUrl");
		BrowserWatsonAdditionalErrorsToReportRegExp = Config.GetValue("BrowserWatsonAdditionalErrorsToReportRegExp", "");
		BrowserWatsonCallstackErrorsToIgnoreRegExp = Config.GetValue("BrowserWatsonCallstackErrorsToIgnoreRegExp", "");
		BrowserWatsonSkypeErrorsToIgnoreRegExp = Config.GetValue("BrowserWatsonSkypeErrorsToIgnoreRegExp", "");
	}

	private Dictionary<string, string> GetWebAppNames()
	{
		GetWebAppNamesFromKey(out var webAppShortName, out var webAppLongName);
		return new Dictionary<string, string>
		{
			{ "WebAppShortName", webAppShortName },
			{ "WebAppLongName", webAppLongName }
		};
	}

	protected virtual Dictionary<string, string> GetBootstrapSettings(BaseDocument baseDoc)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{
				"AccessToken",
				MsoSpHttpUtility.GetAccessTokenFromContext(HttpContext)
			},
			{
				"SessionId",
				ConfigSettingsUtil.GetSessionIdFromContextItems(HttpContext)
			},
			{
				"BuildVersion",
				Config.BuildVersion
			},
			{ "WebServiceBase", WebServiceBase },
			{
				"LogHostRequests",
				LogHostRequests.ToString().ToLowerInvariant()
			},
			{
				"ShowPageStats",
				PageStats.CheckFlag(StatsFlags, PageStatsFlag.ShowOnClient).ToString()
			},
			{ "Canary", Canary.Value },
			{
				"UserType",
				MsoSpHttpUtility.GetUserType(HttpContext.Request)
			},
			{
				"WacCluster",
				AApplication.GetMachineCluster()
			},
			{ "HostCanary", HostCanary },
			{
				"SessionStartInfoJson",
				AApplication.GetSessionStartInfoJson(new HttpRequestWrapper(HttpContext.Request))
			},
			{
				"HideHeader",
				ConfigSettingsUtil.IsHeaderHidden(QueryString).ToString().ToLowerInvariant()
			},
			{
				"IsEmbeddedScenario",
				IsEmbedMode.ToString().ToLowerInvariant()
			},
			{
				"PostMessageEmbedded",
				EnablePostMessageInEmbedMode.ToString().ToLowerInvariant()
			},
			{
				"HideHeaderEmbedded",
				HideHeaderInEmbedMode.ToString().ToLowerInvariant()
			},
			{
				"HideRibbonEmbedded",
				HideRibbonInEmbedMode.ToString().ToLowerInvariant()
			}
		};
		if (MsoSpHttpUtility.GetConsentCookieStatusFromHttpContext(HttpContext))
		{
			dictionary.Add("MSCCCookies", _cookieComplianceSettings.EssentialCookies.ToString());
			dictionary.Add("MSCCEnabled", true.ToString(CultureInfo.InvariantCulture).ToLowerInvariant());
			dictionary.Add("MSCCMarkup", MsoSpHttpUtility.GetCookieConsentMarkupFromHttpContext(HttpContext));
			dictionary.Add("WacRootDomain", _cookieComplianceSettings.WacRootDomain);
		}
		ConfigSettingsUtil.MergeDictionaries(dictionary, GetMinimalAppInitializationSettings());
		return dictionary;
	}

	private string GetCanary()
	{
		string result = "";
		try
		{
			result = Microsoft.Office.Web.Common.Canary.Generate();
		}
		catch (BadCanaryConfigurationException)
		{
		}
		return result;
	}

	private string GetHostClickTimeFromRequest()
	{
		string text = HttpContext.Request.QueryString["wdHostClickTime"];
		if (string.IsNullOrEmpty(text))
		{
			text = HttpContext.Request.QueryString["wdNewAndOpenCt"];
		}
		return GetLongFromRequestSafe(text);
	}

	private string GetLongFromRequestSafe(string param)
	{
		if (long.TryParse(param, out var result))
		{
			return result.ToString(CultureInfo.InvariantCulture);
		}
		return null;
	}

	private Dictionary<string, string> GetMinimalAppInitializationSettings()
	{
		Dictionary<string, string> obj = new Dictionary<string, string>
		{
			{ "ClientId", ClientID },
			{
				"Lcid",
				UserRegionalSettings.UICulture.LCID.ToString(CultureInfo.InvariantCulture)
			},
			{
				"RequestedLcid",
				UserRegionalSettings.RequestedUILcid.ToString(CultureInfo.InvariantCulture)
			},
			{ "CommonImageBase", CommonImageBase },
			{ "CommonCssBase", CommonCssBase },
			{ "CommonScriptsBase", CommonScriptsBase },
			{ "CommonScriptsLcidBase", CommonScriptsLcidBase },
			{
				"ShowSessionIdOnError",
				Config.GetValue("ShowSessionIdOnError", defaultValue: false).ToString().ToLowerInvariant()
			}
		};
		ConfigSettingsUtil.MergeDictionaries(obj, StaticContentSettings);
		Dictionary<string, string> webAppNames = GetWebAppNames();
		ConfigSettingsUtil.MergeDictionaries(obj, webAppNames);
		return obj;
	}

	private Dictionary<string, string> GetCommonConfigSettingsNoBaseDocument()
	{
		//IL_093c: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (WacData["ForceTouchRibbon"] != null)
		{
			flag = string.Equals("true", WacData["ForceTouchRibbon"], StringComparison.OrdinalIgnoreCase);
		}
		NumberFormatInfo numberFormat = UserRegionalSettings.DataCulture.NumberFormat;
		string clusterSpecificValue = Config.GetClusterSpecificValue("RoamingSettingsSuffix", "");
		string text = Config.GetValue("WebToadHostname", string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			text = (HttpHelper.IsRequestSsl(HttpContext.Request) ? "https://" : "http://") + text;
		}
		int value = Config.GetValue("BrowserUlsTraceLevel", 50);
		UserAgentInfo userAgentInfo = new UserAgentInfo(HttpContext.Request.UserAgent);
		bool flag2 = Get(ApplicationSettings.BooleanSettings.UseCrossOriginStaticScripts) && Config.GetValue("UseCrossOriginStaticScripts", defaultValue: true);
		long accessTokenTtlFromContext = MsoSpHttpUtility.GetAccessTokenTtlFromContext(HttpContext);
		long accessTokenRemainingMs = MsoSpHttpUtility.GetAccessTokenRemainingMs(accessTokenTtlFromContext);
		CultureInfo cultureInfo = UserRegionalSettings.UICulture;
		if (Config.GetValue("UseDataCultureForDateTimeFormats", defaultValue: true))
		{
			cultureInfo = UserRegionalSettings.DataCulture ?? UserRegionalSettings.UICulture;
		}
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{ "BrowserWatsonUrl", BrowserWatsonUrl },
			{ "BrowserWatsonAdditionalErrorsToReportRegExp", BrowserWatsonAdditionalErrorsToReportRegExp },
			{ "BrowserWatsonCallstackErrorsToIgnoreRegExp", BrowserWatsonCallstackErrorsToIgnoreRegExp },
			{ "BrowserWatsonSkypeErrorsToIgnoreRegExp", BrowserWatsonSkypeErrorsToIgnoreRegExp },
			{
				"ClientRequestManagerMaxConnections",
				Get(ApplicationSettings.IntegerSettings.ClientRequestManagerMaxConnections).ToString(CultureInfo.InvariantCulture)
			},
			{
				"ClientRequestManagerDefaultQueueTimeMs",
				Get(ApplicationSettings.IntegerSettings.ClientRequestManagerDefaultQueueTimeMs).ToString(CultureInfo.InvariantCulture)
			},
			{
				"ClientRequestManagerDefaultSentTimeMs",
				Get(ApplicationSettings.IntegerSettings.ClientRequestManagerDefaultSentTimeMs).ToString(CultureInfo.InvariantCulture)
			},
			{
				"CollectPageStats",
				PageStats.CheckFlag(StatsFlags, PageStatsFlag.CollectOnClient).ToString()
			},
			{
				"BrowserUlsIsEnabled",
				Config.GetValue("BrowserUlsIsEnabled", defaultValue: false).ToString()
			},
			{
				"bULSUploadRetryDelayWhenDisconnectedInMilliseconds",
				Config.GetValue("bULSUploadRetryDelayWhenDisconnectedInMilliseconds", 60000).ToString(CultureInfo.InvariantCulture)
			},
			{
				"BulsUploadFrequencyInMs",
				Config.GetValue("BulsUploadFrequencyInMs", 60000).ToString(CultureInfo.InvariantCulture)
			},
			{
				"BulsClientRequestManagerQueueTimeInMS",
				Config.GetValue("BulsClientRequestManagerQueueTimeInMS", 30000).ToString(CultureInfo.InvariantCulture)
			},
			{
				"BrowserUlsTraceLevel",
				value.ToString(CultureInfo.InvariantCulture)
			},
			{
				"OfficeApplicationId",
				ApplicationId.ToString("D")
			},
			{
				"OfficeApplicationName",
				ApplicationId.ToString("G")
			},
			{
				"IsEmbedded",
				IsEmbedded.ToString().ToLowerInvariant()
			},
			{
				"UseParentHelpFunction",
				Config.GetValue("UseParentHelpFunction", defaultValue: true).ToString()
			},
			{
				"ShowRtcConnectionStatus",
				Config.GetValue("ShowRtcConnectionStatus", defaultValue: false).ToString()
			},
			{
				"RTCLogUpdateNotificationHintOnDeserializationFailure",
				Config.GetClusterSpecificValueWithFallback("RTCLogUpdateNotificationHintOnDeserializationFailure", defaultValue: true).ToString()
			},
			{
				"TrimOICButtonsIfUnavailable",
				Config.GetValue("TrimOICButtonsIfUnavailable", defaultValue: false).ToString()
			},
			{
				"CrossDocumentMessengerDisabled",
				Config.GetValue("CrossDocumentMessengerDisabled", defaultValue: false).ToString()
			},
			{
				"ForceTouchRibbon",
				flag.ToString().ToLowerInvariant()
			},
			{
				"RoamingAppsX86RootUrl",
				Config.GetValue("RoamingAppsX86RootUrl_" + clusterSpecificValue, "")
			},
			{
				"RoamingAppsControlInstallerUrl",
				Config.GetValue("RoamingAppsControlInstallerUrl_" + clusterSpecificValue, "")
			},
			{
				"RoamingAppsFirefoxExtensionUrl",
				Config.GetValue("RoamingAppsFirefoxExtensionUrl_" + clusterSpecificValue, "")
			},
			{ "WebToadHostName", text },
			{
				"Rtl",
				UserRegionalSettings.IsUIRtl.ToString()
			},
			{ "NegativeSign", numberFormat.NegativeSign },
			{
				"NumberDecimalDigits",
				numberFormat.NumberDecimalDigits.ToString()
			},
			{ "NumberDecimalSeparator", numberFormat.NumberDecimalSeparator },
			{ "NumberGroupSeparator", numberFormat.NumberGroupSeparator },
			{
				"NumberGroupSizes",
				GetGroupSizesStringFromArray(numberFormat.NumberGroupSizes)
			},
			{
				"NumberNegativePattern",
				numberFormat.NumberNegativePattern.ToString()
			},
			{
				"PercentDecimalDigits",
				numberFormat.PercentDecimalDigits.ToString()
			},
			{ "PercentDecimalSeparator", numberFormat.PercentDecimalSeparator },
			{ "PercentGroupSeparator", numberFormat.PercentGroupSeparator },
			{
				"PercentGroupSizes",
				GetGroupSizesStringFromArray(numberFormat.PercentGroupSizes)
			},
			{
				"PercentNegativePattern",
				numberFormat.PercentNegativePattern.ToString()
			},
			{
				"PercentPositivePattern",
				numberFormat.PercentPositivePattern.ToString()
			},
			{
				"PercentSymbol",
				numberFormat.PercentSymbol.ToString()
			},
			{
				"StatusBarEnvironmentNameToUse",
				Config.GetClusterSpecificValueWithFallback("StatusBarEnvironmentNameToUse", string.Empty).ToString()
			},
			{
				"AccessTokenTtl",
				accessTokenTtlFromContext.ToString()
			},
			{
				"AccessTokenExpirationInMs",
				accessTokenRemainingMs.ToString()
			},
			{
				"AccessTokenExpirationPromptSeconds",
				Config.GetValue("AccessTokenExpirationPromptSeconds", 600).ToString()
			},
			{
				"ShortTimeFormat",
				cultureInfo.DateTimeFormat.ShortTimePattern
			},
			{
				"ShortDateFormat",
				cultureInfo.DateTimeFormat.ShortDatePattern
			},
			{
				"MruPollingIntervalInMs",
				Config.GetValue("MruPollingIntervalInMs", 1200000).ToString(NumberFormatInfo.InvariantInfo)
			},
			{
				"TimeUntilInactiveInMs",
				Config.GetValue("TimeUntilInactiveInMs", 420000).ToString(NumberFormatInfo.InvariantInfo)
			},
			{
				"MruServerReadRetryIntervalsInMs",
				Config.GetValue("MruServerReadRetryIntervalsInMs", string.Empty)
			},
			{
				"MruServerWriteRetryIntervalsInMs",
				Config.GetValue("MruServerWriteRetryIntervalsInMs", string.Empty)
			},
			{
				"MruWriteFileIdInHeader",
				Config.GetValue("MruWriteFileIdInHeader", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"GetMoreInfoRetryIntervalsInMs",
				Config.GetValue("GetMoreInfoRetryIntervalsInMs", string.Empty)
			},
			{
				"GetMoreInfoDataFromResponseBody",
				Config.GetValue("GetMoreInfoDataFromResponseBody", defaultValue: false).ToString()
			},
			{
				"RtcTransportProtocol",
				AApplication.GetRtcTransportProtocol(HttpContext.Request)
			},
			{
				"UseCrossOriginStaticScripts",
				flag2.ToString().ToLowerInvariant()
			},
			{
				"CfExternal",
				CustomerFeedbackUtil.IsFeedbackExternal().ToString()
			},
			{
				"FeedbackDelayLoadHandlerEnabled",
				Config.GetValue("FeedbackDelayLoadHandlerEnabled", defaultValue: false).ToString()
			},
			{
				"DocChatJoinInfoFromServerIsEnabled",
				Config.GetValue("DocChatJoinInfoFromServerIsEnabled", defaultValue: false).ToString()
			},
			{
				"DocChatDiscoveryViaPersistentStateChannelIsEnabled",
				Config.GetValue("DocChatDiscoveryViaPersistentStateChannelIsEnabled", defaultValue: false).ToString()
			},
			{
				"CpuMeterIsEnabled",
				(Config.GetValue("CpuMeterIsEnabled", defaultValue: false) || QueryString["wdForceCpuMeter"] != null).ToString()
			},
			{
				"TypingSpeedMeterIsEnabled",
				(Config.GetValue("TypingSpeedMeterIsEnabled", defaultValue: false) || QueryString["wdForceTypingSpeedMeter"] != null).ToString()
			},
			{
				"InteractivePerfTaskPaneIsEnabled",
				Config.GetValue("InteractivePerfTaskPaneIsEnabled", defaultValue: false).ToString()
			},
			{
				"CpuMeterMonitorIsEnabled",
				Config.GetValue("CpuMeterMonitorIsEnabled", defaultValue: false).ToString()
			},
			{
				"CpuMeterAverageCpuPercentThreshold",
				Config.GetValue("CpuMeterAverageCpuPercentThreshold", 80.0).ToString(CultureInfo.InvariantCulture)
			},
			{
				"CpuMeterRollingAverageFramesCount",
				Config.GetValue("CpuMeterRollingAverageFramesCount", 15u).ToString(CultureInfo.InvariantCulture)
			},
			{
				"LogBrowserInfoIsEnabled",
				Config.GetValue("LogBrowserInfoIsEnabled", defaultValue: false).ToString()
			},
			{
				"CpuMeterFrameSamplingPercent",
				Config.GetValue("CpuMeterFrameSamplingPercent", 0u).ToString(CultureInfo.InvariantCulture)
			},
			{
				"TypingSpeedMeterWindowTimeoutMs",
				Config.GetValue("TypingSpeedMeterWindowTimeoutMs", 5000u).ToString(CultureInfo.InvariantCulture)
			},
			{
				"TypingSpeedMeterMaxKeystrokesPerWindow",
				Config.GetValue("TypingSpeedMeterMaxKeystrokesPerWindow", 5u).ToString(CultureInfo.InvariantCulture)
			},
			{
				"TypingSpeedMeterWindowSamplingPercent",
				Config.GetValue("TypingSpeedMeterWindowSamplingPercent", 0u).ToString(CultureInfo.InvariantCulture)
			},
			{
				"IsDogfoodEnvironment",
				DogfoodUtil.IsDogfoodEnvironment().ToString().ToLowerInvariant()
			},
			{
				"Environment",
				((Enum)AApplication.GetCurrentEnvironment()).ToString("d")
			},
			{
				"SafeLinksUseDebugHeader",
				Config.GetValue("SafeLinksUseDebugHeader", defaultValue: false).ToString()
			},
			{
				"SafeLinksWorkloadIdHeaderValue",
				Config.GetValue("SafeLinksWorkloadIdHeaderValue", "")
			},
			{
				"SafeLinksMaxGetPolicyBootRetries",
				Config.GetValue("SafeLinksMaxGetPolicyBootRetries", 2).ToString()
			},
			{
				"SafeLinksMaxGetPolicyOnLinkClickRetries",
				Config.GetValue("SafeLinksMaxGetPolicyOnLinkClickRetries", 1).ToString()
			},
			{
				"SafeLinksMsDelayToDisplayLoadingDialog",
				Config.GetValue("SafeLinksMsDelayToDisplayLoadingDialog", 1500).ToString()
			},
			{
				"SafeLinksUnsupportedProtocols",
				javaScriptSerializer.Serialize(Config.GetValue("SafeLinksUnsupportedProtocols", new List<string>()))
			},
			{ "SaveAsToHostWebServiceBase", SaveAsToHostWebServiceBase },
			{ "SaveAsToHostUploadHandler", "hostuploadhandler.ashx" },
			{ "SharePointSaveAsHandler", "sharepointsaveashandler.ashx" },
			{ "SkyDriveUploadHandler", "skydriveuploadhandler.ashx" },
			{
				"UploadToSkyDriveClientId",
				Config.GetClusterSpecificValue<string>("UploadToSkyDriveClientId", null)
			},
			{
				"OneDriveApiUrl",
				AApplication.GetConfigurationValue("OneDriveApiUrl")
			},
			{
				"OneDriveApiV7ClientId",
				AApplication.GetConfigurationValue("OneDriveApiV7ClientId")
			},
			{
				"OneDriveApiV71IsEnabled",
				Config.GetValue("OneDriveApiV71IsEnabled", defaultValue: false).ToString()
			},
			{
				"OneDriveApiV71Url",
				AApplication.GetConfigurationValue("OneDriveApiV71Url")
			},
			{
				"OneDriveApiV72ClientId",
				AApplication.GetConfigurationValue("OneDriveApiV72ClientId")
			},
			{
				"OneDriveApiV72Url",
				AApplication.GetConfigurationValue("OneDriveApiV72Url")
			},
			{
				"EditNotificationTimeIntervalMs",
				Config.GetValue("EditNotificationTimeIntervalMs", 300000).ToString()
			},
			{
				"OICAllowListIsEnabled",
				Config.GetValue("OICAllowListIsEnabled", defaultValue: false).ToString()
			},
			{
				"OICForAndroidIsEnabled",
				Config.GetValue("OICForAndroidIsEnabled", defaultValue: false).ToString()
			},
			{
				"SilentExternalHandler",
				(WacData["SilentExternalHandler"] == null) ? string.Empty : WacData["SilentExternalHandler"].ToLowerInvariant()
			},
			{
				"DisableEditEntryPointsFromViewerForAndroid",
				Config.GetValue("DisableEditEntryPointsFromViewerForAndroid", defaultValue: false).ToString()
			},
			{
				"DocumentNameInJewelInfoMenuIsEnabled",
				Get(ApplicationSettings.BooleanSettings.DocumentNameInJewelInfoMenuBrsIsEnabled).ToString()
			},
			{
				"DiagnosticsInfoInJewelAboutMenuIsEnabled",
				Config.GetValue("DiagnosticsInfoInJewelAboutMenuIsEnabled", defaultValue: false).ToString()
			},
			{
				"RenameDialogIsEnabled",
				Get(ApplicationSettings.BooleanSettings.IsRenameDialogBrsEnabled).ToString()
			},
			{
				"WheresSaveButtonBrsIsEnabled",
				Get(ApplicationSettings.BooleanSettings.IsWheresSaveButtonBrsEnabled).ToString()
			},
			{
				"MaxConsecutive403ErrorCount",
				Config.GetValue("MaxConsecutive403ErrorCount", 2).ToString()
			},
			{
				"Consecutive403ErrorInterval",
				Config.GetValue("Consecutive403ErrorInterval", 3000).ToString()
			},
			{
				"LanguageHintForNewCultureIsEnabled",
				Config.GetValue("LanguageHintForNewCultureIsEnabled", defaultValue: false).ToString()
			},
			{
				"ShowFeedbackLinkOnErrorDialog",
				Config.GetValue("ShowFeedbackLinkOnErrorDialog", defaultValue: false).ToString()
			},
			{
				"ShowFeedbackLinkOnCrashDialog",
				Config.GetValue("ShowFeedbackLinkOnCrashDialog", defaultValue: false).ToString()
			},
			{
				"FeedbackTabHandlerEnabled",
				Config.GetValue("FeedbackTabHandlerEnabled", defaultValue: false).ToString()
			},
			{ "BrowserNameAndVersion", userAgentInfo.BrowserNameAndVersion },
			{ "PlatformNameAndVersion", userAgentInfo.PlatformNameAndVersion },
			{
				"AvoidCallStackReThrow",
				Config.GetValue("AvoidCallStackReThrow", defaultValue: false).ToString()
			},
			{ "DeviceName", userAgentInfo.DeviceName },
			{
				"InsertMoreSymbolsIsEnabled",
				Get(ApplicationSettings.BooleanSettings.IsInsertMoreSymbolsBrsEnabled).ToString()
			},
			{
				"SkypeBootstrapUrl",
				Config.GetClusterSpecificValueWithFallback("SkypeBootstrapUrl", "")
			},
			{
				"PasteFromPlainTextKeepEmptyLinesIsEnabled",
				Config.GetValue("PasteFromPlainTextKeepEmptyLinesIsEnabled", defaultValue: false).ToString()
			},
			{
				"AppSettingsRequestRetryCount",
				Config.GetValue("AppSettingsRequestRetryCount", 5).ToString()
			},
			{
				"ContentEditableViewRetakeFocusFixIsEnabled",
				Config.GetValue("ContentEditableViewRetakeFocusFixIsEnabled", defaultValue: false).ToString()
			},
			{
				"ChromeClipboardAccessRichFormatContentIsEnabled",
				Config.GetValue("ChromeClipboardAccessRichFormatContentIsEnabled", defaultValue: false).ToString()
			},
			{
				"ChromeCopyAllowedIsEnabled",
				Config.GetValue("ChromeCopyAllowedIsEnabled", defaultValue: false).ToString()
			},
			{
				"ChromeSingleTextRunCopyImprovementIsEnabled",
				Config.GetValue("ChromeSingleTextRunCopyImprovementIsEnabled", defaultValue: false).ToString()
			},
			{
				"WildFireChromeExtensionEnabled",
				Config.GetValue("WildFireChromeExtensionEnabled", defaultValue: false).ToString()
			},
			{
				"WildFireChromeExtensionUrl",
				Config.GetValue("WildFireChromeExtensionUrl", "")
			},
			{
				"WildFireExperimentEnabled",
				Config.GetValue("WildFireExperimentEnabled", defaultValue: false).ToString()
			},
			{
				"WildFirePowerPointBanner",
				Config.GetValue("WildFirePowerPointBanner", defaultValue: false).ToString()
			},
			{
				"WildFirePowerPointOverlay",
				Config.GetValue("WildFirePowerPointOverlay", defaultValue: false).ToString()
			},
			{
				"WildFirePowerPointBizBar",
				Config.GetValue("WildFirePowerPointBizBar", defaultValue: false).ToString()
			},
			{
				"WildFireUrlWordiOS",
				Config.GetValue("WildFireUrlWordiOS", "")
			},
			{
				"WildFireUrlPPTiOS",
				Config.GetValue("WildFireUrlPPTiOS", "")
			},
			{
				"WildFireUrlWordAndroid",
				Config.GetValue("WildFireUrlWordAndroid", "")
			},
			{
				"WildFireUrlPPTAndroid",
				Config.GetValue("WildFireUrlPPTAndroid", "")
			},
			{
				"WildFireAdjustLinkWordWac",
				Config.GetValue("WildFireAdjustLinkWordWac", "")
			},
			{
				"WildFireAdjustLinkExcelWac",
				Config.GetValue("WildFireAdjustLinkExcelWac", "")
			},
			{
				"WildFireAdjustLinkPptWac",
				Config.GetValue("WildFireAdjustLinkPptWac", "")
			},
			{
				"WildFireWordBizBar",
				Config.GetValue("WildFireWordBizBar", defaultValue: false).ToString()
			},
			{
				"WildFireUrlChinaStoreAndroid",
				Config.GetValue("WildFireUrlChinaStoreAndroid", "").ToString()
			},
			{
				"IsBetterErrorHandlingEnabled",
				Get(ApplicationSettings.BooleanSettings.IsBetterErrorHandlingEnabled).ToString()
			},
			{
				"AutoCorrectFirstLetterUpperCaseEnabled",
				Config.GetClusterSpecificValueWithFallback("AutoCorrectFirstLetterUpperCaseBrsIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"FixAnonymousCallstacksIsEnabled",
				Config.GetValue("FixAnonymousCallstacksIsEnabled", defaultValue: false).ToString()
			},
			{
				"IsRefactoredRtcEnabled",
				Config.GetValue("IsRefactoredRtcEnabled", defaultValue: false).ToString()
			},
			{
				"RtcAllowCrossDomainAccessEnabled",
				Config.GetValue("RtcAllowCrossDomainAccessEnabled", defaultValue: false).ToString()
			},
			{
				"RTCReconnectionSlowDurationMilliseconds",
				Config.GetClusterSpecificValueWithFallback("RTCReconnectionSlowDurationMilliseconds", 5000).ToString(NumberFormatInfo.InvariantInfo)
			},
			{
				"DocxSaveMonitorTelemetryInfoEnabled",
				Config.GetValue("DocxSaveMonitorTelemetryInfoEnabled", defaultValue: false).ToString()
			},
			{
				"LoggingActionsEnabled",
				Config.GetClusterSpecificValueWithFallback("LoggingActionsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"RunCompletionCallbackAfterCancelingRequest",
				Config.GetValue("RunCompletionCallbackAfterCancelingRequest", defaultValue: false).ToString()
			},
			{
				"OfficeOnlineInGallatinTextVisible",
				Config.GetClusterSpecificValueWithFallback("GallatinTextEnabledForEnvironment", defaultValue: false).ToString()
			},
			{
				"DialogDefaultEnterBehaviorIsEnabled",
				Config.GetClusterSpecificValueWithFallback("DialogDefaultEnterBehaviorIsEnabled", defaultValue: false).ToString()
			},
			{
				"ImageFetcherSupportedExtensions",
				string.Join(";", Config.GetValue("ImageFetcherSupportedExtensions", new List<string>()))
			},
			{
				"IsNoChrome",
				IsNoChrome.ToString()
			},
			{
				"IsCoreMode",
				IsCoreMode.ToString()
			},
			{
				"DisableFocusOnBoot",
				DisableFocusOnBoot.ToString()
			},
			{
				"IsJsApi",
				IsJsApi.ToString()
			},
			{
				"IE9SoftBlockIsEnabled",
				Config.GetValue("IE9SoftBlockIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"FloatieLightDismissIsEnabled",
				Config.GetValue("FloatieLightDismissIsEnabled", defaultValue: false).ToString()
			},
			{
				"ReadImageBlobForIE11UpIsEnabled",
				Config.GetValue("ReadImageBlobForIE11UpIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"DoNotHideIframesOnDialogShow",
				Config.GetValue("DoNotHideIframesOnDialogShow", defaultValue: false).ToString()
			},
			{
				"EdgeContextMenuPasteFixIsEnabled",
				Config.GetValue("EdgeContextMenuPasteFixIsEnabled", defaultValue: false).ToString()
			},
			{
				"PasteTextOnlyMergeIsEnabled",
				Config.GetValue("PasteTextOnlyMergeIsEnabled", defaultValue: false).ToString()
			},
			{
				"CursorPinningIsEnabled",
				Config.GetValue("CursorPinningIsEnabled", defaultValue: true).ToString()
			},
			{
				"LogBootPerfMetricsOnAppDisposeIsEnabled",
				Config.GetValue("LogBootPerfMetricsOnAppDisposeIsEnabled", defaultValue: false).ToString()
			},
			{
				"RemoveWacDialogKeyUpHandler",
				Config.GetValue("RemoveWacDialogKeyUpHandler", defaultValue: false).ToString()
			},
			{
				"BootAppFromMiniCheck",
				BootAppFromMiniCheck.ToString()
			},
			{
				"AccessibleMovingDialogsEnabled",
				Config.GetValue("AccessibleMovingDialogsEnabled", defaultValue: false).ToString()
			},
			{
				"EventTimingMeterIsEnabled",
				Config.GetValue("EventTimingMeterIsEnabled", defaultValue: false).ToString()
			},
			{
				"EventTimingMeterEventSamplingPercent",
				Config.GetValue("EventTimingMeterEventSamplingPercent", 0u).ToString()
			},
			{
				"FrameTimingMeterIsEnabled",
				Config.GetValue("FrameTimingMeterIsEnabled", defaultValue: false).ToString()
			},
			{
				"FrameTimingMeterReportingIntervalInSeconds",
				Config.GetValue("FrameTimingMeterReportingIntervalInSeconds", 60).ToString()
			},
			{
				"DialogClearerStringsIsEnabled",
				Config.GetValue("DialogClearerStringsIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"NonDCSpecificSqmRequestIsEnabled",
				Config.GetValue("NonDCSpecificSqmRequestIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"FontServiceOnClientIsEnabled",
				Config.GetValue("FontServiceOnClientIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"FontServiceConfigServiceEndpoint",
				Config.GetValue("FontServiceConfigServiceEndpoint", string.Empty)
			},
			{
				"FontServiceMaxDownloadRetryCount",
				Config.GetValue("FontServiceMaxDownloadRetryCount", string.Empty)
			},
			{
				"DisableSynchronousXMLHttpExecutor",
				Config.GetValue("DisableSynchronousXMLHttpExecutor", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"ResourceLoggerFilterDomainsIsEnabled",
				Config.GetValue("ResourceLoggerFilterDomainsIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"ResourceLoggerDomainAllowList",
				javaScriptSerializer.Serialize(Config.GetValue("ResourceLoggerDomainAllowList", new List<string>()))
			},
			{
				"EdgeSystemClipboardSelectionEnsureStrategyIsEnabled",
				Config.GetValue("EdgeSystemClipboardSelectionEnsureStrategyIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"WacPasteBrAsNewParagraphIsEnabled",
				Config.GetValue("WacPasteBrAsNewParagraphIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"DisableDownloadOneDriveJsAfterBootOnIE",
				Config.GetValue("DisableDownloadOneDriveJsAfterBootOnIE", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"MaxGetPolicyRetries",
				Config.GetValue("MaxGetPolicyRetries", 1).ToString()
			},
			{
				"DataLossPreventionIsEnabled",
				Config.GetValue("DataLossPreventionIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"WordEditorResumeClassificationRequestTimeoutInMilliseconds",
				Config.GetValue("WordEditorResumeClassificationRequestTimeoutInMilliseconds", 5000).ToString()
			},
			{
				"Box4AvoidScrollingDuringUndoInView",
				Config.GetValue("Box4AvoidScrollingDuringUndoInView", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"RemoteTelemetryUrl",
				Config.GetValue("RemoteTelemetryUrl", "")
			},
			{
				"AugLoopCloudALServiceUrl",
				Config.GetValue("AugLoopCloudALServiceUrl", "")
			},
			{
				"AugLoopTelemetryAggregationIntervalSec",
				Config.GetValue("AugLoopTelemetryAggregationIntervalSec", 0).ToString()
			},
			{
				"AriaLoggingIsEnabled",
				Config.GetClusterSpecificValueWithFallback("AriaLoggingIsEnabled", defaultValue: false).ToString()
			},
			{
				"CreateNew",
				CreateNew.ToString().ToLowerInvariant()
			},
			{
				"EnableTransactionOverlappingLog",
				Config.GetClusterSpecificValueWithFallback("EnableTransactionOverlappingLog", defaultValue: false).ToString()
			},
			{
				"FreemiumUpsellPremiumBadgeUrl",
				Config.GetValue("FreemiumUpsellPremiumBadgeUrl", string.Empty)
			},
			{
				"FreemiumUpsellShowWhenPremiumStatusIsUnknown",
				Config.GetValue("FreemiumUpsellShowWhenPremiumStatusIsUnknown", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"AwayCoauthorThresholdMs",
				Config.GetClusterSpecificValueWithFallback("AwayCoauthorThresholdMs", 900000).ToString(NumberFormatInfo.InvariantInfo)
			},
			{
				"FontDownloadOnDemandIsEnabled",
				Config.GetValue("FontDownloadOnDemandIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			},
			{
				"FontSupportThroughCanvasIsEnabled",
				Config.GetValue("FontSupportThroughCanvasIsEnabled", defaultValue: false).ToString().ToLowerInvariant()
			}
		};
		string hostClickTimeFromRequest = GetHostClickTimeFromRequest();
		if (!string.IsNullOrEmpty(hostClickTimeFromRequest))
		{
			dictionary["HostProvidedClickTime"] = hostClickTimeFromRequest;
		}
		if (CreateNew)
		{
			dictionary["CreateNewTemplateName"] = TemplateUploader.Instance.GetTemplateNameFromContext(new HttpContextWrapper(HttpContext));
			dictionary["CreateNewTemplateLcid"] = TemplateUploader.Instance.GetTemplateLcid(BaseUser, HttpContext.Request.Url.AbsoluteUri).ToString();
		}
		if (AApplication.GetMiniCheckParameters(HttpContext.Request, out var miniCheckData, out var miniCheckSignature, out var miniCheckTtl))
		{
			dictionary[MiniCheckAdapterBase.MiniCheckDataInfoParamName] = miniCheckData;
			dictionary[MiniCheckAdapterBase.MiniCheckSignatureInfoParamName] = miniCheckSignature;
			dictionary[MiniCheckAdapterBase.MiniCheckTtlParamName] = miniCheckTtl;
		}
		return dictionary;
	}

	private Dictionary<string, string> GetCommonConfigSettingsWithBaseDocument(BaseDocument baseDoc)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>
		{
			{
				"FontDownloadOnDemandHostIsEnabled",
				AApplication.ConfigSettingListValueContainsEntry("FontDownloadOnDemandAllowList", baseDoc).ToString()
			},
			{
				"SaveACopyBrsIsEnabled",
				AApplication.SaveToCloudStorageUiIsEnabledBrsAndHost(Get(ApplicationSettings.BooleanSettings.IsSaveACopyBrsEnabled), baseDoc).ToString()
			},
			{
				"SaveAsToHostBrsIsEnabled",
				AApplication.SaveAsToHostIsBrsAndHostEnabled(Get(ApplicationSettings.BooleanSettings.IsSaveAsToHostBrsEnabled), Get(ApplicationSettings.BooleanSettings.IsSaveToAnotherFolderEnabled), Get(ApplicationSettings.BooleanSettings.IsWacServerSaveAsEnabled), baseDoc).ToString()
			},
			{
				"SaveToCloudStorageUIIsEnabled",
				AApplication.SaveToCloudStorageUiIsEnabledBrsAndHost(Get(ApplicationSettings.BooleanSettings.IsSaveToCloudStorageBrsEnabled), baseDoc).ToString()
			},
			{
				"SaveToAnotherFolderBrsIsEnabled",
				AApplication.SaveToAnotherFolderUIIsEnabledBrsAndHost(Get(ApplicationSettings.BooleanSettings.IsSaveToAnotherFolderEnabled), baseDoc).ToString()
			},
			{
				"SkypeApiKey",
				AApplication.SkypeApiKey(baseDoc)
			},
			{
				"SkypeExperience",
				AApplication.GetSkypeExperience(baseDoc).ToString("D")
			},
			{ "UserPrincipalName", baseDoc.UserPrincipalName }
		};
		string text = (dictionary.ContainsKey("StaticContentQueryParameter") ? dictionary["StaticContentQueryParameter"] : string.Empty);
		StaticContentUrlOnFlightType staticContentUrlOnFlightType = StaticResourcesLoader.FlightTypeForStaticContentUrl(baseDoc);
		if (staticContentUrlOnFlightType == StaticContentUrlOnFlightType.OnBrotli || staticContentUrlOnFlightType == StaticContentUrlOnFlightType.OnHttp2AndBrotli)
		{
			text = StaticContentResourceFlighting.QueryParameterToUseBroliCompression(text);
		}
		if (StaticResourcesLoader.LogUniqueIdOnStaticContentUrlIsEnabled(baseDoc))
		{
			text = StaticResourcesLoader.AddStaticResourceIdToQueryString(text, baseDoc);
		}
		if (!string.IsNullOrEmpty(text))
		{
			dictionary.Add("StaticContentQueryParameter", text);
		}
		return dictionary;
	}

	private Dictionary<string, string> GetClientActivitySettings()
	{
		return new Dictionary<string, string>
		{
			{
				"ActivityLoggingIsEnabled",
				Config.GetValue("ActivityLoggingIsEnabled", defaultValue: false).ToString()
			},
			{
				"DisabledClientActivityNames",
				string.Join(",", Config.GetValue("DisabledClientActivityNames", new List<string>()))
			},
			{
				"DisabledClientActivityEventNames",
				string.Join(",", Config.GetValue("DisabledClientActivityEventNames", new List<string>()))
			},
			{
				"ActivityAutoEndEnabled",
				Config.GetValue("ActivityAutoEndEnabled", defaultValue: false).ToString()
			},
			{
				"ActivityAutoEndTaskInterval",
				Config.GetValue("ActivityAutoEndTaskInterval", 60000).ToString()
			},
			{
				"ActivityDefaultMaxDuration",
				Config.GetValue("ActivityDefaultMaxDuration", 5000).ToString()
			}
		};
	}

	private Dictionary<string, string> GetClientActivityThrottlerSettings()
	{
		return new Dictionary<string, string>
		{
			{
				"ActivityThrottlerEnabled",
				Config.GetValue("ActivityThrottlerEnabled", defaultValue: false).ToString()
			},
			{
				"ActivityThrottlerMaxActivities",
				Config.GetValue("ActivityThrottlerMaxActivities", 600).ToString()
			},
			{
				"ActivityThrottlerInterval",
				Config.GetValue("ActivityThrottlerInterval", 600000).ToString()
			}
		};
	}

	private Dictionary<string, string> GetClientActivityAggregationSettings()
	{
		return new Dictionary<string, string>
		{
			{
				"ActivityAggregationEnabled",
				Config.GetValue("ActivityAggregationEnabled", defaultValue: false).ToString()
			},
			{
				"ActivityAggregationMaxInterval",
				Config.GetValue("ActivityAggregationMaxInterval", 500).ToString()
			},
			{
				"ActivityAggregationMinChain",
				Config.GetValue("ActivityAggregationMinChain", 2).ToString()
			},
			{
				"ActivityAggregationTaskInterval",
				Config.GetValue("ActivityAggregationTaskInterval", 60000).ToString()
			},
			{
				"ActivityAggregationModeFactor",
				Config.GetValue("ActivityAggregationModeFactor", 5).ToString()
			},
			{
				"ActivityAggregationGraceWindow",
				Config.GetValue("ActivityAggregationGraceWindow", 30000).ToString()
			}
		};
	}

	private bool ContentEditableViewJumpingFixIsEnabled()
	{
		string text = QueryString["wdForceCevJumpFix"];
		if (text != null && bool.TryParse(text, out var result))
		{
			return result;
		}
		return Config.GetValue("ContentEditableViewJumpingFixIsEnabled", defaultValue: false);
	}

	private static string GetGroupSizesStringFromArray(int[] groupSizes)
	{
		string text = "";
		int num = groupSizes.Length;
		for (int i = 0; i < num; i = checked(i + 1))
		{
			text = text + ((i > 0) ? "," : "") + groupSizes[i];
		}
		return text;
	}
}
