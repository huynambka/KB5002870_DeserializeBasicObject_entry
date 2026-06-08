using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.IdentityModel.Claims;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.ApplicationServices;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppRedirectPage : LayoutsPageBase
{
	private const string Unknown = "<unknown>";

	private string m_oauthAppId;

	private Uri m_redirectLaunchUrl;

	private string m_appToken;

	private bool m_realmMatches;

	private string m_redirectMessage = "";

	private SPAppInstance m_appInstance;

	private bool m_doGet;

	private string m_errorCorrelationId = "";

	private string m_errorInfo = "";

	protected EncodedLiteral autohostedDeprecatedMessage;

	protected EncodedLiteral invalidAppRedirectMessage;

	protected override bool AllowAnonymousAccess
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			if (((UnsecuredLayoutsPageBase)this).Web.Site.IISAllowsAnonymous)
			{
				return (int)((UnsecuredLayoutsPageBase)this).Web.AnonymousState != 0;
			}
			return false;
		}
	}

	protected string RedirectLaunchUrl
	{
		get
		{
			if (!(m_redirectLaunchUrl == null))
			{
				return m_redirectLaunchUrl.OriginalString;
			}
			return string.Empty;
		}
	}

	protected string RedirectMessage => m_redirectMessage;

	protected string CorrelationId => ULS.CorrelationGetVisibleID().ToString("D");

	protected string ErrorCorrelationId => m_errorCorrelationId;

	protected string ErrorInfo => m_errorInfo;

	protected string AppToken
	{
		get
		{
			if (m_appToken != null)
			{
				return m_appToken;
			}
			return string.Empty;
		}
	}

	protected string WebSettingsCultureName
	{
		get
		{
			if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings != null)
			{
				return new CultureInfo(Convert.ToInt32(((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.LocaleId)).Name;
			}
			return Thread.CurrentThread.CurrentUICulture.Name;
		}
	}

	protected bool IsAutohostedApp { get; set; }

	protected bool IsInvalidRedirectUrl { get; set; }

	private string RedirectUrlQueryString
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "redirect_uri");
			if (string.IsNullOrEmpty(value))
			{
				value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SPRedirectToken");
			}
			return value;
		}
	}

	private string AppIdQueryString
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "client_id");
			if (string.IsNullOrEmpty(value))
			{
				value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SPRedirectToken");
			}
			return value;
		}
	}

	private string AppInstanceIdQueryString => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "instance_id");

	private string WelcomeQueryString => SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "welcome");

	private bool IsAnonymousQueryString => !string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "anon"));

	private bool MustAuthenticate
	{
		get
		{
			if (IsAnonymousQueryString)
			{
				return !((UnsecuredLayoutsPageBase)this).AllowAnonymousAccess;
			}
			return true;
		}
	}

	private SPAppInstance AppInstance => m_appInstance;

	protected override SPBasePermissions RightsRequired => (SPBasePermissions)(((LayoutsPageBase)this).RightsRequired | 0x1000);

	protected override void OnPreInit(EventArgs e)
	{
		if (!MustAuthenticate)
		{
			((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
		}
		((LayoutsPageBase)this).OnPreInit(e);
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		if (!((Control)(object)this).Page.IsPostBack)
		{
			if (SPRequestParameterUtility.TryGetValue<int>(((Page)this).Request, "dev_site_list") == 1)
			{
				SQM.DpIncrementOne((SQMDP)11090);
			}
			else if (SPRequestParameterUtility.TryGetValue<int>(((Page)this).Request, "quick_launch") == 1)
			{
				SQM.DpIncrementOne((SQMDP)11089);
			}
		}
		((LayoutsPageBase)this).OnLoad(e);
		try
		{
			SPSimpleUsageAndULSMonitoredScope val = new SPSimpleUsageAndULSMonitoredScope("AppRedirect-HandleRequest", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])null);
			try
			{
				HandleRequest();
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (UnauthorizedAccessException)
		{
			SPUtility.HandleAccessDenied(HttpContext.Current, false);
		}
	}

	private void HandleRequest()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		if (!((UnsecuredLayoutsPageBase)this).Web.IsAppWeb)
		{
			SPTenantAppUtils.EnsureAppTokenRequestAllowed(((UnsecuredLayoutsPageBase)this).Web, AppIdQueryString);
		}
		if (!string.IsNullOrEmpty(RedirectUrlQueryString) && !SPTenantAppUtils.IsAppLaunchUrlPrefixValid(RedirectUrlQueryString))
		{
			ULS.SendTraceTag(4477506u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Invalid redirect uri.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "redirect_uri" }));
		}
		if (((UnsecuredLayoutsPageBase)this).Web.IsAppWeb && !string.IsNullOrEmpty(AppIdQueryString) && !SPTenantAppUtils.MatchesExecutingAppPrincipal(AppIdQueryString))
		{
			ULS.SendTraceTag(2434126u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "App redirect called inside of app web where the principal of the app web does not match the app that is being launched.\nappid:{0}", new object[1] { AppIdQueryString });
			HttpResponse response = ((Page)this).Response;
			string text = SPTenantAppUtils.ReplaceAppTokensAndFixLaunchUrl(RedirectUrlQueryString, ((UnsecuredLayoutsPageBase)this).Web, (SPAppInstance)null);
			ULS.SendTraceTag(2434127u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Fixed launch url tokens: {0}", new object[1] { text });
			string text2 = SPUtility.GetNonAppDomainWebLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web.ParentWeb) + "appredirect.aspx?client_id=" + SPHttpUtility.UrlKeyValueEncode(AppIdQueryString) + "&redirect_uri=" + SPHttpUtility.UrlKeyValueEncode(text);
			ULS.SendTraceTag(2434128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Constructed redirect url for parent web:{0}", new object[1] { text2 });
			response.Clear();
			response.AddHeader("Location", text2);
			response.AddHeader("Cache-Control", "max-age=0");
			response.StatusCode = 302;
			response.StatusDescription = "Moved Temporarily";
			ULS.SendTraceTag(2434129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Redirecting to parent web.");
			response.End();
		}
		ValidateAndProcessRequest();
		if (AppInstance != null)
		{
			SPAppAnalyticsUtility.LogInstanceEvent(((UnsecuredLayoutsPageBase)this).Web.Site, (AppAnalyticsEventId)514, AppInstance.App.ProductId, AppInstance.Id);
		}
		((Control)(object)this).Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
		LogAppLaunchInformation();
		if (m_doGet)
		{
			SPUserEngagement.WriteLog("AppLifeCycleAppRedirectWith302", (Dictionary<string, object>)null);
			ULS.SendTraceTag(2404368u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Doing appredirect from appredirect.aspx: in site: {0} with 302 redirect to: {1}", new object[2]
			{
				((UnsecuredLayoutsPageBase)this).Web.ID.ToString(),
				RedirectLaunchUrl
			});
			SPUtility.Redirect(RedirectLaunchUrl, (SPRedirectFlags)1, HttpContext.Current);
			return;
		}
		SPUserEngagement.WriteLog("AppLifeCycleAppRedirectWithLaunchUrl", (Dictionary<string, object>)null);
		ULS.SendTraceTag(2102927u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Doing appredirect from appredirect.aspx: in site: {0} with RedirectLaunchUrl: {1}", new object[2]
		{
			((UnsecuredLayoutsPageBase)this).Web.ID.ToString(),
			RedirectLaunchUrl
		});
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ODPDepracateAutohostedApps, (SPWeb)null))
		{
			Regex regex = new Regex("^https://[0-9a-fA-F]{8}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{4}\\-[0-9a-fA-F]{12}.o365apps.net/", RegexOptions.Compiled);
			IsAutohostedApp = regex.IsMatch(RedirectLaunchUrl);
			if (IsAutohostedApp)
			{
				ULS.SendTraceTag(7612103u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Blocking autohosted redirection: in site: {0} with RedirectLaunchUrl: {1}", new object[2]
				{
					((UnsecuredLayoutsPageBase)this).Web.ID.ToString(),
					RedirectLaunchUrl
				});
				SetAutohostedDeprecatedMessage();
			}
		}
		SPRequestModule.SetBrowserNoCacheHeaders(HttpContext.Current, true);
	}

	private void UpdateAppSiteContexts(Guid productId, string userIdentity, string siteUrl)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		try
		{
			Guid id = SPServiceContext.Current.SiteSubscriptionId.Id;
			byte[] array = AppManagementServiceDatabase.GenerateCompositeKey(id, (AppManagementDataSetType)4, productId);
			AppManagementServiceApplicationProxy proxy = AppManagementServiceApplicationProxy.GetProxy(SPServiceContext.Current);
			SPServiceContextScope val = new SPServiceContextScope(SPServiceContext.Current);
			try
			{
				string appSiteContexts = proxy.GetAppSiteContexts(array, userIdentity);
				SPAppSiteContexts val2 = (SPAppSiteContexts)((appSiteContexts != null) ? ((object)SPUtilityInternal.GetDataContractObjectFromXmlString<SPAppSiteContexts>(appSiteContexts)) : ((object)new SPAppSiteContexts()));
				if (val2.PushSiteContext(siteUrl))
				{
					appSiteContexts = SPUtilityInternal.GetDataContractObjectAsXmlString((object)val2);
					proxy.PutAppSiteContexts(array, userIdentity, appSiteContexts);
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9299229u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppSiteContexts, (ULSTraceLevel)20, "App site contexts update failed.  {0}", new object[1] { ex.ToString() });
		}
	}

	private void LogAppLaunchInformation()
	{
		HttpContext context = ((Control)(object)this).Context;
		bool flag = context.User != null && context.User.Identity != null && context.User.Identity.IsAuthenticated;
		IClaimsIdentity val = null;
		if (flag)
		{
			IIdentity identity = context.User.Identity;
			val = (IClaimsIdentity)((identity is IClaimsIdentity) ? identity : null);
		}
		string text = ((val == null) ? "<unknown>" : ((IIdentity)val).Name);
		string text2 = ((AppInstance == null) ? "<unknown>" : AppInstance.Title);
		string text3 = ((AppInstance == null) ? "<unknown>" : AppInstance.Id.ToString("B"));
		string text4 = (string.IsNullOrEmpty(AppIdQueryString) ? "<unknown>" : AppIdQueryString);
		Guid guid = ((AppInstance == null) ? Guid.Empty : ((AppInstance.App == null) ? Guid.Empty : AppInstance.App.ProductId));
		SPUserEngagement.WriteLog("AppLifeCycleAppLaunch", new Dictionary<string, object>
		{
			{ "ProductId", guid },
			{ "AppInstanceId", text3 },
			{ "AppTitle", text2 }
		});
		ULS.SendTraceTag(4296861u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "User launching app in appredirect.aspx: AppTitle:{0}, AppInstanceId:{1}, AppOauthId:{2}, IsAuthenticated={3}, UserIdentityName={4}, ClaimsCount={5}, ProductId={6}", new object[7]
		{
			text2,
			text3,
			text4,
			flag,
			text,
			(val != null) ? val.Claims.Count : 0,
			(guid == Guid.Empty) ? "<unknown>" : guid.ToString("B")
		});
	}

	private void ValidateAndProcessRequest()
	{
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Expected O, but got Unknown
		//IL_0bff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c91: Expected O, but got Unknown
		//IL_0889: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5f: Unknown result type (might be due to invalid IL or missing references)
		string text = null;
		IsAutohostedApp = false;
		IsInvalidRedirectUrl = false;
		bool flag = false;
		bool flag2 = DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.AppRedirectUriValidation, (SPWeb)null);
		bool flag3 = DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.CustomAppRedirectRule, (SPWeb)null);
		if (!string.IsNullOrEmpty(AppInstanceIdQueryString))
		{
			ULS.SendTraceTag(5309538u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppRedirect: ValidateAndProcessRequest Case #1");
			Guid result = Guid.Empty;
			if (!Guid.TryParse(AppInstanceIdQueryString, out result))
			{
				ULS.SendTraceTag(4477508u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Unable to parse app instance specified on query string.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "instance_id" }));
			}
			SPReliabilityMonitorBase.WriteStartTag(6169941u, "AppRedirect_GetAppInstanceStart", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null);
			m_appInstance = SPAppCatalog.GetAppInstance(((UnsecuredLayoutsPageBase)this).Web, result);
			if (m_appInstance == null)
			{
				ULS.SendTraceTag(4477507u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "App Instance not found in app catalog.");
				SPReliabilityMonitorBase.WriteFailureTag(6169942u, "AppRedirect_GetAppInstanceFailure", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "instance_id" }));
			}
			ULS.SendTraceTag(5309539u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppRedirect: m_appInstance != null");
			m_oauthAppId = AppInstance.AppPrincipalId;
			text = AppInstance.LaunchUrl.ToString();
			flag = true;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.ODPDepracateAutohostedApps, (SPWeb)null))
			{
				IsAutohostedApp = AppInstance.RemoteAppUrl != null;
			}
		}
		else if (!string.IsNullOrEmpty(WelcomeQueryString) && ((UnsecuredLayoutsPageBase)this).Web.IsAppWeb)
		{
			ULS.SendTraceTag(5309568u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppRedirect: ValidateAndProcessRequest Case #2");
			m_appInstance = SPAppCatalog.GetAppInstanceForAppWeb(((UnsecuredLayoutsPageBase)this).Web);
			m_oauthAppId = AppInstance.AppPrincipalId;
			text = AppInstance.LaunchUrl.ToString();
			flag = true;
			ULS.SendTraceTag(2957954u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Using parent/host web to replace tokens instead of current web.  Parent web: {0}", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.ParentWebId });
		}
		else
		{
			ULS.SendTraceTag(5309569u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppRedirect: ValidateAndProcessRequest Case #3");
			if (string.IsNullOrEmpty(AppIdQueryString))
			{
				ULS.SendTraceTag(4477509u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "client_id expected on query string but not present.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredQueryString", new object[1] { "client_id" }));
			}
			m_oauthAppId = AppIdQueryString;
			text = RedirectUrlQueryString;
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(4477510u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "redirect_uri not found on query string.");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "MissingRequiredQueryString", new object[1] { "redirect_uri" }));
			}
			ULS.SendTraceTag(2434130u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "got client_id: {0} and instance_id: {1} from query string.", new object[2] { m_oauthAppId, text });
			if (flag2 || ContainsAppInstanceTokens(text))
			{
				ULS.SendTraceTag(2434131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "looking for app instance that matches client_id: {0}", new object[1] { m_oauthAppId });
				IList<SPAppInstance> appInstances = SPAppCatalog.GetAppInstances(((UnsecuredLayoutsPageBase)this).Web);
				foreach (SPAppInstance item in appInstances)
				{
					if (item.AppPrincipalId == null)
					{
						ULS.SendTraceTag(7688794u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "instance.AppPrincipalId is null.  Title: {0}  LaunchUrl: {1}", new object[2]
						{
							(item.Title == null) ? "null" : item.Title,
							(item.LaunchUrl == null) ? "null" : item.LaunchUrl.ToString()
						});
						continue;
					}
					string clientIdFromAppPrincipalEncodedClaim = SPAppPrincipalInfo.GetClientIdFromAppPrincipalEncodedClaim(item.AppPrincipalId);
					ULS.SendTraceTag(4296862u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "comparing m_oauthAppId: {0} and instance.AppPrincipalId: {1}", new object[2] { m_oauthAppId, item.AppPrincipalId });
					if (!item.AppPrincipalId.Equals(m_oauthAppId, StringComparison.OrdinalIgnoreCase) && !GuidsMatch(m_oauthAppId, clientIdFromAppPrincipalEncodedClaim))
					{
						continue;
					}
					m_appInstance = item;
					m_oauthAppId = item.AppPrincipalId;
					ULS.SendTraceTag(2434132u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "app instance found whose AppPrincipalId matches client_id {0}", new object[1] { item.AppPrincipalId });
					break;
				}
			}
		}
		ULS.SendTraceTag(2434133u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "redirectLaunUrl after getting it from query string, web or app instance: {0}", new object[1] { text });
		bool flag4 = text.StartsWith("~appWebUrl", StringComparison.Ordinal);
		text = SPTenantAppUtils.ReplaceAppTokensAndFixLaunchUrl(text, ((UnsecuredLayoutsPageBase)this).Web, AppInstance);
		ULS.SendTraceTag(2434134u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "redirectLaunUrl after getting token replacement: {0}", new object[1] { text });
		bool flag5 = false;
		Regex regex = new Regex("#[^\\/]*@");
		if (regex.Match(text).Success)
		{
			ULS.SendTraceTag(593282785u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "The redirect URL contains a # followed by @ which may indicate a redirection.", new object[1] { text });
			flag5 = true;
		}
		if (!Uri.TryCreate(text, UriKind.Absolute, out m_redirectLaunchUrl) || m_redirectLaunchUrl == null)
		{
			ULS.SendTraceTag(2434135u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Invalid redirectUri in appredirect.aspx. + Uri: {0}", new object[1] { text });
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUrl", new object[1] { text }));
		}
		if (m_redirectLaunchUrl.Equals(((UnsecuredLayoutsPageBase)this).Web.Url))
		{
			ULS.SendTraceTag(4477511u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "redirection url same as this web url.");
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppStartPage", new object[1] { AppInstance.App.ProductId }));
		}
		if (IsAutohostedApp)
		{
			SetAutohostedDeprecatedMessage();
		}
		AppRegistration val = new AppRegistration(SPServiceContext.Current);
		m_oauthAppId = SPAppPrincipalInfo.NormalizeAppIdentifier(SPServiceContext.Current, m_oauthAppId);
		ULS.SendTraceTag(2434136u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "m_oauthAppId after NormalizeAppIdentifier() {0}.  Now getting app principal info.", new object[1] { m_oauthAppId });
		bool flag6 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "tsapp") == "1";
		SPAppPrincipalInfo val2 = ((!flag6) ? val.GetAppInfo(m_oauthAppId) : GetAndValidateTenantScopedApp(val));
		Uri uri = null;
		if (flag2 && ((UnsecuredLayoutsPageBase)this).Web.Url != null)
		{
			uri = new Uri(((UnsecuredLayoutsPageBase)this).Web.Url);
		}
		if (SPAppPrincipalInfo.IsInternalAppPrincipal(val2.Name) || flag4)
		{
			ULS.SendTraceTag(2434137u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "App principal is internal or ~appWebUrl token was present in launch url.  principal:{0}", new object[1] { val2.Name });
			if (flag2 && !flag && !flag4)
			{
				SPTenantAppInformation val3 = null;
				Uri uri2 = null;
				if (m_appInstance == null)
				{
					ULS.SendTraceTag(7342041u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Can not find an active app instance for the requested app id {0}. The redirect Uri is: {1}.", new object[2] { m_oauthAppId, m_redirectLaunchUrl.OriginalString });
					if (flag6)
					{
						val3 = TryFindFromTenantScopedApps(((UnsecuredLayoutsPageBase)this).Web, m_oauthAppId);
						if (val3 == null)
						{
							ULS.SendTraceTag(9266125u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Can not find an active app instance for the requested app client id {0} from tenant scoped apps.", new object[1] { m_oauthAppId });
						}
						else if (val3.AppWebFullUrl != null)
						{
							uri2 = new Uri(val3.AppWebFullUrl);
						}
					}
				}
				if (m_appInstance == null && val3 == null)
				{
					ULS.SendTraceTag(9266126u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Can't find app instance for the requested app client id {0}.", new object[1] { m_oauthAppId });
					if (!IsCustomAppRedirectAllowed() && flag3)
					{
						ULS.SendTraceTag(8458688u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Can not find an active app instance. Throw exception since custom app redirect is not allowed.");
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { m_oauthAppId }));
					}
				}
				else if (uri != null && UrlsInSameTenant(m_redirectLaunchUrl.Authority, uri.Authority) && !flag5)
				{
					ULS.SendTraceTag(7989396u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Redirect Uri in appredirect.aspx is: {0}. The web uri is: {1}.", new object[2] { m_redirectLaunchUrl.OriginalString, uri.OriginalString });
				}
				else if ((m_appInstance == null || !(m_appInstance.LaunchUrl != null) || ContainsAppInstanceTokens(m_appInstance.LaunchUrl.ToString()) || !string.Equals(m_redirectLaunchUrl.Authority, m_appInstance.LaunchUrl.Authority, StringComparison.OrdinalIgnoreCase)) && (m_appInstance == null || !(m_appInstance.AppWebFullUrl != null) || !string.Equals(m_redirectLaunchUrl.Authority, m_appInstance.AppWebFullUrl.Authority, StringComparison.OrdinalIgnoreCase)) && (val3 == null || val3.LaunchUrl == null || !val3.LaunchUrl.Contains(SPHttpUtility.HtmlEncode(SPHttpUtility.UrlKeyValueEncode(m_redirectLaunchUrl.Authority)))) && (!(uri2 != null) || !string.Equals(m_redirectLaunchUrl.Authority, uri2.Authority, StringComparison.OrdinalIgnoreCase)))
				{
					if (flag6)
					{
						ULS.SendTraceTag(9266127u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Invalid redirect Uri in appredirect.aspx is: {0}. The Uri's authority is: {1}. TenantApp LaunchUrl: {2}, TenantApp AppWebFullUrl authority: {3}.", new object[4]
						{
							m_redirectLaunchUrl.OriginalString,
							m_redirectLaunchUrl.Authority,
							(val3 == null || val3.LaunchUrl == null) ? "null" : val3.LaunchUrl,
							(uri2 == null) ? "null" : uri2.Authority
						});
					}
					else
					{
						ULS.SendTraceTag(7342042u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Invalid redirect Uri in appredirect.aspx is: {0}. The Uri's authority is: {1}. The app instance's launch url is: {2}, and its AppWebFullUrl authority is: {3}.", new object[4]
						{
							m_redirectLaunchUrl.OriginalString,
							m_redirectLaunchUrl.Authority,
							(m_appInstance == null || m_appInstance.LaunchUrl == null) ? "null" : m_appInstance.LaunchUrl.ToString(),
							(m_appInstance == null || m_appInstance.AppWebFullUrl == null) ? "null" : m_appInstance.AppWebFullUrl.Authority
						});
					}
					if (!IsCustomAppRedirectAllowed() && flag3)
					{
						ULS.SendTraceTag(8458689u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Invalid redirect Uri in appredirect.aspx. Throw exception since custom app redirect is not allowed.");
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidUrl", new object[1] { m_redirectLaunchUrl.Authority }));
					}
				}
			}
			m_doGet = true;
			return;
		}
		SPReliabilityMonitorBase.WriteStartTag(6169943u, "AppRedirect_ValidateRedirectUrlStart", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null);
		ULS.SendTraceTag(2434138u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "decided that we need to do a POST to the app.");
		if (MustAuthenticate)
		{
			SPUtility.EnsureAuthentication();
		}
		try
		{
			if (val2.EndpointAuthorities.Count == 0)
			{
				ULS.SendTraceTag(4477512u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "no endpoint authorities so this app has no realm");
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppHasNoRealm", new object[1] { m_oauthAppId }));
			}
			if (val2.IsAllowedRedirectUri(m_redirectLaunchUrl))
			{
				m_realmMatches = true;
				m_redirectMessage = "EndpointAuthorityMatches";
			}
			else
			{
				m_realmMatches = false;
				m_redirectMessage = "EndpointAuthorityDoesNotMatch";
			}
			ULS.SendTraceTag(2434139u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "m_redirectMessage: {0}", new object[1] { m_redirectMessage });
			if (m_realmMatches)
			{
				ULS.SendTraceTag(2434140u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "realm matched attempting to get app token using GetAccessToken()");
				SPSimpleUsageAndULSMonitoredScope val4 = new SPSimpleUsageAndULSMonitoredScope("AppRedirect-AppLaunchGetAccessToken", (TraceSeverity)50, (ISPScopedPerformanceMonitor[])null);
				try
				{
					m_appToken = SPServerToAppServerAccessTokenManager.GetAccessToken(SPServiceContext.Current, m_oauthAppId, m_redirectLaunchUrl, (SPApplicationContextAccessTokenType)0, val2);
					return;
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			m_appToken = "";
			if (IsAutohostedApp || !flag2)
			{
				return;
			}
			string text2 = "";
			if (val2.RedirectUrl != null)
			{
				text2 = val2.RedirectUrl.Authority;
			}
			if (uri != null && UrlsInSameTenant(m_redirectLaunchUrl.Authority, uri.Authority) && !flag5)
			{
				ULS.SendTraceTag(7989397u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Redirect uri in appredirect.aspx: {0}. Uri authority is: {1}. Web uri is: {2}. Redirect authority is: {3}. Endpoint authorities: {4}.", new object[5]
				{
					m_redirectLaunchUrl.OriginalString,
					m_redirectLaunchUrl.Authority,
					uri.OriginalString,
					text2,
					val2.GetCommaSeparatedEndpointAuthorities()
				});
				return;
			}
			ULS.SendTraceTag(7342043u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Disallowed redirect uri in appredirect.aspx: {0}, with Uri authority: {1}. The app's redirect authority is: {2}, and its endpoint authorities: {3}.", new object[4]
			{
				m_redirectLaunchUrl.OriginalString,
				m_redirectLaunchUrl.Authority,
				text2,
				val2.GetCommaSeparatedEndpointAuthorities()
			});
			if (!IsCustomAppRedirectAllowed() && flag3)
			{
				ULS.SendTraceTag(8458690u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Display the redirect launch url for user to decide whether he/she wants to proceed.");
				IsInvalidRedirectUrl = true;
				SetInvalidAppRedirectdMessage(m_redirectLaunchUrl.OriginalString);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4477513u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "general error on appredirect");
			if (SPUtility.FIsFatalException(ex))
			{
				SPReliabilityMonitorBase.WriteFailureTag(6169944u, "AppRedirect_ValidateRedirectUrlFatalError", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
				throw;
			}
			SPReliabilityMonitorBase.WriteFailureTag(6169945u, "AppRedirect_ValidateRedirectUrlNonFatalError", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
			ULS.SendTraceTag(2434141u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "App token requested from appredirect.aspx for site: {0} but there was an error in generating it.  This may be a case when we do not need a token or when the app principal was not properly set up.  LaunchUrl:{1} Exception Message:{2}  Stacktrace: {3}.  Since this is a nonfatal error, it will be sanitized and posted to the app as part of the app launch.", new object[4]
			{
				((UnsecuredLayoutsPageBase)this).Web.ID.ToString(),
				m_redirectLaunchUrl,
				ex.Message,
				ex.StackTrace
			});
			m_errorCorrelationId = ULS.CorrelationGetVisibleID().ToString("D");
			Exception ex2 = null;
			m_errorInfo = SPUtility.GetErrorMessageFromException(ex, false, ref ex2);
		}
	}

	private void SetAutohostedDeprecatedMessage()
	{
		((Literal)(object)autohostedDeprecatedMessage).Text = "<br/><span class=\"ms-message-text\">" + string.Format(SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appredirect_autohosted_notification", new object[0])), "<a href=\"http://go.microsoft.com/fwlink/?LinkId=509889\">", "</a>", "<br/>") + "</span>";
	}

	private void SetInvalidAppRedirectdMessage(string appRedirectUrl)
	{
		((Literal)(object)invalidAppRedirectMessage).Text = "<br/><span class=\"ms-message-text\">" + string.Format(CultureInfo.CurrentCulture, SPHttpUtility.HtmlEncode(((UnsecuredLayoutsPageBase)this).GetResourceString("appredirect_invalidurl_notification", new object[0])), "<br/>", SPHttpUtility.HtmlEncode(appRedirectUrl), "<br/> <br/>", "<a href=\"javascript:redirectOnClick()\">", "</a>", "<br/> <br/>", "<br/>") + "</span>";
	}

	private SPAppPrincipalInfo GetAndValidateTenantScopedApp(AppRegistration appreg)
	{
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		SPAppPrincipalWithTenantPermissions appPermissions = appreg.GetAppPermissions(m_oauthAppId, (Guid?)null, true, true, false);
		if (!appPermissions.AppInstanceId.HasValue || string.IsNullOrEmpty(appPermissions.DeploymentData))
		{
			ULS.SendTraceTag(2470546u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "The app's deployment data is empty or its tenant app instance is null. DeploymentData={0}, AppInstanceId={1}", new object[2]
			{
				appPermissions.DeploymentData,
				appPermissions.AppInstanceId.HasValue ? appPermissions.AppInstanceId.Value.ToString() : "<null>"
			});
			SPTenantAppUtils.InvalidateTenantAppEtag(((UnsecuredLayoutsPageBase)this).Web);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppDoesNotHaveInstallationInstance", new object[0]));
		}
		SPTenantAppInstanceData val = null;
		try
		{
			SPReliabilityMonitorBase.WriteStartTag(6169946u, "DeserializeTenantScopedAppDataStart", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null);
			val = SPUtilityInternal.GetDataContractObjectFromXmlString<SPTenantAppInstanceData>(appPermissions.DeploymentData);
		}
		catch (SerializationException)
		{
			SPReliabilityMonitorBase.WriteFailureTag(6169947u, "DeserializeTenantScopedAppDataFailure", GetUserIdentityFromContext(((Control)(object)this).Context), default(Guid), (SPLogType)0, (Dictionary<string, object>)null, (string)null, (Enum)null, (Enum)null, (Enum)null);
			ULS.SendTraceTag(2470547u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)20, "Failed to deserialize tenant app data. AppId={0}, DeploymentData={1}", new object[2] { m_oauthAppId, appPermissions.DeploymentData });
		}
		if (val != null && !val.ShouldApplyTo(SPResourcePath.GetDecodedUrlOrDefault(((UnsecuredLayoutsPageBase)this).Site.ServerRelativePath), ((UnsecuredLayoutsPageBase)this).Site.Url, ((UnsecuredLayoutsPageBase)this).Site.ID, SPTenantAppInstanceData.CombineWebTemplateName(((UnsecuredLayoutsPageBase)this).Web.WebTemplateId, (int)((UnsecuredLayoutsPageBase)this).Web.Configuration)))
		{
			ULS.SendTraceTag(2470548u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "The app's deployment data for app {0} does not apply to webTemplateId={1}, webTemplateConfigurationId={2} serverRelativeUrl={3}, fullUrl={4}", new object[5]
			{
				m_oauthAppId,
				((UnsecuredLayoutsPageBase)this).Web.WebTemplateId,
				((UnsecuredLayoutsPageBase)this).Web.Configuration,
				SPResourcePath.GetDecodedUrlOrDefault(((UnsecuredLayoutsPageBase)this).Site.ServerRelativePath),
				((UnsecuredLayoutsPageBase)this).Site.Url
			});
			SPTenantAppUtils.InvalidateTenantAppEtag(((UnsecuredLayoutsPageBase)this).Web);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppDoesNotHaveInstallationInstance", new object[0]));
		}
		return appPermissions.AppPrincipal;
	}

	private bool ContainsAppInstanceTokens(string url)
	{
		if (!url.Contains("{StandardTokens}") && !url.Contains("{AppWebUrl}") && !url.Contains("~appWebUrl") && !url.Contains("{RemoteAppUrl}"))
		{
			return url.Contains("~remoteAppUrl");
		}
		return true;
	}

	private string GetUserIdentityFromContext(HttpContext context)
	{
		if (context.User != null && context.User.Identity != null)
		{
			return context.User.Identity.Name;
		}
		return null;
	}

	private bool GuidsMatch(string guid1, string guid2)
	{
		Guid result = Guid.Empty;
		Guid result2 = Guid.Empty;
		if (Guid.TryParse(guid1, out result) && Guid.TryParse(guid2, out result2))
		{
			return result.Equals(result2);
		}
		return false;
	}

	protected override void TryToRedirectMobileAccess()
	{
	}

	internal string GetCustomAppRedirectAllowed()
	{
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		string text = null;
		try
		{
			if (((UnsecuredLayoutsPageBase)this).Web != null && ((UnsecuredLayoutsPageBase)this).Web.Site != null)
			{
				SPSiteSubscription siteSubscription = ((UnsecuredLayoutsPageBase)this).Web.Site.SiteSubscription;
				if (siteSubscription != null)
				{
					SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
					if (settings != null)
					{
						ULS.SendTraceTag(8783360u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Ready to get CustomAppRedirect allowed value.");
						if (settings.TryGetProperty("CustomAppRedirect", ref text))
						{
							flag = true;
							ULS.SendTraceTag(8267991u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Able to retrieve the tenant setting value. CustomAppRedirect allowed value is {0}.", new object[1] { text });
						}
						else
						{
							flag = true;
							ULS.SendTraceTag(9266128u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "GetCustomAppRedirectAllowed. TryGetProperty doesn't get value since the property was not specifically set. This is the default.");
						}
					}
					else
					{
						ULS.SendTraceTag(9266129u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "GetCustomAppRedirectAllowed. SPSiteSubscriptionSettings is null.");
					}
				}
				else
				{
					ULS.SendTraceTag(9266130u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "GetCustomAppRedirectAllowed. siteSubscription is null.");
				}
			}
			else
			{
				ULS.SendTraceTag(9266131u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "GetCustomAppRedirectAllowed. Web or Web.Site is null.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8267992u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "GetCustomAppRedirectAllowed failed. {0}", new object[1] { ex.Message });
			throw;
		}
		if (!flag)
		{
			ULS.SendTraceTag(9266132u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "GetCustomAppRedirectAllowed. Failed to get the CustomAppRedirect value. Will throw exception.");
			if (DarkDeploymentUtility.IsFeatureEnabledEx(ExpFeatureId.CustomAppRedirectRule, (SPWeb)null))
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "GenericUnexpectedError", new object[0]));
			}
		}
		return text;
	}

	internal bool IsCustomAppRedirectAllowed()
	{
		bool flag = true;
		if (SPGlobal.IsSPO)
		{
			string customAppRedirectAllowed = GetCustomAppRedirectAllowed();
			flag = customAppRedirectAllowed != null && string.Equals(customAppRedirectAllowed, "1", StringComparison.OrdinalIgnoreCase);
			if (flag)
			{
				ULS.SendTraceTag(8783361u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "CustomAppRedirect is allowed.");
			}
			else
			{
				ULS.SendTraceTag(8267993u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "CustomAppRedirect is not allowed. The value is 0 or not specifically set (default).");
			}
		}
		else
		{
			flag = SPUtility.AllowCustomAppRedirects;
			if (flag)
			{
				ULS.SendTraceTag(9266133u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "SPFarm property CustomAppRedirect value is true.");
			}
			else
			{
				ULS.SendTraceTag(9266134u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "SPFarm property CustomAppRedirect value is false or not set.");
			}
		}
		return flag;
	}

	private bool UrlsInSameTenant(string url1, string url2)
	{
		if (url1 == null || url2 == null)
		{
			return false;
		}
		ULS.SendTraceTag(18128964u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "UrlsInSameTenant in appredirect.aspx. Url1: {0}. Url2: {1}.", new object[2] { url1, url2 });
		if (url1.Length == 0 || url2.Length == 0)
		{
			return false;
		}
		string value = "-";
		string value2 = ".";
		int num = url1.IndexOf(value);
		bool flag = num != -1;
		int num2 = url2.IndexOf(value);
		bool flag2 = num2 != -1;
		if (!flag && !flag2)
		{
			return string.Equals(url1, url2, StringComparison.OrdinalIgnoreCase);
		}
		int num3 = url1.IndexOf(value2);
		bool flag3 = num3 != -1;
		int num4 = url2.IndexOf(value2);
		bool flag4 = num4 != -1;
		if (flag3 != flag4)
		{
			return false;
		}
		if (flag3 && flag4 && !string.Equals(url1.Substring(num3), url2.Substring(num4), StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (!flag)
		{
			num = (flag3 ? num3 : url1.Length);
		}
		if (!flag2)
		{
			num2 = (flag4 ? num4 : url2.Length);
		}
		return string.Equals(url1.Substring(0, num), url2.Substring(0, num2), StringComparison.OrdinalIgnoreCase);
	}

	internal SPTenantAppInformation TryFindFromTenantScopedApps(SPWeb web, string oauthAppId)
	{
		SPTenantAppInformation val = null;
		try
		{
			List<SPTenantAppInformation> tenantAppInformationCollection = TenantAppUtility.GetTenantAppInformationCollection(web, 0);
			if (tenantAppInformationCollection != null)
			{
				foreach (SPTenantAppInformation item in tenantAppInformationCollection)
				{
					if (string.Equals(item.AppPrincipalId, oauthAppId, StringComparison.OrdinalIgnoreCase))
					{
						val = item;
						ULS.SendTraceTag(9266135u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Found app instance from tenant scoped apps whose OAuthId matches app principal Id {0}.", new object[1] { oauthAppId });
						break;
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(9266136u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Note while trying to find app {0} from tenant scoped apps, received an exception: {1}.", new object[2]
			{
				oauthAppId,
				ex.ToString()
			});
		}
		if (val == null)
		{
			ULS.SendTraceTag(9266137u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Couldn't find app {0} from tenant scoped apps.", new object[1] { oauthAppId });
		}
		return val;
	}
}
