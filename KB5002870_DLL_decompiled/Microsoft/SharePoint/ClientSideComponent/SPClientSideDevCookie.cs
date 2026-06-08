using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent;

public class SPClientSideDevCookie : IClientSideDevCookie
{
	private const string CookieNameReset = "reset";

	internal const string CookieNameSelect = "select";

	internal const string CookieNameExpand = "expand";

	internal const string CookieNameBuildId = "buildId";

	internal const string CookieNameComponentIds = "componentIds";

	internal const string CookieNameModuleLoader = "moduleLoader";

	internal const string CookieNameMarket = "market";

	internal const string CookieNameNoRedirect = "noredir";

	internal const string CookieNameDebug = "debug";

	internal const string CookieNameDebugManifestsFile = "debugManifestsFile";

	private NameValueCollection devCookiePairs;

	internal static readonly string ClientSideFrameworkDevCookieName = "SPClientSideFrameworkDevCookie-9076A2B0-2161-43C6-8BEA-9FECB7EA459B";

	private static readonly string[] QueryParams = new string[9] { "noredir", "market", "moduleloader", "componentIds", "buildId", "expand", "select", "debug", "debugManifestsFile" };

	private static readonly Guid DevCookieGateKeepingKillSwitch = new Guid("5B523FBA-93A0-4071-8633-232699B9A972");

	public bool IsEmpty
	{
		get
		{
			if (devCookiePairs != null)
			{
				return devCookiePairs.Count == 0;
			}
			return true;
		}
	}

	public string BuildId
	{
		get
		{
			string result = string.Empty;
			if (devCookiePairs != null)
			{
				result = devCookiePairs["buildId"];
			}
			return result;
		}
	}

	public IEnumerable<string> ComponentIds
	{
		get
		{
			string text = string.Empty;
			if (devCookiePairs != null)
			{
				text = devCookiePairs["componentIds"];
			}
			if (string.IsNullOrWhiteSpace(text))
			{
				return null;
			}
			return text.Split(',');
		}
	}

	public string ModuleLoaderPath
	{
		get
		{
			string result = string.Empty;
			if (devCookiePairs != null)
			{
				result = devCookiePairs["moduleLoader"];
			}
			return result;
		}
	}

	public string ListItemSerializationOption
	{
		get
		{
			string text = string.Empty;
			if (devCookiePairs != null)
			{
				string text2 = devCookiePairs["select"];
				string text3 = devCookiePairs["expand"];
				if ((SPKillSwitch.IsActivated(DevCookieGateKeepingKillSwitch, "02/15/2017", "DevCookieGateKeepingKillSwitch") && SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled()) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatListItemSerializationOption))
				{
					if (!string.IsNullOrEmpty(text2))
					{
						text = text + "$select=" + text2;
					}
					if (!string.IsNullOrEmpty(text3))
					{
						string text4 = "$expand=" + text3;
						text += (string.IsNullOrEmpty(text) ? text4 : ("&" + text4));
					}
				}
			}
			return text;
		}
	}

	public bool NoRedirectOnJSError
	{
		get
		{
			string text = null;
			if (devCookiePairs != null)
			{
				text = devCookiePairs["noredir"];
			}
			return text?.Equals("true") ?? false;
		}
	}

	public bool UseDebugScripts
	{
		get
		{
			string text = null;
			if (devCookiePairs != null)
			{
				text = devCookiePairs["debug"];
			}
			if (!SPKillSwitch.IsActivated(new Guid("{CF88EFD4-C7B7-4914-AA7B-B8BE3CF6DB2C}"), "2017/06/27", "Debug manifest file enables debug scripts"))
			{
				bool flag = text?.Equals("true") ?? false;
				flag |= !string.IsNullOrEmpty(DebugManifestsFile);
				return flag & (text == null || !text.Equals("false"));
			}
			return text?.Equals("true") ?? false;
		}
	}

	public string DebugManifestsFile
	{
		get
		{
			string result = string.Empty;
			if (devCookiePairs != null)
			{
				result = devCookiePairs["debugManifestsFile"];
			}
			return result;
		}
	}

	public CultureInfo CurrentCulture
	{
		get
		{
			CultureInfo result = null;
			if (devCookiePairs != null)
			{
				result = GetCurrentCultureInfo(devCookiePairs["market"]);
			}
			return result;
		}
	}

	public SPClientSideDevCookie()
	{
		Initialize();
	}

	private void Initialize()
	{
		if ((SPKillSwitch.IsActivated(DevCookieGateKeepingKillSwitch, "02/15/2017", "DevCookieGateKeepingKillSwitch") && SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled()) || SPClientSideFrameworkFlights.IsDebuggingEnabled())
		{
			HttpContext current = HttpContext.Current;
			ExpireOrExtractDevCookies(current);
			NameValueCollection nameValueCollection = ProcessQueryParams(current);
			if (nameValueCollection.Count > 0)
			{
				UpdateCachedPairsAndResponseCookie(current, nameValueCollection);
			}
		}
	}

	private void ExpireOrExtractDevCookies(HttpContext currentHttpContext)
	{
		if (SPRequestParameterUtility.GetValue<bool>(currentHttpContext.Request, "reset", SPRequestParameterSource.QueryStringValues))
		{
			HttpCookie httpCookie = currentHttpContext.Request.Cookies[ClientSideFrameworkDevCookieName];
			if (httpCookie != null)
			{
				httpCookie.Expires = DateTime.Now.AddDays(-1.0);
				if (!SPFarm.CheckFlag((ServerDebugFlags)114))
				{
					Uri contextUri = SPAlternateUrl.ContextUri;
					if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
					{
						httpCookie.Secure = true;
					}
				}
				currentHttpContext.Response.Cookies.Add(httpCookie);
			}
			devCookiePairs = null;
		}
		else
		{
			devCookiePairs = currentHttpContext.Request.Cookies[ClientSideFrameworkDevCookieName]?.Values;
		}
	}

	private NameValueCollection ProcessQueryParams(HttpContext currentHttpContext)
	{
		NameValueCollection nameValueCollection = new NameValueCollection();
		string[] queryParams = QueryParams;
		foreach (string name in queryParams)
		{
			string value = SPRequestParameterUtility.GetValue<string>(currentHttpContext.Request, name, SPRequestParameterSource.QueryStringValues);
			if (!string.IsNullOrWhiteSpace(value))
			{
				nameValueCollection.Add(name, value);
			}
		}
		return nameValueCollection;
	}

	private void UpdateCachedPairsAndResponseCookie(HttpContext currentHttpContext, NameValueCollection tempDevCookiePairs)
	{
		HttpCookie httpCookie = currentHttpContext.Request.Cookies[ClientSideFrameworkDevCookieName];
		if (httpCookie == null)
		{
			httpCookie = new HttpCookie(ClientSideFrameworkDevCookieName);
		}
		string[] allKeys = tempDevCookiePairs.AllKeys;
		foreach (string name in allKeys)
		{
			if (httpCookie.Values.Get(name) != null)
			{
				httpCookie.Values.Remove(name);
			}
			httpCookie.Values.Add(name, tempDevCookiePairs.Get(name));
		}
		devCookiePairs = httpCookie.Values;
		httpCookie.Expires = DateTime.Now.AddDays(1.0);
		if (!SPFarm.CheckFlag((ServerDebugFlags)114))
		{
			Uri contextUri = SPAlternateUrl.ContextUri;
			if (contextUri != null && string.Equals(Uri.UriSchemeHttps, contextUri.Scheme, StringComparison.OrdinalIgnoreCase))
			{
				httpCookie.Secure = true;
			}
			httpCookie.HttpOnly = true;
		}
		currentHttpContext.Response.Cookies.Add(httpCookie);
	}

	internal static CultureInfo GetCurrentCultureInfo(string marketOverride)
	{
		CultureInfo cultureInfo = null;
		if (!string.IsNullOrEmpty(marketOverride))
		{
			try
			{
				cultureInfo = new CultureInfo(marketOverride);
			}
			catch (CultureNotFoundException)
			{
				cultureInfo = CultureInfo.CurrentUICulture;
				ULS.SendTraceTag(21780420u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Could not find the override culture for '{0}'. Using current UI culture '{1}'.", marketOverride, cultureInfo.Name);
			}
		}
		else
		{
			cultureInfo = CultureInfo.CurrentUICulture;
		}
		return cultureInfo;
	}
}
