using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class AppWebProxyPage : LayoutsPageBase
{
	private const string QueryStringNameSilentSignInRedirected = "SP.SilentSignInRedirected";

	private const string QueryStringNameAppWebProxyUrl = "SP.AppWebProxyUrl";

	private const string QueryStringNameCloseWindow = "SP.CloseWindow";

	private const string QueryStringNameReturnUrl = "SP.ReturnUrl";

	private const string QueryStringNameSignInWebUrl = "SP.SignInWebUrl";

	private const string QueryStringNameClientTag = "SP.ClientTag";

	private const string QueryStringNameAppPageUrl = "SP.AppPageUrl";

	private const string QueryStringNameReturnUrlCookie = "SP.ReturnUrlCookie";

	private const string PageNameSilentSignIn = "SilentSignIn.aspx";

	private const string PageNameAppWebProxy = "AppWebProxy.aspx";

	private const string PageNameAuthenticate = "Authenticate.aspx";

	private bool AlreadyRedirected
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.SilentSignInRedirected", (SPRequestParameterSource)0);
			return !string.IsNullOrEmpty(value);
		}
	}

	private string ReturnUrl
	{
		get
		{
			string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.ReturnUrl", (SPRequestParameterSource)0);
			if (!string.IsNullOrEmpty(value))
			{
				return value;
			}
			string value2 = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.ReturnUrlCookie", (SPRequestParameterSource)0);
			if (value2 != null)
			{
				HttpCookie httpCookie = ((Page)this).Request.Cookies[value2];
				if (httpCookie != null)
				{
					string value3 = httpCookie.Value;
					value = SPHttpUtility.Base64UrlDecode(value3);
					ULS.SendTraceTag(4834316u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Find returnUrl from cookie. ReturnUrl={0}", new object[1] { value });
					return value;
				}
			}
			ULS.SendTraceTag(4834317u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)200, "No return url");
			return null;
		}
	}

	protected override bool AllowAnonymousAccess => true;

	protected internal override bool DisableDeltaRedirect => true;

	public AppWebProxyPage()
	{
		((LayoutsPageBase)this).RightsCheckMode = (RightsCheckModes)0;
	}

	private bool RedirectToSilentSignInPageIfAnonymousAppWebRequest()
	{
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		if (SPUtilityInternal.IsUserAuthenticated)
		{
			ULS.SendTraceTag(3707076u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "User is authenticated.");
			return false;
		}
		if (!((UnsecuredLayoutsPageBase)this).Web.IsAppWeb)
		{
			ULS.SendTraceTag(3707077u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "Request to non-app web.");
			return false;
		}
		if (AlreadyRedirected)
		{
			ULS.SendTraceTag(3707078u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "The request is already redirected from silentSignIn.aspx page. Do not redirect again.");
			return false;
		}
		if (!SPSecurityTokenServiceManager.LocalOrThrow.BypassIdentityProviderForAppWebs)
		{
			ULS.SendTraceTag(3707079u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Silent sign is not enabled, cannot use silent signin page.");
			return false;
		}
		ULS.SendTraceTag(3707080u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Constructing Silent sign-in page url");
		string text = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.SignInWebUrl", (SPRequestParameterSource)0);
		if (!string.IsNullOrWhiteSpace(text))
		{
			ULS.SendTraceTag(4542934u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "Use {0} query string. hostWebFullUrl={1}", new object[2] { "SP.SignInWebUrl", text });
			if (!Uri.TryCreate(text, UriKind.Absolute, out var _))
			{
				ULS.SendTraceTag(4542935u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Invalid hostWebFullUrl={0}", new object[1] { text });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "SP.SignInWebUrl" }));
			}
			ULS.SendTraceTag(4542936u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "Checking whether {0} is in the same subscription as context site", new object[1] { text });
			SPSite val = new SPSite(text);
			try
			{
				if (!SPAppContextSite.InSameSubscription(((UnsecuredLayoutsPageBase)this).Site, val))
				{
					ULS.SendTraceTag(4542937u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "The {0} is not in the same subscription as context site", new object[1] { text });
					throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "SP.SignInWebUrl" }));
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
			ULS.SendTraceTag(4542938u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "The {0} is in the same subscription as context site", new object[1] { text });
		}
		else
		{
			Guid webId = ((UnsecuredLayoutsPageBase)this).Web.ID;
			Guid siteId = ((UnsecuredLayoutsPageBase)this).Site.ID;
			SPUrlZone zone = ((UnsecuredLayoutsPageBase)this).Site.Zone;
			string parentWebServerRelativeUrl = null;
			ULS.SendTraceTag(3707081u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "RunWithElevatedPrivileges to get host web URL");
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0012: Expected O, but got Unknown
				SPSite val2 = new SPSite(siteId, zone);
				try
				{
					SPWeb val3 = val2.OpenWeb(webId);
					try
					{
						Guid parentWebId = val3.ParentWebId;
						SPWeb val4 = val2.OpenWeb(parentWebId);
						try
						{
							parentWebServerRelativeUrl = val4.ServerRelativeUrl;
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val3)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			});
			ULS.SendTraceTag(3707082u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "ParentWebServerRelativeUrl={0}", new object[1] { parentWebServerRelativeUrl });
			text = ((UnsecuredLayoutsPageBase)this).Site.MakeNonAppHostHeaderUrl(parentWebServerRelativeUrl);
		}
		string url = ((UnsecuredLayoutsPageBase)this).Web.Url;
		VariantConfiguration.GetGlobalSnapshot();
		string text2 = BuildSignInUrlUsingRelativeUrl(text, url);
		ULS.SendTraceTag(4834318u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Use RelativeSignInUrl={0}", new object[1] { text2 });
		ULS.SendTraceTag(3707084u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "RedirectTo silent sign-in page. RedirectUrl={0}, ClientTag='{1}', AppPageUrl='{2}', ReturnUrl='{3}'", new object[4]
		{
			text2,
			SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.ClientTag", (SPRequestParameterSource)0),
			SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.AppPageUrl", (SPRequestParameterSource)0),
			ReturnUrl
		});
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.AppPageUrl", (SPRequestParameterSource)0);
		if (!string.IsNullOrEmpty(value) && Uri.TryCreate(value, UriKind.Absolute, out var _) && string.IsNullOrEmpty(ReturnUrl))
		{
			ULS.SendTraceTag(4812946u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Redirect using client javascript");
			string format = "\r\n<html>\r\n<head>\r\n    <meta http-equiv='X-UA-Compatible' content='IE=8' />\r\n    <meta http-equiv='Content-Type' content='text/html; charset=utf-8' />\r\n    <meta http-equiv='Expires' content='0' />\r\n</head>\r\n<body>\r\n<script type='text/javascript'>\r\nvar responseInfo = {{}};\r\nresponseInfo.command = 'Report';\r\nresponseInfo.postMessageId = 'SP.RequestExecutorRedirect';\r\nresponseInfo.errorCode = -1008;\r\nresponseInfo.errorMessage = '{0}';\r\nresponseInfo.responseText = '{2}';\r\nvar origin = '{1}';\r\nvar redirectUrl = '{2}';\r\nif (window.parent && window.parent.postMessage && window.JSON)\r\n{{\r\n    data = JSON.stringify(responseInfo);\r\n    if (window.console && window.console.log)\r\n    {{\r\n        console.log('Redirect.PostMessage: Origin=' + origin + ', Data=' + data);\r\n    }}\r\n    window.parent.postMessage(data, origin);\r\n}}\r\nwindow.setTimeout(\r\nfunction()\r\n{{\r\n    window.location.href = redirectUrl;\r\n}},\r\n0);\r\n</script>\r\n</body>\r\n</html>\r\n";
			string text3 = string.Format(CultureInfo.InvariantCulture, "CorrelationId={0}, RedirectUrl={1}", new object[2]
			{
				ULS.CorrelationGetVisibleID().ToString("D"),
				text2
			});
			((Page)this).Response.Clear();
			((Page)this).Response.Write(string.Format(CultureInfo.InvariantCulture, format, new object[3]
			{
				SPHttpUtility.EcmaScriptStringLiteralEncode(text3),
				SPHttpUtility.EcmaScriptStringLiteralEncode(value),
				SPHttpUtility.EcmaScriptStringLiteralEncode(SPHttpUtility.UrlPathEncode(text2, true))
			}));
			((Page)this).Response.End();
		}
		else
		{
			ULS.SendTraceTag(4812947u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Redirect using SPUtility.Redirect");
			SPUtility.Redirect(text2, (SPRedirectFlags)1025, ((Control)(object)this).Context);
		}
		return true;
	}

	private string BuildSignInUrlUsingRelativeUrl(string hostWebFullUrl, string appWebFullUrl)
	{
		string layoutsFolder = SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web);
		layoutsFolder = SPUrlUtility.CombineUrl(layoutsFolder, "AppWebProxy.aspx");
		layoutsFolder = SPUtilityInternal.AppendQueryStringParameterToUrl(layoutsFolder, "SP.SilentSignInRedirected", "1");
		layoutsFolder = SPUtilityInternal.AppendQueryParametersToUrl(layoutsFolder, (IEnumerable<string>)new string[2] { "SP.CloseWindow", "SP.ClientTag" }, ((Page)this).Request.QueryString);
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.ReturnUrl", (SPRequestParameterSource)0);
		if (!string.IsNullOrEmpty(value))
		{
			string text = "SP.ReturnUrl" + Guid.NewGuid().ToString("N");
			HttpCookie httpCookie = new HttpCookie(text, SPHttpUtility.Base64UrlEncode(value));
			httpCookie.Expires = DateTime.UtcNow.AddMinutes(5.0);
			if (!SPFarm.CheckFlag((ServerDebugFlags)114))
			{
				Uri contextUri = SPAlternateUrl.ContextUri;
				if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
				{
					httpCookie.Secure = true;
				}
				httpCookie.HttpOnly = true;
			}
			ULS.SendTraceTag(4834319u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "Add ReturnUrl to cookie. Name={0}, Value={1}", new object[2] { text, value });
			((Page)this).Response.AppendCookie(httpCookie);
			layoutsFolder = SPUtilityInternal.AppendQueryStringParameterToUrl(layoutsFolder, "SP.ReturnUrlCookie", text);
		}
		string text2 = SPUrlUtility.CombineUrl(appWebFullUrl, SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		text2 = SPUrlUtility.CombineUrl(text2, "SilentSignIn.aspx");
		text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "redirect_uri", layoutsFolder);
		text2 = SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "RedirectUriFlags", 1);
		string layoutsFolder2 = SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web);
		layoutsFolder2 = SPUrlUtility.CombineUrl(layoutsFolder2, "SilentSignIn.aspx");
		layoutsFolder2 = SPUtilityInternal.AppendQueryStringParameterToUrl(layoutsFolder2, "redirect_uri", SPHttpUtility.Base64UrlEncode(text2));
		layoutsFolder2 = SPUtilityInternal.AppendQueryStringParameterToUrl(layoutsFolder2, "RedirectUriFlags", 2);
		string text3 = SPUrlUtility.CombineUrl(hostWebFullUrl, SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		text3 = SPUrlUtility.CombineUrl(text3, "Authenticate.aspx");
		text3 = SPUtilityInternal.AppendQueryStringParameterToUrl(text3, "WebRelativeSource", "1");
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text3, "Source", layoutsFolder2);
	}

	private string BuildSilentSignInUrl(string hostWebFullUrl, string appWebFullUrl, string appWebProxyUrl)
	{
		string text = SPUrlUtility.CombineUrl(appWebFullUrl, SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		text = SPUrlUtility.CombineUrl(text, "SilentSignIn.aspx");
		text = SPUtilityInternal.AppendQueryStringParameterToUrl(text, "redirect_uri", appWebProxyUrl);
		string text2 = SPUrlUtility.CombineUrl(hostWebFullUrl, SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		text2 = SPUrlUtility.CombineUrl(text2, "SilentSignIn.aspx");
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text2, "redirect_uri", text);
	}

	private string BuildAuthenticateUrl(string hostWebFullUrl, string silentSignInUrl)
	{
		string text = SPUrlUtility.CombineUrl(hostWebFullUrl, SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
		text = SPUrlUtility.CombineUrl(text, "Authenticate.aspx");
		return SPUtilityInternal.AppendQueryStringParameterToUrl(text, "Source", silentSignInUrl);
	}

	private string BuildAppWebProxyUrl(string appWebFullUrl)
	{
		string value = SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.AppWebProxyUrl", (SPRequestParameterSource)0);
		if (string.IsNullOrEmpty(value))
		{
			ULS.SendTraceTag(3707085u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "Build appWebProxyUrl from current app web");
			value = SPUrlUtility.CombineUrl(appWebFullUrl, SPUtility.GetLayoutsFolder(((UnsecuredLayoutsPageBase)this).Web));
			value = SPUrlUtility.CombineUrl(value, "AppWebProxy.aspx");
			value = SPUtilityInternal.AppendQueryStringParameterToUrl(value, "SP.SilentSignInRedirected", "1");
		}
		else
		{
			ULS.SendTraceTag(3707086u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)100, "Use appWebFullUrl from query string {0}", new object[1] { value });
			value = SPUtilityInternal.AppendQueryStringParameterToUrl(value, "SP.SilentSignInRedirected", "1");
		}
		return SPUtilityInternal.AppendQueryParametersToUrl(value, (IEnumerable<string>)new string[3] { "SP.CloseWindow", "SP.ReturnUrl", "SP.ClientTag" }, ((Page)this).Request.QueryString);
	}

	protected override void OnInit(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		((Control)(object)this).Context.Items.Add(SPRequestModule.AllowFramingFlag, "1");
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		if (RedirectToSilentSignInPageIfAnonymousAppWebRequest())
		{
			ULS.SendTraceTag(6317851u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppWebProxy Redirect to SilentSignInPage for anonymous AppWeb request");
			return;
		}
		ULS.SendTraceTag(3707087u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppWebProxy - Ensure authentication and check rights");
		SPUtility.EnsureAuthentication();
		((LayoutsPageBase)this).CheckRights();
		string text = null;
		if (((UnsecuredLayoutsPageBase)this).Web.IsAppWeb)
		{
			text = ((UnsecuredLayoutsPageBase)this).Web.OAuthAppId;
		}
		List<string> list = new List<string>();
		SPAppPrincipalInfo val = null;
		if (!string.IsNullOrEmpty(text))
		{
			AppRegistration val2 = new AppRegistration(SPServiceContext.Current);
			val = val2.GetAppInfo(text, false);
			if (val != null)
			{
				list.AddRange(val.EndpointAuthorities);
			}
		}
		SPAppPrincipalInstallationMetadata appPrincipalInstallationMetadata = SPAppRequestContext.Current.GetAppPrincipalInstallationMetadata(SPServiceContext.Current);
		string text2 = null;
		if (appPrincipalInstallationMetadata != null)
		{
			text2 = appPrincipalInstallationMetadata.ProductId.ToString();
		}
		ULS.SendTraceTag(6317852u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppWebProxy - Incoming AppId='{0}', ProductId='{1}'", new object[2] { text, text2 });
		string text3 = string.Empty;
		for (int i = 0; i < list.Count; i++)
		{
			text3 = text3 + "'" + SPHttpUtility.EcmaScriptStringLiteralEncode(list[i]) + "'";
			if (i != list.Count - 1)
			{
				text3 += ",";
			}
		}
		string text4 = "false";
		string text5 = "{";
		text5 += "}";
		string format = "SP.RequestExecutorMessageProcessor.init({{ 'initErrorCode': {0}, 'initErrorMessage' : '{1}', 'trustedOriginAuthorities': [{2}], formDigestHandlingEnabled:true, 'requestHeaders': {3}, 'requireAccessToken': {4} }});";
		string text6 = "0";
		string text7 = string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			text6 = "SP.RequestExecutorErrors.noAppWeb";
			text7 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppWebProxy_NoAppWeb", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Url });
		}
		((Control)(object)this).Page.ClientScript.RegisterStartupScript(typeof(AppWebProxyPage), "RemoteUrl", string.Format(CultureInfo.InvariantCulture, format, text6, SPHttpUtility.EcmaScriptStringLiteralEncode(text7), text3, text5, text4), addScriptTags: true);
		if (SPRequestParameterUtility.GetValue<string>(((Page)this).Request, "SP.CloseWindow") == "true")
		{
			((Control)(object)this).Page.ClientScript.RegisterStartupScript(typeof(AppWebProxyPage), "CloseWindow", "window.setTimeout(\r\n                        function()\r\n                        {\r\n                            window.close();\r\n                        },\r\n                        0);", addScriptTags: true);
		}
		else if (!string.IsNullOrEmpty(ReturnUrl))
		{
			if (!Uri.TryCreate(ReturnUrl, UriKind.Absolute, out var result) || result == null)
			{
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "SP.ReturnUrl" }));
			}
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(2376604u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Current web {0} is not an app web", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Url });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppWebProxy_NoAppWeb", new object[1] { ((UnsecuredLayoutsPageBase)this).Web.Url }));
			}
			if (val == null)
			{
				ULS.SendTraceTag(2376605u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "Cannot find app for {0}", new object[1] { text });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppNotExists", new object[1] { text }));
			}
			if (!val.IsAllowedRedirectUri(result))
			{
				ULS.SendTraceTag(2376606u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)20, "The redirect url {0} is not allowed for app {1}", new object[2] { result.OriginalString, text });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "InvalidQueryString", new object[1] { "SP.ReturnUrl" }));
			}
			ULS.SendTraceTag(6317853u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_AppAuth, (ULSTraceLevel)50, "AppWebProxy - Redirecting to '{0}'", new object[1] { result.OriginalString });
			SPUtility.Redirect(result.OriginalString, (SPRedirectFlags)1, ((Control)(object)this).Context);
		}
	}

	protected override void TryToRedirectMobileAccess()
	{
	}
}
