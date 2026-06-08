using System.Collections.Generic;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

public static class SPCustomRedirect
{
	private const string strCustomRedirect = "CustomRedirect";

	private const string strCustomRedirectHandlersKey = "CustomRedirectHandlers";

	public static void RegisterRedirectHandler(string key, ISPCustomRedirectHandler handler)
	{
		Dictionary<string, ISPCustomRedirectHandler> redirectHandlerDictionary = GetRedirectHandlerDictionary();
		redirectHandlerDictionary.Add(key, handler);
	}

	internal static string GetRedirectUrlFromCustomRedirectHandler(HttpRequest request)
	{
		string result = null;
		string value = SPRequestParameterUtility.GetValue<string>(request, "CustomRedirect");
		if (!string.IsNullOrEmpty(value))
		{
			result = GetUrlFromCustomRedirect(value);
		}
		return result;
	}

	private static Dictionary<string, ISPCustomRedirectHandler> GetRedirectHandlerDictionary()
	{
		if (!HttpContext.Current.Items.Contains("CustomRedirectHandlers"))
		{
			HttpContext.Current.Items.Add("CustomRedirectHandlers", new Dictionary<string, ISPCustomRedirectHandler>());
		}
		return (Dictionary<string, ISPCustomRedirectHandler>)HttpContext.Current.Items["CustomRedirectHandlers"];
	}

	private static string GetUrlFromCustomRedirect(string key)
	{
		ULS.SendTraceTag(2488264u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "Trying to use URL redirect handler: '{0}'", key);
		Dictionary<string, ISPCustomRedirectHandler> redirectHandlerDictionary = GetRedirectHandlerDictionary();
		string result = null;
		if (redirectHandlerDictionary != null && redirectHandlerDictionary.ContainsKey(key))
		{
			ISPCustomRedirectHandler iSPCustomRedirectHandler = redirectHandlerDictionary[key];
			ULS.SendTraceTag(2488265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.VerboseEx, "GetUrlFromCustomRedirect - URL redirect handler found for key: '{0}'", key);
			result = iSPCustomRedirectHandler.GetRedirectUrl(key);
		}
		return result;
	}
}
