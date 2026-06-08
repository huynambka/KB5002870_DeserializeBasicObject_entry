using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;

namespace Microsoft.SharePoint.Utilities;

internal static class HttpHeaderOverrideHelper
{
	internal const string c_WWWAuthenticate = "WWW-AUTHENTICATE";

	internal const string c_XContentTypeOptions = "X-CONTENT-TYPE-OPTIONS";

	internal const string c_XMSInvokeApp = "X-MS-INVOKEAPP";

	internal const string c_MicrosoftSharePointTeamServices = "MICROSOFTSHAREPOINTTEAMSERVICES";

	internal const string c_XFormsBasedAuthRequired = "X-FORMS_BASED_AUTH_REQUIRED";

	internal const string c_XFormsBasedAuthReturnUrl = "X-FORMS_BASED_AUTH_RETURN_URL";

	internal const string c_Server = "SERVER";

	internal static Dictionary<string, string[]> OverrideMappings = new Dictionary<string, string[]>
	{
		{
			"WWW-AUTHENTICATE",
			new string[2] { "SPWWWAuthenticateClear", "SPWWWAuthenticateAdded" }
		},
		{
			"X-CONTENT-TYPE-OPTIONS",
			new string[2] { "SPXContentTypeOptionsClear", "SPXContentTypeOptionsAdded" }
		},
		{
			"X-MS-INVOKEAPP",
			new string[2] { "SPXMSInvokeAppClear", "SPXMSInvokeAppAdded" }
		},
		{
			"MICROSOFTSHAREPOINTTEAMSERVICES",
			new string[2] { "SPMicrosoftSharePointTeamServicesClear", "SPMicrosoftSharePointTeamServicesAdded" }
		},
		{
			"X-FORMS_BASED_AUTH_REQUIRED",
			new string[2] { "SPXFormsBasedAuthRequiredClear", "SPXFormsBasedAuthRequiredAdded" }
		},
		{
			"X-FORMS_BASED_AUTH_RETURN_URL",
			new string[2] { "SPXFormsBasedAuthReturnUrlClear", "SPXFormsBasedAuthReturnUrlAdded" }
		},
		{
			"SERVER",
			new string[2] { "SPServerClear", "SPServerAdded" }
		}
	};

	public static string GetOverrideMappingKey(string headerKey)
	{
		string text = headerKey.ToUpperInvariant();
		if (!OverrideMappings.ContainsKey(text))
		{
			text = null;
		}
		return text;
	}

	public static void ClearAllOverrideHeaders()
	{
		foreach (string key in OverrideMappings.Keys)
		{
			ClearHeader(key);
		}
	}

	public static void ClearAllOverrideHeaders(HttpRequest request)
	{
		foreach (string key in OverrideMappings.Keys)
		{
			ClearHeader(request, key);
		}
	}

	public static bool IsHeaderCleared(string headerKey)
	{
		ValidateContext();
		return IsHeaderCleared(HttpContext.Current.Request, headerKey);
	}

	public static bool IsHeaderCleared(HttpRequest request, string headerKey)
	{
		if (request == null)
		{
			throw new InvalidOperationException("HttpRequest is null");
		}
		bool result = false;
		string overrideMappingKey = GetOverrideMappingKey(headerKey);
		if (overrideMappingKey != null)
		{
			result = !string.IsNullOrEmpty(request.ServerVariables[OverrideMappings[overrideMappingKey][0]]);
		}
		return result;
	}

	public static IEnumerable<string> GetAddedHeaders(string headerKey)
	{
		ValidateContext();
		return GetAddedHeaders(HttpContext.Current.Request, headerKey);
	}

	public static IEnumerable<string> GetAddedHeaders(HttpRequest request, string headerKey)
	{
		if (request == null)
		{
			throw new InvalidOperationException("HttpRequest is null");
		}
		IEnumerable<string> result = null;
		string overrideMappingKey = GetOverrideMappingKey(headerKey);
		if (overrideMappingKey != null)
		{
			result = GetOverrideValues(request, overrideMappingKey);
		}
		return result;
	}

	public static void ClearHeader(string headerKey)
	{
		ValidateContext();
		ClearHeader(HttpContext.Current.Request, headerKey);
	}

	public static void ClearHeader(HttpRequest request, string headerKey)
	{
		if (request == null)
		{
			throw new InvalidOperationException("HttpRequest is null");
		}
		string overrideMappingKey = GetOverrideMappingKey(headerKey);
		if (overrideMappingKey != null)
		{
			request.ServerVariables[OverrideMappings[overrideMappingKey][0]] = "cleared";
		}
	}

	public static void AddHeaderValue(string headerKey, string value)
	{
		ValidateContext();
		AddHeaderValue(HttpContext.Current.Request, headerKey, value);
	}

	public static void AddHeaderValue(HttpRequest request, string headerKey, string value)
	{
		if (request == null)
		{
			throw new InvalidOperationException("HttpRequest is null");
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		string overrideMappingKey = GetOverrideMappingKey(headerKey);
		if (overrideMappingKey != null)
		{
			List<string> overrideValues = GetOverrideValues(request, overrideMappingKey);
			string addedVariableName = GetAddedVariableName(overrideMappingKey, overrideValues.Count);
			request.ServerVariables[addedVariableName] = value;
		}
	}

	public static bool IsWWWAuthenticateHeaderCleared()
	{
		return IsHeaderCleared("WWW-AUTHENTICATE");
	}

	public static bool IsWWWAuthenticateHeaderCleared(HttpRequest request)
	{
		return IsHeaderCleared(request, "WWW-AUTHENTICATE");
	}

	public static IEnumerable<string> GetWWWAuthenticateAddedHeaders()
	{
		return GetAddedHeaders("WWW-AUTHENTICATE");
	}

	public static IEnumerable<string> GetWWWAuthenticateAddedHeaders(HttpRequest request)
	{
		return GetAddedHeaders(request, "WWW-AUTHENTICATE");
	}

	public static void ClearWWWAuthenticateHeader()
	{
		ClearHeader("WWW-AUTHENTICATE");
	}

	public static void ClearWWWAuthenticateHeader(HttpRequest request)
	{
		ClearHeader(request, "WWW-AUTHENTICATE");
	}

	public static void AddWWWAuthenticateHeader(string value)
	{
		AddHeaderValue("WWW-AUTHENTICATE", value);
	}

	public static void AddWWWAuthenticateHeader(HttpRequest request, string value)
	{
		AddHeaderValue(request, "WWW-AUTHENTICATE", value);
	}

	private static List<string> GetOverrideValues(HttpRequest request, string overrideHeaderKey)
	{
		if (request == null)
		{
			throw new InvalidOperationException("HttpRequest is null");
		}
		List<string> list = new List<string>();
		int num = 0;
		bool flag = true;
		while (flag)
		{
			string addedVariableName = GetAddedVariableName(overrideHeaderKey, num);
			if (addedVariableName != null)
			{
				string text = request.ServerVariables[addedVariableName];
				if (!string.IsNullOrEmpty(text))
				{
					num++;
					list.Add(text);
				}
				else
				{
					flag = false;
				}
			}
		}
		return list;
	}

	private static string GetAddedVariableName(string overrideHeaderKey, int index)
	{
		string result = null;
		if (OverrideMappings.ContainsKey(overrideHeaderKey))
		{
			return OverrideMappings[overrideHeaderKey][1] + index.ToString(CultureInfo.InvariantCulture);
		}
		return result;
	}

	private static void ValidateContext()
	{
		if (HttpContext.Current == null)
		{
			throw new InvalidOperationException("HttpContext is null");
		}
		if (HttpContext.Current.Request == null)
		{
			throw new InvalidOperationException("HttpRequest is null");
		}
	}
}
