using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web;
using Microsoft.BusinessData;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData;

internal static class ODataHybridHeaderProcessor
{
	private static List<string> mandatoryRequestHeaders = new List<string> { "BCSOData-Url", "BCSOData-AuthenticationMode", "BCSOData-HttpMethod", "BCSOData-SsoApplicationId", "BCSOData-SsoProviderImplementation" };

	private static List<string> allowedResponseHeaders = new List<string> { "Content-Type", "DataServiceVersion", "MaxDataServiceVersion", "ETag", "Content-Encoding" };

	public static void ValidateODataHeaders(NameValueCollection headers)
	{
		List<string> source = new List<string>(headers.AllKeys);
		foreach (string mandatoryRequestHeader in mandatoryRequestHeaders)
		{
			if (!source.Contains(mandatoryRequestHeader, StringComparer.OrdinalIgnoreCase))
			{
				string text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_MissingHeaders");
				ULS.SendTraceTag(1337050u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text, mandatoryRequestHeader);
				throw new ODataHybridException(text);
			}
		}
	}

	public static void SetODataResponseHeaders(WebHeaderCollection webHeaderCollection)
	{
		HttpResponse response = HttpContext.Current.Response;
		List<string> source = new List<string>(webHeaderCollection.AllKeys);
		foreach (string allowedResponseHeader in allowedResponseHeaders)
		{
			if (source.Contains(allowedResponseHeader, StringComparer.OrdinalIgnoreCase))
			{
				string name = "BCSOData-" + allowedResponseHeader;
				response.Headers.Add(name, webHeaderCollection[allowedResponseHeader]);
			}
		}
	}

	public static IDictionary<string, string> GetODataResponseHeaders(NameValueCollection responseHeaders)
	{
		return GetODataHeaders(responseHeaders, "BCSOData-", (string val) => true);
	}

	public static IDictionary<string, string> FillODataRequestHeaders(string odataUrl, string httpMethod, string mimeType, string authenticationMode, string ssoApplicationId, string ssoProviderImplId, IDictionary<string, string> inputHeaders)
	{
		IDictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary["BCSOData-Url"] = odataUrl;
		dictionary["BCSOData-HttpMethod"] = httpMethod;
		dictionary["BCSOData-AuthenticationMode"] = authenticationMode;
		dictionary["BCSOData-SsoApplicationId"] = ssoApplicationId;
		dictionary["BCSOData-SsoProviderImplementation"] = ssoProviderImplId;
		dictionary["BCSOData-Accept"] = mimeType;
		dictionary["BCSOData-Content-Type"] = mimeType;
		if (inputHeaders != null)
		{
			foreach (string key in inputHeaders.Keys)
			{
				string value = inputHeaders[key];
				dictionary["BCSOData-" + key] = value;
			}
		}
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		if (currentCulture != null)
		{
			dictionary["BCSOData-CultureInfo"] = currentCulture.Name;
		}
		return dictionary;
	}

	public static IDictionary<string, string> GetODataExtensionProperties(NameValueCollection requestHeaders, string headerFilterPattern)
	{
		return GetODataHeaders(requestHeaders, headerFilterPattern, (string val) => true);
	}

	public static IDictionary<string, string> GetODataRequestHeaders(NameValueCollection requestHeaders)
	{
		return GetODataHeaders(requestHeaders, "BCSOData-", (string val) => !mandatoryRequestHeaders.Contains(val, StringComparer.OrdinalIgnoreCase));
	}

	public static void GetODataServiceInfo(NameValueCollection requestHeaders, out string odataUrl, out string httpMethod, out ODataAuthenticationMode authMode, out string ssoApplId, out string ssoProviderImplId)
	{
		odataUrl = requestHeaders["BCSOData-Url"];
		httpMethod = requestHeaders["BCSOData-HttpMethod"];
		ODataAuthenticationMode result = ODataAuthenticationMode.PassThrough;
		if (!Enum.TryParse<ODataAuthenticationMode>(requestHeaders["BCSOData-AuthenticationMode"], ignoreCase: true, out result))
		{
			string text = Resources.ResourceManager.GetString("ApplicationRegistry_ODataHybridService_IncorrectAuthMode");
			ULS.SendTraceTag(1337051u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.High, text, requestHeaders["BCSOData-AuthenticationMode"]);
			throw new ODataHybridException(text);
		}
		authMode = result;
		ssoApplId = requestHeaders["BCSOData-SsoApplicationId"];
		ssoProviderImplId = requestHeaders["BCSOData-SsoProviderImplementation"];
	}

	public static string GetODataHeaderValue(NameValueCollection headers, string headerName)
	{
		string text = "BCSOData-" + headerName;
		string result = string.Empty;
		List<string> source = new List<string>(headers.AllKeys);
		if (source.Contains(text, StringComparer.OrdinalIgnoreCase))
		{
			result = headers[text];
		}
		return result;
	}

	public static void SetErrorCodeHeader(NameValueCollection headers, string errorCode)
	{
		headers["BCSOData-HttpStatusCode"] = errorCode;
	}

	public static void SetCredentialsManagementUri(NameValueCollection headers, string credentialsUri)
	{
		headers["BCSOData-CredentialsManagementUri"] = credentialsUri;
	}

	private static IDictionary<string, string> GetODataHeaders(NameValueCollection headers, string headerFilterPattern, Func<string, bool> filterHeaderDelegate)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<string> list = new List<string>(headers.AllKeys);
		int length = headerFilterPattern.Length;
		foreach (string item in list)
		{
			if (filterHeaderDelegate(item) && item.StartsWith(headerFilterPattern, StringComparison.OrdinalIgnoreCase))
			{
				string key = item.Substring(length);
				dictionary.Add(key, headers[item]);
			}
		}
		return dictionary;
	}
}
