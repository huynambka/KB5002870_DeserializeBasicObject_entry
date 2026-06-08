using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020026C8 RID: 9928
	internal static class HttpHeaderOverrideHelper
	{
		// Token: 0x06017EEB RID: 98027 RVA: 0x0090D468 File Offset: 0x0090B668
		public static string GetOverrideMappingKey(string headerKey)
		{
			string text = headerKey.ToUpperInvariant();
			if (!HttpHeaderOverrideHelper.OverrideMappings.ContainsKey(text))
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06017EEC RID: 98028 RVA: 0x0090D48C File Offset: 0x0090B68C
		public static void ClearAllOverrideHeaders()
		{
			foreach (string text in HttpHeaderOverrideHelper.OverrideMappings.Keys)
			{
				HttpHeaderOverrideHelper.ClearHeader(text);
			}
		}

		// Token: 0x06017EED RID: 98029 RVA: 0x0090D4E4 File Offset: 0x0090B6E4
		public static void ClearAllOverrideHeaders(HttpRequest request)
		{
			foreach (string text in HttpHeaderOverrideHelper.OverrideMappings.Keys)
			{
				HttpHeaderOverrideHelper.ClearHeader(request, text);
			}
		}

		// Token: 0x06017EEE RID: 98030 RVA: 0x0090D53C File Offset: 0x0090B73C
		public static bool IsHeaderCleared(string headerKey)
		{
			HttpHeaderOverrideHelper.ValidateContext();
			return HttpHeaderOverrideHelper.IsHeaderCleared(HttpContext.Current.Request, headerKey);
		}

		// Token: 0x06017EEF RID: 98031 RVA: 0x0090D554 File Offset: 0x0090B754
		public static bool IsHeaderCleared(HttpRequest request, string headerKey)
		{
			if (request == null)
			{
				throw new InvalidOperationException("HttpRequest is null");
			}
			bool flag = false;
			string overrideMappingKey = HttpHeaderOverrideHelper.GetOverrideMappingKey(headerKey);
			if (overrideMappingKey != null)
			{
				flag = !string.IsNullOrEmpty(request.ServerVariables[HttpHeaderOverrideHelper.OverrideMappings[overrideMappingKey][0]]);
			}
			return flag;
		}

		// Token: 0x06017EF0 RID: 98032 RVA: 0x0090D59D File Offset: 0x0090B79D
		public static IEnumerable<string> GetAddedHeaders(string headerKey)
		{
			HttpHeaderOverrideHelper.ValidateContext();
			return HttpHeaderOverrideHelper.GetAddedHeaders(HttpContext.Current.Request, headerKey);
		}

		// Token: 0x06017EF1 RID: 98033 RVA: 0x0090D5B4 File Offset: 0x0090B7B4
		public static IEnumerable<string> GetAddedHeaders(HttpRequest request, string headerKey)
		{
			if (request == null)
			{
				throw new InvalidOperationException("HttpRequest is null");
			}
			IEnumerable<string> enumerable = null;
			string overrideMappingKey = HttpHeaderOverrideHelper.GetOverrideMappingKey(headerKey);
			if (overrideMappingKey != null)
			{
				enumerable = HttpHeaderOverrideHelper.GetOverrideValues(request, overrideMappingKey);
			}
			return enumerable;
		}

		// Token: 0x06017EF2 RID: 98034 RVA: 0x0090D5E4 File Offset: 0x0090B7E4
		public static void ClearHeader(string headerKey)
		{
			HttpHeaderOverrideHelper.ValidateContext();
			HttpHeaderOverrideHelper.ClearHeader(HttpContext.Current.Request, headerKey);
		}

		// Token: 0x06017EF3 RID: 98035 RVA: 0x0090D5FC File Offset: 0x0090B7FC
		public static void ClearHeader(HttpRequest request, string headerKey)
		{
			if (request == null)
			{
				throw new InvalidOperationException("HttpRequest is null");
			}
			string overrideMappingKey = HttpHeaderOverrideHelper.GetOverrideMappingKey(headerKey);
			if (overrideMappingKey != null)
			{
				request.ServerVariables[HttpHeaderOverrideHelper.OverrideMappings[overrideMappingKey][0]] = "cleared";
			}
		}

		// Token: 0x06017EF4 RID: 98036 RVA: 0x0090D63E File Offset: 0x0090B83E
		public static void AddHeaderValue(string headerKey, string value)
		{
			HttpHeaderOverrideHelper.ValidateContext();
			HttpHeaderOverrideHelper.AddHeaderValue(HttpContext.Current.Request, headerKey, value);
		}

		// Token: 0x06017EF5 RID: 98037 RVA: 0x0090D658 File Offset: 0x0090B858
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
			string overrideMappingKey = HttpHeaderOverrideHelper.GetOverrideMappingKey(headerKey);
			if (overrideMappingKey != null)
			{
				List<string> overrideValues = HttpHeaderOverrideHelper.GetOverrideValues(request, overrideMappingKey);
				string addedVariableName = HttpHeaderOverrideHelper.GetAddedVariableName(overrideMappingKey, overrideValues.Count);
				request.ServerVariables[addedVariableName] = value;
			}
		}

		// Token: 0x06017EF6 RID: 98038 RVA: 0x0090D6AD File Offset: 0x0090B8AD
		public static bool IsWWWAuthenticateHeaderCleared()
		{
			return HttpHeaderOverrideHelper.IsHeaderCleared("WWW-AUTHENTICATE");
		}

		// Token: 0x06017EF7 RID: 98039 RVA: 0x0090D6B9 File Offset: 0x0090B8B9
		public static bool IsWWWAuthenticateHeaderCleared(HttpRequest request)
		{
			return HttpHeaderOverrideHelper.IsHeaderCleared(request, "WWW-AUTHENTICATE");
		}

		// Token: 0x06017EF8 RID: 98040 RVA: 0x0090D6C6 File Offset: 0x0090B8C6
		public static IEnumerable<string> GetWWWAuthenticateAddedHeaders()
		{
			return HttpHeaderOverrideHelper.GetAddedHeaders("WWW-AUTHENTICATE");
		}

		// Token: 0x06017EF9 RID: 98041 RVA: 0x0090D6D2 File Offset: 0x0090B8D2
		public static IEnumerable<string> GetWWWAuthenticateAddedHeaders(HttpRequest request)
		{
			return HttpHeaderOverrideHelper.GetAddedHeaders(request, "WWW-AUTHENTICATE");
		}

		// Token: 0x06017EFA RID: 98042 RVA: 0x0090D6DF File Offset: 0x0090B8DF
		public static void ClearWWWAuthenticateHeader()
		{
			HttpHeaderOverrideHelper.ClearHeader("WWW-AUTHENTICATE");
		}

		// Token: 0x06017EFB RID: 98043 RVA: 0x0090D6EB File Offset: 0x0090B8EB
		public static void ClearWWWAuthenticateHeader(HttpRequest request)
		{
			HttpHeaderOverrideHelper.ClearHeader(request, "WWW-AUTHENTICATE");
		}

		// Token: 0x06017EFC RID: 98044 RVA: 0x0090D6F8 File Offset: 0x0090B8F8
		public static void AddWWWAuthenticateHeader(string value)
		{
			HttpHeaderOverrideHelper.AddHeaderValue("WWW-AUTHENTICATE", value);
		}

		// Token: 0x06017EFD RID: 98045 RVA: 0x0090D705 File Offset: 0x0090B905
		public static void AddWWWAuthenticateHeader(HttpRequest request, string value)
		{
			HttpHeaderOverrideHelper.AddHeaderValue(request, "WWW-AUTHENTICATE", value);
		}

		// Token: 0x06017EFE RID: 98046 RVA: 0x0090D714 File Offset: 0x0090B914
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
				string addedVariableName = HttpHeaderOverrideHelper.GetAddedVariableName(overrideHeaderKey, num);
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

		// Token: 0x06017EFF RID: 98047 RVA: 0x0090D774 File Offset: 0x0090B974
		private static string GetAddedVariableName(string overrideHeaderKey, int index)
		{
			string text = null;
			if (HttpHeaderOverrideHelper.OverrideMappings.ContainsKey(overrideHeaderKey))
			{
				return HttpHeaderOverrideHelper.OverrideMappings[overrideHeaderKey][1] + index.ToString(CultureInfo.InvariantCulture);
			}
			return text;
		}

		// Token: 0x06017F00 RID: 98048 RVA: 0x0090D7B0 File Offset: 0x0090B9B0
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

		// Token: 0x0400F35F RID: 62303
		internal const string c_WWWAuthenticate = "WWW-AUTHENTICATE";

		// Token: 0x0400F360 RID: 62304
		internal const string c_XContentTypeOptions = "X-CONTENT-TYPE-OPTIONS";

		// Token: 0x0400F361 RID: 62305
		internal const string c_XMSInvokeApp = "X-MS-INVOKEAPP";

		// Token: 0x0400F362 RID: 62306
		internal const string c_MicrosoftSharePointTeamServices = "MICROSOFTSHAREPOINTTEAMSERVICES";

		// Token: 0x0400F363 RID: 62307
		internal const string c_XFormsBasedAuthRequired = "X-FORMS_BASED_AUTH_REQUIRED";

		// Token: 0x0400F364 RID: 62308
		internal const string c_XFormsBasedAuthReturnUrl = "X-FORMS_BASED_AUTH_RETURN_URL";

		// Token: 0x0400F365 RID: 62309
		internal const string c_Server = "SERVER";

		// Token: 0x0400F366 RID: 62310
		internal static Dictionary<string, string[]> OverrideMappings = new Dictionary<string, string[]>
		{
			{
				"WWW-AUTHENTICATE",
				new string[] { "SPWWWAuthenticateClear", "SPWWWAuthenticateAdded" }
			},
			{
				"X-CONTENT-TYPE-OPTIONS",
				new string[] { "SPXContentTypeOptionsClear", "SPXContentTypeOptionsAdded" }
			},
			{
				"X-MS-INVOKEAPP",
				new string[] { "SPXMSInvokeAppClear", "SPXMSInvokeAppAdded" }
			},
			{
				"MICROSOFTSHAREPOINTTEAMSERVICES",
				new string[] { "SPMicrosoftSharePointTeamServicesClear", "SPMicrosoftSharePointTeamServicesAdded" }
			},
			{
				"X-FORMS_BASED_AUTH_REQUIRED",
				new string[] { "SPXFormsBasedAuthRequiredClear", "SPXFormsBasedAuthRequiredAdded" }
			},
			{
				"X-FORMS_BASED_AUTH_RETURN_URL",
				new string[] { "SPXFormsBasedAuthReturnUrlClear", "SPXFormsBasedAuthReturnUrlAdded" }
			},
			{
				"SERVER",
				new string[] { "SPServerClear", "SPServerAdded" }
			}
		};
	}
}
