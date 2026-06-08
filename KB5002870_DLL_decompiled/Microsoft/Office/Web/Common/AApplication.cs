using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using Microsoft.Office.ConnectedServices.Identity;
using Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Configuration;
using Microsoft.Office.Web.Common.EnvironmentAdapters;
using Microsoft.Office.Web.Common.Telemetry;
using Microsoft.Office.Web.Common.Util;
using Microsoft.Office.Web.WebAppsPortal;

namespace Microsoft.Office.Web.Common;

public abstract class AApplication : Panel
{
	public enum SkypeMode
	{
		Unknown,
		Consumer,
		Enterprise,
		Test
	}

	public const string FaviconFilenameKey = "AApplicationFaviconFilename";

	public const string UserSessionIdHttpContextKey = "X-UserSessionId";

	public const string RequestLoggerTokenHttpContextKey = "X-RequestLoggerToken";

	public const string StartedCorrelationHttpContextKey = "X-StartedCorrelation";

	public const string UserSessionIdCorrelationName = "UserSessionId";

	public const string LogHostRequestsContextKey = "X-LogHostRequests";

	public const string LogHostRequestsFilter = "X-LogHostFilter";

	public const string SessionStartInfoJsonHttpContextKey = "X-SessionStartInfo-Json";

	public const string CorrelationIdHeaderName = "X-CorrelationId";

	public const string CorrelationIdQueryParam = "corrid";

	public const string CorrelationIdParameterName = "wdCorrelationId";

	private const string RtcTransportProtocolQueryParam = "wdRtcTransportProtocol";

	private const string RtcTransportProtocolHeaderName = "X-RtcTransportProtocol";

	public const string PreviousSessionParameter = "wdPreviousSession";

	public const string PreviousCorrelationParameter = "wdPreviousCorrelation";

	public const string SessionRedirectionReasonParameter = "wdRedirectionReason";

	public const string WorkbookSessionIdHeaderName = "Workbook-Session-Id";

	public const string CreateNewFlowParameter = "new";

	public const string CreateNewTemplateParameter = "newTpl";

	public const string CreateNewTemplateWdParam = "wdTpl";

	public const string CreateNewTemplateOmexSessionWdParam = "wdomexsessionid";

	public const string CreateNewTemplateOmexClientWdParam = "wdomextemplateclient";

	public const string CreateNewTemplateOmexCampaignWdParam = "wdcampaignid";

	public const string CreateNewLcidParam = "wdLcid";

	public const string UserSessionIdHeaderName = "X-UserSessionId";

	public const string LogHostRequestsHeaderName = "X-LogHostRequests";

	public const string UserSessionIdQueryParam = "usid";

	public const string LogHostRequestsQueryParam = "loghostrequests";

	public const string InstantEditQueryParam = "instantedit";

	public const string WopiCompleteQueryParam = "wopicomplete";

	private const char SupportsViewingFlag = 'V';

	private const char SupportsEditingFlag = 'E';

	private const char SupportsCobaltFlag = 'C';

	private const char SupportsPublishingFlag = 'P';

	private const char SupportsEditingWithLocksFlag = 'L';

	private const char SupportsReviewingFlag = 'R';

	public const string ParamBroadcastHostToken = "h";

	public const string ParamBroadcastOriginalFileUrl = "o";

	public const string WebServiceBaseString = "WebServiceBase";

	public const string UploadToSkyDriveClientId = "UploadToSkyDriveClientId";

	public const string OneDriveApiUrl = "OneDriveApiUrl";

	public const string OneDriveApiV72Url = "OneDriveApiV72Url";

	private const string DefaultRemoteUlsUrl = "RemoteUls.ashx";

	private static ResourceManager _resourceManager;

	private BaseUser _user;

	private bool _setFavIcon = true;

	protected string ConsolidatedIntlStringsOnBoot;

	protected CheckFileUtility CheckFileUtility;

	protected ApplicationSettingsProvider ApplicationSettingsProvider;

	protected DocumentSettingsProvider DocumentSettingsProvider;

	private bool _staticResourcesRegistered;

	private bool _noMiniCheckForSession;

	public Measurement ApplicationInitMeasurement;

	protected bool CookieComplianceJSLoaded;

	protected bool Initialized { get; private set; }

	protected abstract OfficeApplicationId ApplicationId { get; }

	protected string AspNetAjaxScriptsBase => ApplicationSettingsProvider.AspNetAjaxScriptsBase;

	protected string CommonCssBase => ApplicationSettingsProvider.CommonCssBase;

	protected string CommonImageBase => ApplicationSettingsProvider.CommonImageBase;

	protected string CommonScriptsBase => ApplicationSettingsProvider.CommonScriptsBase;

	protected virtual string CommonScriptsLcidBase => ApplicationSettingsProvider.CommonScriptsLcidBase;

	protected bool EnableAjaxGlobalization { get; set; }

	protected bool SetFavIcon
	{
		get
		{
			return _setFavIcon;
		}
		set
		{
			_setFavIcon = value;
		}
	}

	protected bool EnableAjaxDataCulture { get; set; }

	protected string PerfMarkersEnabled => ApplicationSettingsProvider.PerfMarkersEnabled;

	protected bool LogHostRequests => ApplicationSettingsProvider.LogHostRequests;

	protected RegionalSettings RegionalInfo => User.RegionalSettings;

	protected virtual BaseUser User
	{
		get
		{
			if (_user == null)
			{
				_user = IdentityEnvironment.UserAdapter.GetBaseUser();
			}
			return _user;
		}
	}

	protected NameValueCollection WacData
	{
		get
		{
			return ApplicationSettingsProvider.WacData;
		}
		set
		{
			ApplicationSettingsProvider.WacData = value;
		}
	}

	protected Dictionary<string, string> CommonSettings { get; set; }

	protected string WebServiceBase => ApplicationSettingsProvider.WebServiceBase;

	public BaseDocument BaseDoc { get; set; }

	public bool IsHostCanaryInvalid => DocumentSettingsProvider.IsHostCanaryInvalid;

	public string HostViewUrl => DocumentSettingsProvider.HostViewUrl;

	public bool IsEmbedded => ApplicationSettingsProvider.IsEmbedded;

	private bool IsPopout => ApplicationSettingsProvider.IsPopout;

	public bool IsNoChrome => ApplicationSettingsProvider.IsNoChrome;

	public PageStatsFlag PageStatsFlags => ApplicationSettingsProvider.StatsFlags;

	public StaticResourcesLoader StaticResourcesLoader { get; set; }

	public string WordEditUrl { get; set; }

	public string WordViewerUrl { get; set; }

	public bool UseChunkedEncoding { get; set; }

	public bool CompressChunkedEncoding { get; set; }

	public LicenseCheckStatus LicenseCheckStatus => CheckFileUtility.LicenseCheckStatus;

	public static Func<HttpContextBase, string> GetUserSessionIdFromContextOverride { get; set; }

	protected IFeatureSettings FeatureSettings { get; private set; }

	internal bool SendBUlsBeaconAvailable { get; private set; }

	protected virtual bool ShouldAddCSPResponseHeaders => Config.GetValue("CSPEnabledForOtherApps", defaultValue: true);

	protected bool CookieConsentRequired => MsoSpHttpUtility.GetConsentCookieStatusFromHttpContext(HttpContext.Current);

	public DateTime ServerStartTime { get; set; }

	protected DateTime StaticResourcesFlushTime { get; private set; }

	protected DateTime StaticResourcesFlushEndTime { get; private set; }

	static AApplication()
	{
	}

	public void OnStaticResourcesFlush()
	{
		StaticResourcesFlushTime = DateTime.UtcNow;
	}

	public void OnStaticResourcesFlushEndTime()
	{
		StaticResourcesFlushEndTime = DateTime.UtcNow;
	}

	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		Initialize(Page);
		FeatureSettings = CreateFeatureSettings();
		Context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
		Context.Response.Cache.SetNoStore();
	}

	public virtual void Initialize(Page page)
	{
		if (!Initialized)
		{
			Initialized = true;
			ApplicationSettingsProvider = CreateApplicationSettingsProvider();
			ApplicationSettingsProvider.Initialize();
			DocumentSettingsProvider = CreateDocumentSettingsProvider(ApplicationSettingsProvider);
			CheckFileUtility = new CheckFileUtility(ApplicationSettingsProvider, DocumentSettingsProvider, HttpContext.Current);
			UseChunkedEncoding = true;
			CompressChunkedEncoding = false;
			_noMiniCheckForSession = MiniCheckAdapterBase.NoMiniCheckForSession(page.Request);
			LoadConfiguration();
			MsoSpHttpUtility.RemovePostDataCookieIfExists(page.Request, page.Response);
			MsoSpHttpUtility.RemoveSoftAuthPostDataCookieIfExists(HttpContext.Current);
			AddSetWebAppSplashScreenLabelScriptBlock();
		}
	}

	protected virtual ApplicationSettingsProvider CreateApplicationSettingsProvider()
	{
		return new ApplicationSettingsProvider(ApplicationId, ClientID, HttpContext.Current, User);
	}

	protected virtual DocumentSettingsProvider CreateDocumentSettingsProvider(ApplicationSettingsProvider applicationSettingsProvider)
	{
		return new DocumentSettingsProvider(HttpContext.Current, applicationSettingsProvider);
	}

	protected override void OnPreRender(EventArgs e)
	{
		Microsoft.Office.ServiceInfrastructure.Runtime.EnvironmentAdapters.HostEnvironment.EnvironmentInitAdapter.CheckTimeBomb();
		base.OnPreRender(e);
		HtmlControl htmlControl = (HtmlControl)FindControl("ApplicationContainer");
		((htmlControl != null) ? htmlControl.Attributes : base.Attributes).Add("lang", RegionalInfo.UICulture.Name);
		LogPreviousSessionData(Page.Request.QueryString["wdPreviousSession"], Page.Request.QueryString["wdPreviousCorrelation"], Page.Request.QueryString["wdRedirectionReason"]);
		string text = Page.Request.QueryString["wdModeSwitchTime"];
		if (!string.IsNullOrEmpty(text))
		{
			Log.TraceTag(4208846u, (LogCategory)385, Log.Level.Info, "Time in previous session to start mode switch: {0}", text);
		}
		if (WacData == null)
		{
			WacData = MsoSpHttpUtility.ParseWacData(Page.Request.QueryString["wd"]);
		}
		if (!PageRequestWithoutCheckFile())
		{
			string urlToRedirect;
			CheckFileResult checkFileResult = CheckFileUtility.SetupBaseDocument(BaseDoc, User, ApplicationId, FeatureSettings, out urlToRedirect);
			if (BaseDoc != null)
			{
				OnCheckFileCompleted(checkFileResult);
			}
			if (checkFileResult == CheckFileResult.Success)
			{
				if (Page.Header != null)
				{
					Page.Title = BaseDoc.FileName;
				}
			}
			else
			{
				BaseDoc = null;
			}
			if (LicenseCheckStatus == LicenseCheckStatus.Failed)
			{
				OnLicenseCheckFailed(urlToRedirect);
				return;
			}
			if (CommonSettings == null)
			{
				CommonSettings = GetCommonSettings(BaseDoc, User);
			}
		}
		LogSessionInformationAfterAppSettingsPopulation(CommonSettings, BaseDoc);
		LogUserInformation(BaseDoc);
		RegisterStaticResources(Page);
		RegisterApplicationInit();
		IncrementBootPerfCounters();
	}

	public virtual void LogUserInformation(BaseDocument baseDoc)
	{
		TelemetryUtils.LogUserInformation(baseDoc);
	}

	private void OnLicenseCheckFailed(string urlToRedirect)
	{
		string script = $"<script type='text/javascript'>window.top.location.replace('{MsoSpHttpUtility.EcmaScriptStringLiteralEncode(urlToRedirect)}');</script>";
		Page.ClientScript.RegisterStartupScript(GetType(), "RedirectToWebAppsForLicenseCheck", script);
	}

	protected virtual void OnCheckFileCompleted(CheckFileResult checkFileResult)
	{
		Log.TraceTag(36706137u, (LogCategory)385, Log.Level.Verbose, $"CheckFile operation finished with result: {checkFileResult}");
	}

	private void IncrementBootPerfCounters()
	{
		PerfCounter.Increment(WacPerfCounters.TotalApplicationBootCount);
		if (HttpHelper.IsRequestSsl(HttpContext.Current.Request))
		{
			PerfCounter.Increment(WacPerfCounters.SslApplicationBootCount);
		}
	}

	public static bool IsTemplateUploadNecessary(BaseDocument baseDocument, HttpContextBase context)
	{
		if (baseDocument.IsEmpty)
		{
			return context.Request.QueryString["new"] == "1";
		}
		return false;
	}

	public static void UploadTemplate(BaseDocument baseDocument, BaseUser user, bool requiresVersion, HttpContextBase context)
	{
		int templateLcid = TemplateUploader.Instance.GetTemplateLcid(user, context.Request.Url.AbsoluteUri);
		if (TemplateUploader.Instance.UploadTemplate(baseDocument, templateLcid, context) == TemplateUploader.UploadResult.Success)
		{
			BaseDocumentCache.Instance.UpdateCheckedBaseDocInCache(baseDocument, user, requiresVersion);
		}
	}

	public static void UploadTemplate(BaseDocument baseDocument, BaseUser user, bool requiresVersion, string template, int lcid, string omexClient = null, string omexCampaign = null, string omexSession = null)
	{
		if (TemplateUploader.Instance.UploadTemplate(baseDocument, template, lcid, baseDocument.IsHostRequestLoggingActivated, ConfigSettingsUtil.GetSessionIdFromCurrentContextItems(), omexClient, omexCampaign, omexSession) == TemplateUploader.UploadResult.Success)
		{
			BaseDocumentCache.Instance.UpdateCheckedBaseDocInCache(baseDocument, user, requiresVersion);
		}
	}

	public static void LogPreviousSessionData(string previousSessionIdValue, string previousCorrelationValue, string sessionRedirectionReasonValue)
	{
		Guid result;
		bool flag = Guid.TryParseExact(previousCorrelationValue, "D", out result);
		Guid result2;
		bool flag2 = Guid.TryParseExact(previousSessionIdValue, "D", out result2);
		if (flag || flag2)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				{
					"PreviousSessionId",
					flag2 ? result2.ToString("D") : string.Empty
				},
				{
					"PreviousCorrelation",
					flag ? result.ToString("D") : string.Empty
				}
			};
			if (sessionRedirectionReasonValue != null)
			{
				dictionary.Add("RedirectionReason", sessionRedirectionReasonValue);
			}
			Log.TraceTag(6825230u, (LogCategory)385, Log.Level.Info, DataMiningLoggingUtils.FormatValues("Previous session data: ", dictionary));
		}
	}

	public virtual void RegisterStaticResources(Page page)
	{
		if (_staticResourcesRegistered)
		{
			return;
		}
		_staticResourcesRegistered = true;
		if (WacData == null)
		{
			WacData = MsoSpHttpUtility.ParseWacData(page.Request.QueryString["wd"]);
		}
		AddResponseHeaders(page.Response);
		if (ShouldAddCSPResponseHeaders)
		{
			AddCSPResponseHeaders(new HttpRequestWrapper(page.Request), new HttpResponseWrapper(page.Response));
		}
		if (IsPopout)
		{
			page.Response.Headers.Add("X-FRAME-OPTIONS", "DENY");
		}
		RegisterNoReferrerTag(page);
		AddBootStrapCodeToPage();
		if (CookieConsentRequired && StaticResourcesLoader != null)
		{
			IReadOnlyList<string> cookieConsentStylesheetsFromHttpContext = MsoSpHttpUtility.GetCookieConsentStylesheetsFromHttpContext(HttpContext.Current);
			if (cookieConsentStylesheetsFromHttpContext != null)
			{
				foreach (string item in cookieConsentStylesheetsFromHttpContext)
				{
					StaticResourcesLoader.AddCssResource(item);
				}
			}
		}
		if (SetFavIcon)
		{
			AssignFavicon(page);
		}
		RegisterCssResources();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("var __startTime = new Date();");
		if (EnableAjaxGlobalization)
		{
			if (User.RegionalSettings.UICulture.LCID != 1033)
			{
				stringBuilder.AppendLine("var __cultureInfo = " + ClientCultureInfo.GetCultureInfoString(User.RegionalSettings.UICulture) + ";");
			}
			if (EnableAjaxDataCulture && User.RegionalSettings.UICulture != User.RegionalSettings.DataCulture)
			{
				stringBuilder.AppendLine("var __dataCultureString = " + ClientCultureInfo.GetCultureInfoString(User.RegionalSettings.DataCulture) + ";");
			}
		}
		if (stringBuilder.Length > 0)
		{
			AddScriptBlock("CultureInfo", stringBuilder.ToString());
		}
		if (BaseDoc != null)
		{
			BaseDoc.ApplicationId = ApplicationId;
			if (UseMinicheck(page.Request, BaseDoc.FileSource, _noMiniCheckForSession))
			{
				BaseDoc.TryVerifyMiniCheck(User);
				ApplicationSettingsProvider.SetBootAppFromMiniCheck(BaseDoc);
				if (ApplicationSettingsProvider.BootAppFromMiniCheck && BaseDoc.IsMiniChecked)
				{
					UseChunkedEncoding = false;
				}
			}
		}
		BeginAsyncLoad();
		ApplicationSettingsProvider.InitializeBootstrapSettings(BaseDoc);
		RegisterScripts();
		RegisterPreloadImages();
		string scriptBody = "g_afterJs=new Date();";
		AddScriptBlock("ScriptsLoadedPerfTiming", scriptBody);
	}

	public static void RegisterNoReferrerTag(Page page)
	{
		if (!Config.GetClusterSpecificValueWithFallback("SetNoReferrerTag", defaultValue: true) || page == null || page.Header == null || page.Header.Controls == null)
		{
			return;
		}
		HtmlMeta htmlMeta = new HtmlMeta();
		htmlMeta.Name = "referrer";
		if (Config.GetValue("SetNoReferrerTagToNever", defaultValue: true))
		{
			htmlMeta.Content = "never";
		}
		else
		{
			UserAgentInfo userAgentInfo = new UserAgentInfo(HttpContext.Current.Request.UserAgent);
			if (userAgentInfo.IsInternetExplorerOrEdge || userAgentInfo.IsSafari)
			{
				if (Config.GetValue("SetNoReferrerTagToOriginForIE", defaultValue: true))
				{
					htmlMeta.Content = "origin";
				}
				else
				{
					htmlMeta.Content = "default";
				}
			}
			else
			{
				htmlMeta.Content = "origin-when-cross-origin";
			}
		}
		page.Header.Controls.Add(htmlMeta);
	}

	private void AddBootTelemetryCodeToPage()
	{
		if (!Config.GetValue("BrowserUlsIsEnabled", defaultValue: false) || !Config.GetValue("WacBootBeaconsAreEnabled", defaultValue: false))
		{
			SendBUlsBeaconAvailable = false;
			Log.TraceTag(7635363u, (LogCategory)385, Log.Level.Info, "WAC boot-related beacons are disabled");
			return;
		}
		string sessionIdFromCurrentContextItems = ConfigSettingsUtil.GetSessionIdFromCurrentContextItems();
		if (string.IsNullOrEmpty(sessionIdFromCurrentContextItems))
		{
			return;
		}
		string text = WebServiceBase + "RemoteUls.ashx?build=" + Config.BuildVersion;
		string machineCluster = GetMachineCluster();
		if (!string.IsNullOrEmpty(machineCluster))
		{
			text += string.Format(CultureInfo.InvariantCulture, "&waccluster={0}", new object[1] { machineCluster });
		}
		Stream manifestResourceStream = Assembly.GetExecutingAssembly().GetManifestResourceStream("BootBeaconsCore.js");
		Stream manifestResourceStream2 = Assembly.GetExecutingAssembly().GetManifestResourceStream("BootBeaconsImmediate.js");
		if (manifestResourceStream != null && manifestResourceStream2 != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (StreamReader streamReader = new StreamReader(manifestResourceStream))
			{
				string text2 = streamReader.ReadToEnd();
				text2 = text2.Replace("TO_BE_REPLACED_BOOT_BEACONS_BULS_ENPOINT_URL", text);
				text2 = text2.Replace("TO_BE_REPLACED_BOOT_BEACONS_USERSESSIONID_HEADER_NAME", "X-UserSessionId");
				text2 = text2.Replace("TO_BE_REPLACED_BOOT_BEACONS_USERSESSIONID", sessionIdFromCurrentContextItems);
				text2 = text2.Replace("TO_BE_REPLACED_BOOT_BEACONS_BROWSER_ULS_HEADER_NAME", "X-BrowserUlsBeacon");
				stringBuilder.AppendLine(text2);
			}
			using (StreamReader streamReader2 = new StreamReader(manifestResourceStream2))
			{
				stringBuilder.AppendLine(streamReader2.ReadToEnd());
			}
			AddScriptBlock("SessionBootTelemetry", stringBuilder.ToString(), addToHeader: true);
			SendBUlsBeaconAvailable = true;
			Log.TraceTag(7635392u, (LogCategory)385, Log.Level.Verbose, "WAC boot-related beacons are enabled");
		}
	}

	protected virtual void BeginAsyncLoad()
	{
	}

	protected virtual bool PageRequestWithoutCheckFile()
	{
		return false;
	}

	protected abstract void RegisterApplicationInit();

	private void AddResponseHeaders(HttpResponse response)
	{
		MsoSpHttpUtility.AddCommonPageHeaders(response);
	}

	private void AssignFavicon(Page page)
	{
		AssignFavicon(page, ApplicationId, User.RegionalSettings);
	}

	public static void AssignFavicon(Page page, OfficeApplicationId applicationId, RegionalSettings regionalSettings)
	{
		if (page == null)
		{
			throw new ArgumentNullException("page");
		}
		if (regionalSettings == null)
		{
			throw new ArgumentNullException("regionalSettings");
		}
		if (page.Items["AApplicationFaviconFilename"] == null)
		{
			string text;
			switch (applicationId)
			{
			default:
				return;
			case OfficeApplicationId.WebOneNote:
				text = "FavIcon_OneNote.ico";
				break;
			case OfficeApplicationId.WebVisio:
				text = "FavIcon_Visio.ico";
				break;
			case OfficeApplicationId.WebWord:
			case OfficeApplicationId.WebWordBroadcast:
				text = "FavIcon_Word.ico";
				break;
			case OfficeApplicationId.WebPowerPoint:
			case OfficeApplicationId.WebPowerPointBroadcast:
				text = "FavIcon_PPT.ico";
				break;
			}
			page.Items["AApplicationFaviconFilename"] = text;
			HtmlLink htmlLink = new HtmlLink();
			htmlLink.Attributes.Add("rel", "shortcut icon");
			htmlLink.Attributes.Add("href", GetFavIconUrl(regionalSettings, text));
			htmlLink.Attributes.Add("type", "image/vnd.microsoft.icon");
			page.Header.Controls.Add(htmlLink);
		}
	}

	public static bool GetMiniCheckParameters(HttpRequest request, out string miniCheckData, out string miniCheckSignature, out string miniCheckTtl)
	{
		miniCheckData = (miniCheckSignature = (miniCheckTtl = null));
		if (MsoSpHttpUtility.GetFormOrQueryStringParam(request, MiniCheckAdapterBase.MiniCheckDataInfoParamName) != null)
		{
			miniCheckData = MsoSpHttpUtility.GetFormOrQueryStringParam(request, MiniCheckAdapterBase.MiniCheckDataInfoParamName);
			miniCheckSignature = MsoSpHttpUtility.GetFormOrQueryStringParam(request, MiniCheckAdapterBase.MiniCheckSignatureInfoParamName);
			miniCheckTtl = MsoSpHttpUtility.GetFormOrQueryStringParam(request, MiniCheckAdapterBase.MiniCheckTtlParamName);
			return true;
		}
		return false;
	}

	protected virtual void RegisterCssResources()
	{
	}

	protected virtual void AddBootStrapCodeToPage()
	{
		AddBootTelemetryCodeToPage();
	}

	protected virtual void AddCssResource(string relativeCssPath, uint serverIndex)
	{
		if (StaticResourcesLoader == null)
		{
			Page.Header.Controls.Add(new LiteralControl("<link rel='stylesheet' type='text/css' href='" + Microsoft.Office.Web.Common.EnvironmentAdapters.HostEnvironment.StaticContentAdapter.Resolve(relativeCssPath) + "' onload='g_cssLT=new Date()'/>"));
		}
		else
		{
			StaticResourcesLoader.AddCssResource(Microsoft.Office.Web.Common.EnvironmentAdapters.HostEnvironment.StaticContentAdapter.Resolve(relativeCssPath));
		}
	}

	protected virtual void AddCssStyleBlock(string innerHtml)
	{
		if (StaticResourcesLoader == null)
		{
			HtmlGenericControl htmlGenericControl = new HtmlGenericControl("style")
			{
				InnerHtml = innerHtml
			};
			htmlGenericControl.Attributes["type"] = "text/css";
			Page.Header.Controls.Add(htmlGenericControl);
		}
		else
		{
			StaticResourcesLoader.AddCssStyleBlock(innerHtml);
		}
	}

	protected void AddScriptInclude(string scriptKey, string scriptUrl)
	{
		AddScriptIncludeInternal(scriptKey, scriptUrl, async: false, defer: false);
	}

	protected void AddScriptInclude(string scriptKey, string scriptUrl, bool defer)
	{
		AddScriptIncludeInternal(scriptKey, scriptUrl, async: false, defer);
	}

	protected void AddAsyncScriptInclude(string scriptKey, string scriptUrl, bool async)
	{
		AddScriptIncludeInternal(scriptKey, scriptUrl, async, defer: false);
	}

	private void AddScriptIncludeInternal(string scriptKey, string scriptUrl, bool async, bool defer)
	{
		bool flag = ApplicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.UseCrossOriginStaticScripts) && Config.GetValue("UseCrossOriginStaticScripts", defaultValue: true);
		if (StaticResourcesLoader == null)
		{
			Log.ShipAssertTag(4060173u, (LogCategory)385, !defer, "AddScriptIncludeInternal call with no StaticResourcesLoader and defer=true.");
			Log.ShipAssertTag(4060174u, (LogCategory)385, !flag, "AddScriptIncludeInternal call with no StaticResourcesLoader and useCrossOrigin=true.");
			Page.ClientScript.RegisterClientScriptInclude(scriptKey, scriptUrl);
		}
		else
		{
			StaticResourcesLoader.AddScriptInclude(scriptUrl, async, defer, flag);
		}
	}

	protected virtual void AddScriptBlock(string scriptKey, string scriptBody, bool addToHeader = false)
	{
		if (StaticResourcesLoader == null)
		{
			if (addToHeader)
			{
				Page.Header.Controls.Add(new LiteralControl("<script type='text/javascript'>" + scriptBody + "</script>"));
			}
			else
			{
				Page.ClientScript.RegisterClientScriptBlock(typeof(AApplication), scriptKey, scriptBody, addScriptTags: true);
			}
		}
		else
		{
			StaticResourcesLoader.AddScriptBlock(scriptBody, addToHeader);
		}
	}

	protected static string GetResoucePath(string resourceDir, string imageName, uint serverIndex)
	{
		return Microsoft.Office.Web.Common.EnvironmentAdapters.HostEnvironment.StaticContentAdapter.Resolve(resourceDir + imageName);
	}

	public static string GetResoucePathWithFlighting(string resourceDir, string imageName, uint serverIndex, BaseDocument baseDoc, StaticContentUrlOnFlightType flightType = StaticContentUrlOnFlightType.NoFlight)
	{
		string resoucePath = GetResoucePath(resourceDir, imageName, serverIndex);
		resoucePath = StaticContentResourceFlighting.MutateUrlToInvalidateCachce(resoucePath, flightType);
		if (StaticResourcesLoader.LogUniqueIdOnStaticContentUrlIsEnabled(baseDoc))
		{
			resoucePath = StaticResourcesLoader.AddStaticResourceIdToStaticContentUrl(resoucePath, baseDoc);
		}
		return resoucePath;
	}

	public static string GetSharedResourcePath(string resourceDir, string resourceFileName)
	{
		return Microsoft.Office.Web.Common.EnvironmentAdapters.HostEnvironment.StaticContentAdapter.Resolve(resourceDir + resourceFileName, includeFixedRelativePath: true, "WacSharedResourceApplicationRoot", "SharedHostNameOverride");
	}

	private void AddCSPResponseHeaders(HttpRequestBase request, HttpResponseBase response)
	{
		HashSet<string> allPossibleFontDomains = GetAllPossibleFontDomains();
		HashSet<string> allPossibleScriptDomains = GetAllPossibleScriptDomains();
		HashSet<string> allPossibleStyleDomains = GetAllPossibleStyleDomains();
		HashSet<string> allPossibleMediaDomains = GetAllPossibleMediaDomains();
		HashSet<string> allPossibleObjectDomains = GetAllPossibleObjectDomains();
		HashSet<string> tokenList = new HashSet<string> { "*" };
		HashSet<string> tokenList2 = new HashSet<string> { "*", "data:", "blob:" };
		bool isHttps = HttpHelper.IsRequestSsl(request);
		StringBuilder stringBuilder = new StringBuilder(500);
		AddCspRule(stringBuilder, "font-src", allPossibleFontDomains, "CSPFontEnabled", "CSPFontExtraTokens", isHttps);
		AddCspRule(stringBuilder, "script-src", allPossibleScriptDomains, "CSPScriptEnabled", "CSPScriptExtraTokens", isHttps);
		AddCspRule(stringBuilder, "style-src", allPossibleStyleDomains, "CSPStyleEnabled", "CSPStyleExtraTokens", isHttps);
		AddCspRule(stringBuilder, "media-src", allPossibleMediaDomains, "CSPMediaEnabled", "CSPMediaExtraTokens", isHttps);
		AddCspRule(stringBuilder, "object-src", allPossibleObjectDomains, "CSPObjectEnabled", "CSPObjectExtraTokens", isHttps);
		AddCspRule(stringBuilder, "child-src", tokenList, "CSPOtherRulesEnabled", null, isHttps);
		AddCspRule(stringBuilder, "img-src", tokenList2, "CSPOtherRulesEnabled", null, isHttps);
		string value = Config.GetValue("CSPOtherRulesExtraTokens", "");
		if (!string.IsNullOrWhiteSpace(value))
		{
			stringBuilder.Append(value);
			if (!value.EndsWith(" "))
			{
				stringBuilder.Append(" ");
			}
		}
		stringBuilder.Append("report-uri /reportcsp.ashx");
		response.AddHeader("Content-Security-Policy-Report-Only", stringBuilder.ToString());
	}

	private static void AddCspRule(StringBuilder sb, string ruleName, HashSet<string> tokenList, string enabledSettingName, string extraTokensSettingName, bool isHttps)
	{
		if (!Config.GetValue(enabledSettingName, defaultValue: false))
		{
			return;
		}
		sb.Append(ruleName);
		sb.Append(" ");
		if (!string.IsNullOrEmpty(extraTokensSettingName))
		{
			string value = Config.GetValue(extraTokensSettingName, "");
			if (!string.IsNullOrWhiteSpace(value))
			{
				tokenList.Add(value);
			}
		}
		if (tokenList.Count == 0)
		{
			sb.Append("'none'; ");
			return;
		}
		foreach (string token in tokenList)
		{
			sb.Append(token);
			sb.Append(" ");
		}
		if (isHttps)
		{
			sb.Append("https: ");
		}
		sb.Remove(checked(sb.Length - 1), 1);
		sb.Append("; ");
	}

	protected virtual HashSet<string> GetAllPossibleFontDomains()
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("data:");
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetResoucePath("/w", "unused.woff", 1u), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForSkypeChat", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForO365ShellService", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForSway", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForOfficeUiFabric", null), hashSet);
		return hashSet;
	}

	protected virtual HashSet<string> GetAllPossibleScriptDomains()
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("'self'");
		hashSet.Add("'unsafe-inline'");
		hashSet.Add("'unsafe-eval'");
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetResoucePath("/w", "unused.js", 1u), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetSharedResourcePath("/w", "unused.js"), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForSkypeChat", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForO365ShellService", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetConfigurationValue("OneDriveApiUrl"), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetConfigurationValue("OneDriveApiV72Url"), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetConfigurationValue("AppsForOfficeScriptDomain"), hashSet);
		if (CookieConsentRequired)
		{
			MsoSpHttpUtility.AddDomainsToCollection(MsoSpHttpUtility.GetCookieConsentJavascriptsDomainsFromHttpContext(HttpContext.Current), hashSet);
		}
		return hashSet;
	}

	protected virtual HashSet<string> GetAllPossibleStyleDomains()
	{
		HashSet<string> hashSet = new HashSet<string>();
		hashSet.Add("'self'");
		hashSet.Add("'unsafe-inline'");
		hashSet.Add("'unsafe-eval'");
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetResoucePath("/w", "unused.js", 1u), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetSharedResourcePath("/w", "unused.js"), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForSkypeChat", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForO365ShellService", null), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetConfigurationValue("OneDriveApiUrl"), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(GetConfigurationValue("OneDriveApiV72Url"), hashSet);
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForSway", null), hashSet);
		if (CookieConsentRequired)
		{
			MsoSpHttpUtility.AddDomainsToCollection(MsoSpHttpUtility.GetCookieConsentStylesheetsDomainsFromHttpContext(HttpContext.Current), hashSet);
		}
		return hashSet;
	}

	protected virtual HashSet<string> GetAllPossibleMediaDomains()
	{
		HashSet<string> hashSet = new HashSet<string>();
		MsoSpHttpUtility.AddDomainToCollectionIfPossible(Config.GetValue<List<string>>("CSPDomainsForSkypeChat", null), hashSet);
		return hashSet;
	}

	protected virtual HashSet<string> GetAllPossibleObjectDomains()
	{
		return new HashSet<string> { "'self'" };
	}

	protected abstract void RegisterScripts();

	protected void RegisterBootstrapSharedScripts(bool defer = false)
	{
		RegisterMicrosoftAjaxScript(defer);
		RegisterCookieComplianceScripts(defer);
	}

	protected void RegisterMicrosoftAjaxScript(bool defer = false)
	{
		AddScriptInclude("atlas", GetSharedResourcePath(AspNetAjaxScriptsBase, string.Format(CultureInfo.InvariantCulture, "MicrosoftAjax{0}.js", new object[1] { "" })), defer);
	}

	protected void RegisterCookieComplianceScripts(bool defer = false)
	{
		if (!CookieConsentRequired || CookieComplianceJSLoaded)
		{
			return;
		}
		string text = (Config.GetValue("CookieComplianceMinificationIsEnabled", defaultValue: false) ? ".min" : "");
		IReadOnlyList<string> cookieConsentJavascriptsFromHttpContext = MsoSpHttpUtility.GetCookieConsentJavascriptsFromHttpContext(HttpContext.Current);
		if (cookieConsentJavascriptsFromHttpContext != null)
		{
			int num = 0;
			foreach (string item in cookieConsentJavascriptsFromHttpContext)
			{
				AddScriptInclude("mscc" + checked(num++), item, defer);
			}
		}
		AddScriptInclude("waccookiecompliance", GetSharedResourcePath(CommonScriptsBase, string.Format(CultureInfo.InvariantCulture, "cookiecompliance{0}.js", new object[1] { text })), defer);
		CookieComplianceJSLoaded = true;
	}

	protected virtual string GetApplicationScriptPath(string scriptName, string debugSuffix)
	{
		return GetSharedResourcePath(CommonScriptsLcidBase, string.Format(CultureInfo.InvariantCulture, "{0}{1}.js", new object[2] { ConsolidatedIntlStringsOnBoot, debugSuffix }));
	}

	protected void RegisterPostBootstrapSharedScripts(bool defer = false)
	{
		if (ApplicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.IncludeAnimationLibraryOnPage))
		{
			AddScriptInclude("wacairspaceanimationlibrary", GetSharedResourcePath(CommonScriptsBase, "wacairspaceanimationlibrary.js"), defer);
		}
		if (!string.IsNullOrEmpty(ConsolidatedIntlStringsOnBoot))
		{
			AddScriptInclude(ConsolidatedIntlStringsOnBoot, GetApplicationScriptPath(ConsolidatedIntlStringsOnBoot, ""), defer);
		}
		else if (ApplicationSettingsProvider.Get(ApplicationSettings.BooleanSettings.IncludeCommonIntlOnPage))
		{
			AddScriptInclude("commonintl", GetSharedResourcePath(CommonScriptsLcidBase, string.Format(CultureInfo.InvariantCulture, "CommonIntl{0}.js", new object[1] { "" })), defer);
		}
	}

	protected void RegisterSharedScripts(bool defer = false)
	{
		RegisterBootstrapSharedScripts(defer);
		RegisterPostBootstrapSharedScripts(defer);
	}

	protected virtual void RegisterPreloadImages()
	{
	}

	protected virtual void LoadConfiguration()
	{
		if (PageStats.CheckFlag(PageStatsFlags, PageStatsFlag.CollectOnServer))
		{
			ApplicationInitMeasurement = PageStats.BeginMeasurement("Wac.AppInit");
		}
		else
		{
			ApplicationInitMeasurement = null;
		}
	}

	public static string GetConfigurationValue(string path)
	{
		return Config.GetValue(path, string.Empty);
	}

	public static AppEnvironment GetCurrentEnvironment()
	{
		if (!DogfoodUtil.IsDogfoodEnvironment())
		{
			if (!Config.IsProductionEnvironment())
			{
				return (AppEnvironment)0;
			}
			return (AppEnvironment)2;
		}
		return (AppEnvironment)1;
	}

	private Dictionary<string, string> GetCommonSettings(BaseDocument baseDoc, BaseUser user)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		ConfigSettingsUtil.MergeDictionaries(dictionary, ApplicationSettingsProvider.GetCommonApplicationSettings(BaseDoc));
		Dictionary<string, string> documentCommonSettings = DocumentSettingsProvider.GetDocumentCommonSettings(baseDoc, user, ApplicationId);
		ConfigSettingsUtil.MergeDictionaries(dictionary, documentCommonSettings);
		return dictionary;
	}

	protected string GenerateBrowserArguments(Dictionary<string, string> appArguments, bool isBootstrapOnly = false)
	{
		StringBuilder stringBuilder = new StringBuilder();
		GenerateBrowserArguments(appArguments, stringBuilder, isBootstrapOnly);
		return stringBuilder.ToString();
	}

	protected void GenerateBrowserArguments(Dictionary<string, string> appArguments, StringBuilder builder, bool isBootstrapOnly = false)
	{
		Dictionary<string, string> dictionary = (isBootstrapOnly ? ApplicationSettingsProvider.BootStrapCommonSettings : CommonSettings);
		if (dictionary != null)
		{
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			ConfigSettingsUtil.MergeDictionaries(dictionary2, dictionary);
			ConfigSettingsUtil.MergeDictionaries(dictionary2, appArguments);
			StringUtils.SerializeDictionaryToJson(dictionary2, builder);
		}
	}

	public static string GetClientEditDocumentUrl(BaseDocument doc)
	{
		string text = string.Empty;
		if (doc != null && (doc.PinnedUsersRights & BaseDocumentRights.Read) == BaseDocumentRights.Read)
		{
			text = doc.ClientUrl;
		}
		if (text == string.Empty)
		{
			string text2 = "doc is null";
			if (doc != null)
			{
				text2 = (doc.IsAnonymousUser ? "anonymous" : ("signedin" + doc.PinnedUsersRights));
			}
			Log.TraceTag(36442310u, (LogCategory)385, Log.Level.Info, "EditDocInClientUrl is empty because: " + text2);
		}
		return text;
	}

	public static string GetFavIconUrl(RegionalSettings regionalSettings, string favIconFile)
	{
		return HttpHelper.GetStaticContentUrl(string.Format(CultureInfo.InvariantCulture, Config.GetValue("CommonImageBase", string.Empty), new object[1] { regionalSettings.UIResourceSubDirectory }) + favIconFile);
	}

	public static string GetHostScenarioList(BaseDocument doc)
	{
		if (doc == null)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (doc.SupportsViewing)
		{
			stringBuilder.Append('V');
		}
		if (doc.SupportsEditing)
		{
			stringBuilder.Append('E');
		}
		if (doc.SupportsCobalt)
		{
			stringBuilder.Append('C');
		}
		if (doc.SupportsPublishing)
		{
			stringBuilder.Append('P');
		}
		if (doc.SupportsEditingWithLocks)
		{
			stringBuilder.Append('L');
		}
		if (doc.SupportsReviewing)
		{
			stringBuilder.Append('R');
		}
		return stringBuilder.ToString();
	}

	public static string GetResourceString(string resourceKey, CultureInfo uiCultureForResx)
	{
		if (_resourceManager == null)
		{
			AssemblyName name = Assembly.GetExecutingAssembly().GetName();
			AssemblyName assemblyName = new AssemblyName();
			assemblyName.Name = "Microsoft.Office.Web.Common.Intl";
			assemblyName.Version = name.Version;
			assemblyName.CultureInfo = CultureInfo.InvariantCulture;
			assemblyName.SetPublicKey(name.GetPublicKey());
			Assembly assembly = Assembly.Load(assemblyName);
			_resourceManager = new ResourceManager("Microsoft.Office.Web.Common.Intl", assembly);
		}
		if (uiCultureForResx == null)
		{
			return _resourceManager.GetString(resourceKey, CultureInfo.InvariantCulture);
		}
		return RegionalSettings.GetLocalizedString(_resourceManager, resourceKey, uiCultureForResx, "bin");
	}

	private void AddSetWebAppSplashScreenLabelScriptBlock()
	{
		Config.TryGetValue<string>("WebAppSplashScreenLabel", out var value);
		if (value == null)
		{
			throw new ArgumentOutOfRangeException("ApplicationId", ApplicationId, "Unsupported application id");
		}
		string resourceString = GetResourceString(value, RegionalInfo.UICultureForResx);
		string webAppBrandedShortName = ApplicationSettingsProvider.GetWebAppBrandedShortName();
		string text = MsoSpHttpUtility.EcmaScriptStringLiteralEncode(resourceString.Replace("{webappshort}", webAppBrandedShortName));
		AddScriptBlock("wacbootsplashscreenstartup", "var loadingLabel=document.getElementById('loadingLabel'); if(loadingLabel){if(loadingLabel.innerText != undefined){loadingLabel.innerText='" + text + "';}else{loadingLabel.textContent='" + text + "';}}");
	}

	public static string GetUserSessionIdFromContext(HttpContext context)
	{
		return GetUserSessionIdFromContext(new HttpContextWrapper(context));
	}

	public static string GetUserSessionIdFromContext(HttpContextBase context)
	{
		if (GetUserSessionIdFromContextOverride != null)
		{
			string text = GetUserSessionIdFromContextOverride(context);
			if (text != null)
			{
				return text;
			}
		}
		string text2 = MsoSpHttpUtility.GetParamFromRequest(context.Request, "X-UserSessionId", "usid", null, searchRtcQuerySignature: false);
		if (string.IsNullOrEmpty(text2) && Config.GetValue("ExcelRestUsidForSessionfulRequestsEnabled", defaultValue: false) && HttpHelper.GetCurrentBrowserPageUri(context).AbsolutePath.EndsWith("XlRestInternal.aspx", StringComparison.OrdinalIgnoreCase))
		{
			text2 = GetUserSessionIdForExcelRestRequests(context);
		}
		return text2;
	}

	public static bool GetLogHostRequestsFromContext(HttpContext context)
	{
		return GetLogHostRequestsFromContext(new HttpContextWrapper(context));
	}

	public static bool GetLogHostRequestsFromContext(HttpContextBase context)
	{
		if (!Config.GetClusterSpecificValueWithFallback("AllowHostRequestLogging", defaultValue: false))
		{
			return false;
		}
		if (Config.GetValue("LogHostRequests", defaultValue: false))
		{
			return true;
		}
		object obj = context.Items["X-LogHostRequests"];
		if (obj != null)
		{
			return (obj as bool?) ?? false;
		}
		return MsoSpHttpUtility.GetParamFromRequest(context.Request, "X-LogHostRequests", "loghostrequests", null, searchRtcQuerySignature: false) == "1";
	}

	public static void GetSwitcherHtmlAndCss(string commonImageBase, bool useO365ShellService, out string switcherHtml, out string switcherLocalizedCss)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		SwitcherParams val = new SwitcherParams
		{
			IconPath = commonImageBase,
			AttachJavascriptEvents = false,
			OverrideLandingPageLinksToRelativeCluster = true
		};
		if (useO365ShellService)
		{
			switcherHtml = SharedHeader.GetLoadingSwitcherHtml(val);
		}
		else
		{
			switcherHtml = SharedHeader.GetSwitcherHtml(val);
		}
		switcherLocalizedCss = SharedHeader.GetSwitcherLocalizedStyles();
	}

	public static string GetOpenMenuBrowseMoreHostUrl(BaseDocument baseDocument)
	{
		if (!MruServiceHostFamilyIsSkyDrive(baseDocument))
		{
			return string.Empty;
		}
		return Config.GetClusterSpecificValueWithFallback<string>("OpenMenuBrowseMoreSkyDriveUrl", null);
	}

	public static string GetOpenMenuBrowseMoreHostName(BaseDocument baseDocument, CultureInfo uiCultureForResx)
	{
		if (!MruServiceHostFamilyIsSkyDrive(baseDocument))
		{
			return string.Empty;
		}
		return GetResourceString("OneDriveBrand", uiCultureForResx);
	}

	public static bool SupportsGetMoreInfoForPersonalStorage(BaseDocument baseDocument)
	{
		if (Config.GetClusterSpecificValueWithFallback("GetMoreInfoOnWopiIsEnabled", defaultValue: false) && ConfigSettingListValueContainsEntry("SupportsGetMoreInfoHostList", baseDocument) && baseDocument != null)
		{
			return baseDocument.SupportsFileCreation;
		}
		return false;
	}

	public static bool HostSupportDocChat(BaseDocument baseDoc, bool isAppRestrictedByHost = false, bool appDocChatIsEditorsTableDependent = false)
	{
		if (baseDoc == null)
		{
			LogDocChatDisabled("baseDoc null");
			return false;
		}
		if (IsChatDisabledByHostInCurrentSession(HttpContext.Current.Request))
		{
			LogDocChatDisabled("dChat=1");
			return false;
		}
		if (baseDoc.UserNameUnknown || baseDoc.LimitedEdit)
		{
			LogDocChatDisabled("anonymous");
			return false;
		}
		if (!IsChatEnabledForCurrentRegion(baseDoc))
		{
			LogDocChatDisabled("datacenter");
			return false;
		}
		if (ConfigSettingListValueContainsEntry("DocChatForConsumerHostAllowList", baseDoc))
		{
			return true;
		}
		if (!Config.GetClusterSpecificValueWithFallback("DocChatForEnterpriseIsEnabled", defaultValue: false))
		{
			LogDocChatDisabled("brs");
			return false;
		}
		if (!ConfigSettingListValueContainsEntry("DocChatForEnterpriseHostAllowList", baseDoc))
		{
			LogDocChatDisabled("host");
			return false;
		}
		if (IsChatDisabledForTenant(baseDoc))
		{
			LogDocChatDisabled("tenant");
			return false;
		}
		bool flag = !appDocChatIsEditorsTableDependent || Config.GetClusterSpecificValueWithFallback("DocChatForEnterpriseViaEditorsTableIsEnabled", defaultValue: false);
		if (!flag)
		{
			LogDocChatDisabled("editors table");
			return false;
		}
		return flag;
	}

	private static void LogDocChatDisabled(string reason)
	{
		Log.TraceTag(37863817u, (LogCategory)846, Log.Level.Warning, "DocChat Disabled:{0}", reason);
	}

	private static bool IsChatDisabledForTenant(BaseDocument baseDoc)
	{
		if (baseDoc != null)
		{
			return ConfigSettingsUtil.ListValueContainsEntry("DocChatTenantOptoutList", baseDoc.TenantId);
		}
		return false;
	}

	private static bool HostSupportBasicChat(BaseDocument baseDoc, bool isAppRestrictedByHost = false)
	{
		if (baseDoc == null)
		{
			return false;
		}
		if (IsChatDisabledByHostInCurrentSession(HttpContext.Current.Request))
		{
			return false;
		}
		if (baseDoc.UserNameUnknown || baseDoc.LimitedEdit)
		{
			return false;
		}
		if (!IsChatEnabledForCurrentRegion(baseDoc))
		{
			return false;
		}
		bool num = !isAppRestrictedByHost || ConfigSettingListValueContainsEntry("BasicChatForViewersHostAllowList", baseDoc);
		bool flag = ConfigSettingListValueContainsEntry("BasicChatForEnterpriseHostAllowList", baseDoc) || ConfigSettingListValueContainsEntry("BasicChatForConsumerHostAllowList", baseDoc);
		return num && flag;
	}

	private static bool IsChatDisabledByHostInCurrentSession(HttpRequest request)
	{
		return (request.QueryString["dchat"] ?? "").Equals("1");
	}

	private static bool IsChatEnabledForCurrentRegion(BaseDocument baseDocument)
	{
		bool num = ConfigSettingListValueContainsEntry("SkypeDatacenterRestrictionHostAllowList", baseDocument);
		bool flag = ConfigSettingsUtil.ListValueContainsEntry("SwxClusterAllowList", GetMachineCluster());
		bool clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("SwxClusterBypassEnabled", defaultValue: false);
		if (num)
		{
			return flag || clusterSpecificValueWithFallback;
		}
		return true;
	}

	private static bool MruServiceHostFamilyIsSkyDrive(BaseDocument baseDocument)
	{
		return ConfigSettingListValueContainsEntry("MruServiceSkyDriveFamilyList", baseDocument);
	}

	public static bool ConfigSettingListValueContainsEntry(string setting, BaseDocument baseDocument)
	{
		if (!string.IsNullOrWhiteSpace(setting) && baseDocument != null)
		{
			return ConfigSettingsUtil.ListValueContainsEntry(setting, baseDocument.FileSource);
		}
		return false;
	}

	public static string GetRtcTransportProtocol(HttpRequest httpRequest)
	{
		string defaultValue = ((!HttpHelper.IsRequestSsl(httpRequest)) ? Config.GetValue("RtcTransportProtocolForHttp", "") : Config.GetValue("RtcTransportProtocolForHttps", ""));
		defaultValue = ConfigManagementUtils.UserOverWrittenSetting("PresenceCustomParamsAreEnabled", httpRequest, "X-RtcTransportProtocol", "wdRtcTransportProtocol", defaultValue);
		if (string.IsNullOrEmpty(defaultValue))
		{
			Log.TraceTag(4282209u, (LogCategory)478, Log.Level.Verbose, "Using default Realtime Channel transport protocol 'auto'");
		}
		else
		{
			Log.TraceTag(4282210u, (LogCategory)478, Log.Level.Verbose, $"Realtime Channel transport protocol overridden to '{defaultValue}'");
		}
		return defaultValue;
	}

	public static bool UseMinicheck(HttpRequest request, string fileSource, bool noMiniCheckForSession)
	{
		bool flag = !noMiniCheckForSession && MsoSpHttpUtility.GetFormOrQueryStringParam(request, MiniCheckAdapterBase.MiniCheckDataInfoParamName) != null && MiniCheckAdapterBase.MiniCheckBrsSettingIsEnabled(fileSource);
		if (!flag)
		{
			Log.TraceTag(5247297u, (LogCategory)828, Log.Level.Info, "UseMiniCheck return false: NoMiniCheckForSession={0}, MiniCheckDataExist={1}, MiniCheckConfigIsEnabled={2}", noMiniCheckForSession, MsoSpHttpUtility.GetFormOrQueryStringParam(request, MiniCheckAdapterBase.MiniCheckDataInfoParamName) != null, MiniCheckAdapterBase.MiniCheckBrsSettingIsEnabled(fileSource));
		}
		return flag;
	}

	public static bool DocChatIsEnabledWithBrsAndHost(BaseDocument baseDoc, bool isHeaderHidden, bool appBasicChatBrsEnabled, bool appDocChatBrsEnabled, bool isAppRestrictedByHost = false, bool appDocChatIsEditorsTableDependent = false)
	{
		if (IsDocChatForcedByAutomation())
		{
			return true;
		}
		bool flag = HostSupportDocChat(baseDoc, isAppRestrictedByHost, appDocChatIsEditorsTableDependent);
		return appDocChatBrsEnabled && flag;
	}

	private static bool IsDocChatForcedByAutomation()
	{
		if (!Config.GetClusterSpecificValueWithFallback("SkypeAutomationModeIsEnabled", defaultValue: false))
		{
			return false;
		}
		if (HttpContext.Current.Request.QueryString["wdDocChat"] == "1")
		{
			return true;
		}
		return false;
	}

	public static bool BasicChatIsEnabledWithBrsAndHost(BaseDocument baseDoc, bool isHeaderHidden, bool appBrsEnabled, bool isAppRestrictedByHost = false)
	{
		if (IsBasicChatForcedByAutomation())
		{
			return true;
		}
		if (isHeaderHidden)
		{
			return false;
		}
		bool flag = HostSupportBasicChat(baseDoc, isAppRestrictedByHost);
		return appBrsEnabled && flag;
	}

	private static string GetUserSessionIdForExcelRestRequests(HttpContextBase contextBase)
	{
		string result = string.Empty;
		try
		{
			string text = contextBase.Request.Headers["Workbook-Session-Id"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				result = HttpUtility.ParseQueryString(text.Trim())["usid"];
			}
		}
		catch
		{
		}
		return result;
	}

	private static bool IsBasicChatForcedByAutomation()
	{
		if (!Config.GetClusterSpecificValueWithFallback("SkypeAutomationModeIsEnabled", defaultValue: false))
		{
			return false;
		}
		if (HttpContext.Current.Request.QueryString["wdBasicChat"] == "1")
		{
			return true;
		}
		return false;
	}

	private static bool IsIE7()
	{
		if (HttpContext.Current != null && HttpContext.Current.Request != null && HttpContext.Current.Request.Browser != null && (string.Equals(HttpContext.Current.Request.Browser.Browser, "IE", StringComparison.OrdinalIgnoreCase) || string.Equals(HttpContext.Current.Request.Browser.Browser, "InternetExplorer", StringComparison.OrdinalIgnoreCase)))
		{
			return HttpContext.Current.Request.Browser.MajorVersion == 7;
		}
		return false;
	}

	public static bool SaveToAnotherFolderUIIsEnabledBrsAndHost(bool isSaveToAnotherFolderBrsEnabled, BaseDocument baseDocument)
	{
		if (isSaveToAnotherFolderBrsEnabled && ConfigSettingListValueContainsEntry("SaveAsToHostAllowList", baseDocument) && GetConfigurationValue("OneDriveApiV72Url") != string.Empty && (baseDocument == null || SupportsGetMoreInfoForPersonalStorage(baseDocument)))
		{
			return !IsIE7();
		}
		return false;
	}

	public static bool SaveAsToHostIsBrsAndHostEnabled(bool isSaveAsToHostBrsEnabled, bool isSaveToAnotherFolderBrsEnabled, bool isWacServerSaveAsEnabled, BaseDocument baseDocument)
	{
		if (!isWacServerSaveAsEnabled)
		{
			if (isSaveAsToHostBrsEnabled && !SaveToAnotherFolderUIIsEnabledBrsAndHost(isSaveToAnotherFolderBrsEnabled, baseDocument))
			{
				return ConfigSettingListValueContainsEntry("SaveAsToHostAllowList", baseDocument);
			}
			return false;
		}
		return true;
	}

	public static bool SaveToCloudStorageUiIsEnabledBrsAndHost(bool isSaveToCloudStorageBrsEnabled, BaseDocument baseDocument)
	{
		if (baseDocument == null)
		{
			return false;
		}
		bool flag = isSaveToCloudStorageBrsEnabled && Config.GetClusterSpecificValueWithFallback("UploadToSkyDriveIsEnabled", defaultValue: false) && ConfigSettingListValueContainsEntry("SaveToCloudStorageUIHostAllowList", baseDocument) && GetConfigurationValue("OneDriveApiUrl") != string.Empty;
		if (Config.GetClusterSpecificValueWithFallback("IsHideSaveToCloudStorageIfUserIsAlsoOwnerEnabled", defaultValue: false) && baseDocument.UserIdDoNotLog != null)
		{
			flag = flag && baseDocument.UserIdDoNotLog.Equals(baseDocument.SubscriberId, StringComparison.OrdinalIgnoreCase);
		}
		return flag;
	}

	public static string SkypeApiKey(BaseDocument baseDocument)
	{
		string clusterSpecificValueWithFallback = Config.GetClusterSpecificValueWithFallback("SkypeConsumerApiKey", string.Empty);
		string clusterSpecificValueWithFallback2 = Config.GetClusterSpecificValueWithFallback("SkypeBusinessApiKey", string.Empty);
		if (baseDocument == null)
		{
			return null;
		}
		if (GetSkypeExperience(baseDocument) != SkypeMode.Consumer)
		{
			return clusterSpecificValueWithFallback2;
		}
		return clusterSpecificValueWithFallback;
	}

	public static SkypeMode GetSkypeExperience(BaseDocument baseDocument)
	{
		if (baseDocument == null)
		{
			return SkypeMode.Unknown;
		}
		if (Config.GetClusterSpecificValueWithFallback("SkypeAutomationModeIsEnabled", defaultValue: false))
		{
			return SkypeMode.Test;
		}
		if (ConfigSettingListValueContainsEntry("BasicChatForConsumerHostAllowList", baseDocument) || ConfigSettingListValueContainsEntry("DocChatForConsumerHostAllowList", baseDocument))
		{
			return SkypeMode.Consumer;
		}
		if (ConfigSettingListValueContainsEntry("BasicChatForEnterpriseHostAllowList", baseDocument) || ConfigSettingListValueContainsEntry("DocChatForEnterpriseHostAllowList", baseDocument))
		{
			return SkypeMode.Enterprise;
		}
		return SkypeMode.Unknown;
	}

	protected abstract IFeatureSettings CreateFeatureSettings();

	public static void SendMarketingEmail(BaseDocument document, BaseUser user, OfficeApplicationId appId)
	{
		if (!ConfigSettingListValueContainsEntry("WelcomeEmailHostAllowList", document))
		{
			Log.TraceTag(5822470u, (LogCategory)851, Log.Level.Info, "Not sending welcome email because host is not part of the welcome email allowed list. File source: {0}", document?.FileSource);
		}
		else if (user == null || !user.IsAuthenticated)
		{
			Log.TraceTag(5822471u, (LogCategory)851, Log.Level.Info, "Not sending welcome email because user is not authenticated.");
		}
		else if (!Config.GetClusterSpecificValueWithFallback("WelcomeEmailIsEnabled", defaultValue: false))
		{
			Log.TraceTag(5822472u, (LogCategory)851, Log.Level.Info, "Welcome email is disabled via BRS/Server setting.");
		}
		else
		{
			Log.TraceTag(5822473u, (LogCategory)851, Log.Level.Info, "Calling the MarketingEmailUtil function");
			MarketingEmailUtils.SendWelcomeEmail(document.BestGuessUserId, document.PresenceUserId, document.Culture.Name, appId, inFlight: true, user.MemberName);
		}
	}

	protected static bool IsHeaderHidden(Page page)
	{
		return ConfigSettingsUtil.IsHeaderHidden(page.Request.QueryString);
	}

	protected static bool IsViewerChromeHidden(Page page)
	{
		return ConfigSettingsUtil.IsViewerChromeHidden(page.Request.QueryString);
	}

	protected static int CalculateToolbarWithTopbarHeight(bool hideHeaderRequested, bool hideViewerChromeRequested)
	{
		int num = ((!hideHeaderRequested) ? 50 : 0);
		int num2 = ((!hideViewerChromeRequested) ? 40 : 0);
		return checked(num + num2);
	}

	public static string GetMachineCluster()
	{
		if (!Config.GetValue("SupersliceRedirectionEnabled", defaultValue: false))
		{
			return null;
		}
		return ServiceInstanceFinder.MachineCluster;
	}

	public static string GetSessionStartInfoJson(HttpRequestBase request)
	{
		return request.Headers["X-SessionStartInfo-Json"] ?? "";
	}

	public static void LogSessionInformationAfterAppSettingsPopulation(Dictionary<string, string> settings, BaseDocument baseDoc)
	{
		if (settings != null && settings.Count > 0)
		{
			string value = LogSessionInformationAfterAppSettingsPopulation(GetSetting(settings, "SessionStartInfoJson"), GetSetting(settings, "FlightId"), GetSetting(settings, "FileName"), GetSetting(settings, "IsAnonymousUser"), Config.GetValue("SessionInformationAfterSettingsPopulationLoggingIsEnabled", defaultValue: false), GetSetting(settings, "MSCCEnabled"), baseDoc);
			if (!string.IsNullOrEmpty(value))
			{
				settings["SessionStartInfoJson"] = value;
			}
		}
	}

	private static string GetSetting(Dictionary<string, string> settings, string settingName)
	{
		string value = string.Empty;
		settings.TryGetValue(settingName, out value);
		return value;
	}

	public static string LogSessionInformationAfterAppSettingsPopulation(string sessionStartJson, string flightIds, string fileName, string isAnonymousUser, bool loggingIsEnabled, string cookieConsentRequired, BaseDocument baseDoc)
	{
		if (loggingIsEnabled)
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			if (!string.IsNullOrEmpty(sessionStartJson))
			{
				Dictionary<string, object> dictionary2 = DataMiningLoggingUtils.ReadJsonString<object>(sessionStartJson);
				if (dictionary2 != null)
				{
					foreach (KeyValuePair<string, object> item in dictionary2)
					{
						DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, item.Key, item.Value);
					}
				}
			}
			if (!string.IsNullOrEmpty(flightIds))
			{
				List<string> value = new List<string>(flightIds.Split(';'));
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "Flights", value);
			}
			if (baseDoc != null && baseDoc.IsChecked && baseDoc.Exists)
			{
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "FileExtension", baseDoc.FileExtension);
			}
			if (Config.GetValue("LogBaseDocFieldsWithPostCheckTagIsEnabled", defaultValue: true) && baseDoc != null && baseDoc.IsChecked && baseDoc.Exists)
			{
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "FileSizeBytes", baseDoc.Size);
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "IsBusinessUser", baseDoc.LicenseCheckForEditIsEnabled);
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "IsEduUser", baseDoc.IsEduUser);
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "CacheId", baseDoc.CacheKey?.GetHashCode());
			}
			DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "WFEVersion", Config.BuildVersion);
			DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "IsAnonymousUser", isAnonymousUser);
			DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "CookieConsentRequired", cookieConsentRequired);
			if (Config.GetValue("LogFlightingDeploymentIdIsEnabled", defaultValue: true) && HttpContext.Current.Items.Contains("AfdConfigurationStateId"))
			{
				DataMiningLoggingUtils.AddToLoggingDataIfNotNullOrEmpty(dictionary, "AfdConfigurationStateId", HttpContext.Current.Items["AfdConfigurationStateId"]);
			}
			string text = DataMiningLoggingUtils.FormatValuesWithoutFriendlyText(dictionary);
			Log.TraceTag(23196816u, (LogCategory)904, Log.Level.Info, text);
			return text;
		}
		return string.Empty;
	}
}
