using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.Configuration;
using System.Web.Security;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ApplicationRuntime;

internal class SPHeaderManager
{
	private const int c_MaxRoleSize = 65535;

	private const string LogOnEntityRead = "SPModuleLogOnEntityRead";

	private const string RecordEntity = "SPModuleRecordEntity";

	private const string SimulateEmptyEntity = "SPModuleSimulateEmptyEntity";

	private const int MaxContentLengthToRecord = 1048576;

	private const string PlaybackEntity = "SPModulePlaybackEntity";

	private static object s_lock = new object();

	private static string s_hash = string.Empty;

	private static string s_MembershipUserKeyHeader = string.Empty;

	private static string s_AuthModeHeader = string.Empty;

	private static string s_AuthProviderHeader = string.Empty;

	private static string s_RoleCountHeader = string.Empty;

	private static string s_RolesHeader = string.Empty;

	private static string s_AppPrincipalNameHeader = string.Empty;

	private static string s_AppPrincipalPermsHeader = string.Empty;

	private static string s_IsHostHeaderAppPrincipalHeader = string.Empty;

	private static string s_AppDomainIdHeader = string.Empty;

	private static string s_ContentLengthHeader = string.Empty;

	private static string s_Cookies = string.Empty;

	private static string s_ClaimsUserEmailHeader = string.Empty;

	private static string s_PolicyBehaviorsHeader = string.Empty;

	private static string s_SessionAttributesHeader = string.Empty;

	private static string s_SharingLinkSessionIdHeader = string.Empty;

	private string Hash
	{
		get
		{
			if (string.IsNullOrEmpty(s_hash))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_hash))
					{
						ULS.SendTraceTag(946109047u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHeaderManager:GetHash started");
						using (SPRequest sPRequest = SPFarm.RequestNoAuth)
						{
							s_hash = sPRequest.GetHash();
						}
						ULS.SendTraceTag(946109048u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHeaderManager:GetHash finished");
					}
				}
			}
			return s_hash;
		}
	}

	private string MembershipUserKeyHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_MembershipUserKeyHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_MembershipUserKeyHeader))
					{
						s_MembershipUserKeyHeader = "MEMBERSHIPUSERKEY_" + Hash;
					}
				}
			}
			return s_MembershipUserKeyHeader;
		}
	}

	private string AuthModeHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_AuthModeHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_AuthModeHeader))
					{
						s_AuthModeHeader = "SPAUTHMODE_" + Hash;
					}
				}
			}
			return s_AuthModeHeader;
		}
	}

	private string AuthProviderHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_AuthProviderHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_AuthProviderHeader))
					{
						s_AuthProviderHeader = "SPAUTHPROVIDER_" + Hash;
					}
				}
			}
			return s_AuthProviderHeader;
		}
	}

	private string RoleCountHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_RoleCountHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_RoleCountHeader))
					{
						s_RoleCountHeader = "SPROLE_COUNT_" + Hash;
					}
				}
			}
			return s_RoleCountHeader;
		}
	}

	private string RolesHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_RolesHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_RolesHeader))
					{
						s_RolesHeader = "SPROLES_" + Hash;
					}
				}
			}
			return s_RolesHeader;
		}
	}

	private string AppPrincipalNameHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_AppPrincipalNameHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_AppPrincipalNameHeader))
					{
						s_AppPrincipalNameHeader = "SPAPPPRINCIPALNAME_" + Hash;
					}
				}
			}
			return s_AppPrincipalNameHeader;
		}
	}

	private string AppPrincipalPermsHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_AppPrincipalPermsHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_AppPrincipalPermsHeader))
					{
						s_AppPrincipalPermsHeader = "SPAPPPRINCIPALPERMS_" + Hash;
					}
				}
			}
			return s_AppPrincipalPermsHeader;
		}
	}

	private string IsHostHeaderAppPrincipalHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_IsHostHeaderAppPrincipalHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_IsHostHeaderAppPrincipalHeader))
					{
						s_IsHostHeaderAppPrincipalHeader = "SPISHOSTHEADERAPPPRINCIPAL_" + Hash;
					}
				}
			}
			return s_IsHostHeaderAppPrincipalHeader;
		}
	}

	private string AppDomainIdHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_AppDomainIdHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_AppDomainIdHeader))
					{
						s_AppDomainIdHeader = "APPDOMAINID_" + Hash;
					}
				}
			}
			return s_AppDomainIdHeader;
		}
	}

	private string ContentLengthHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_ContentLengthHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_ContentLengthHeader))
					{
						s_ContentLengthHeader = "SPCONTENT_LENGTH_" + Hash;
					}
				}
			}
			return s_ContentLengthHeader;
		}
	}

	private string ManagedCookiesHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_Cookies))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_Cookies))
					{
						s_Cookies = "SET_COOKIE_" + Hash;
					}
				}
			}
			return s_Cookies;
		}
	}

	private string ClaimsUserEmailHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_ClaimsUserEmailHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_ClaimsUserEmailHeader))
					{
						s_ClaimsUserEmailHeader = "SPCLAIMSUSEREMAIL_" + Hash;
					}
				}
			}
			return s_ClaimsUserEmailHeader;
		}
	}

	private string PolicyBehaviorsHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_PolicyBehaviorsHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_PolicyBehaviorsHeader))
					{
						s_PolicyBehaviorsHeader = "SPPOLICYBEHAVIORSHEADER_" + Hash;
					}
				}
			}
			return s_PolicyBehaviorsHeader;
		}
	}

	private string SessionAttributesHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_SessionAttributesHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_SessionAttributesHeader))
					{
						s_SessionAttributesHeader = "SPSESSIONATTRIBUTESHEADER_" + Hash;
					}
				}
			}
			return s_SessionAttributesHeader;
		}
	}

	private string SharingLinkSessionIdHeader
	{
		get
		{
			if (string.IsNullOrEmpty(s_SharingLinkSessionIdHeader))
			{
				lock (s_lock)
				{
					if (string.IsNullOrEmpty(s_SharingLinkSessionIdHeader))
					{
						s_SharingLinkSessionIdHeader = "SPSHARINGLINKSESSIONID_" + Hash;
					}
				}
			}
			return s_SharingLinkSessionIdHeader;
		}
	}

	public void AddIsapiHeaders(HttpContext context, string encodedUrl, NameValueCollection headers)
	{
		if (SPMonitoredScope.Current != null)
		{
			context.Request.ServerVariables.Set("VTI_CORRELATION_ID", SPMonitoredScope.Current.Id.ToString("B"));
		}
		headers.Add("VTI_REQUEST_METHOD", context.Request.HttpMethod);
		headers.Add("VTI_SCRIPT_NAME", encodedUrl);
		SPAggregateResourceTally current = SPAggregateResourceTally.Current;
		if (current != null)
		{
			context.Request.ServerVariables.Set("VTI_AGGREGATERESOURCETALLY", current.ReferenceAsString());
		}
		string value = context.Request.ServerVariables["HTTP_TRANSLATE"];
		if (string.IsNullOrEmpty(value))
		{
			value = context.Request.Headers["TRANSLATE"];
		}
		if (!string.IsNullOrEmpty(value))
		{
			headers.Add("VTI_TRANSLATE", value);
		}
		headers.Add(AppDomainIdHeader, AppDomain.CurrentDomain.Id.ToString(CultureInfo.InvariantCulture));
		headers.Add(ContentLengthHeader, context.Request.ContentLength.ToString(CultureInfo.InvariantCulture));
		if (SPSecurity.AuthenticationMode != AuthenticationMode.Windows)
		{
			headers.Add(AuthModeHeader, "Forms");
			if (SPSecurity.UseMembershipUserKey && context.User.Identity.IsAuthenticated)
			{
				string fullUserKeyFromIdentity = SPUtility.GetFullUserKeyFromIdentity(context.User.Identity);
				string value2 = UTF7Encode(fullUserKeyFromIdentity);
				headers.Add(MembershipUserKeyHeader, value2);
			}
			string value3 = UTF7Encode(Membership.Provider.Name);
			headers.Add(AuthProviderHeader, value3);
			SPSecurity.GetRolesForUser(out var roleCount, out var roles);
			if (roleCount != 0)
			{
				headers.Add(RoleCountHeader, roleCount.ToString(CultureInfo.InvariantCulture));
				string text = UTF7Encode(roles);
				if (text.Length > 65535)
				{
					int num = 0;
					int num2 = 0;
					while (num < text.Length)
					{
						headers.Add(RolesHeader + "_" + num2.ToString(CultureInfo.InvariantCulture), text.Substring(num, Math.Min(65535, text.Length - num)));
						num += Math.Min(65535, text.Length - num);
						num2++;
					}
				}
				else
				{
					headers.Add(RolesHeader, text);
				}
			}
			string claimsUserEmail = SPSecurity.GetClaimsUserEmail();
			if (!string.IsNullOrEmpty(claimsUserEmail))
			{
				string value4 = UTF7Encode(claimsUserEmail);
				headers.Add(ClaimsUserEmailHeader, value4);
			}
		}
		else
		{
			headers.Add(AuthModeHeader, "Windows");
		}
		if (SPSecurity.CurrentAppPrincipalToken != null)
		{
			string value5 = UTF7Encode(SPSecurity.CurrentAppPrincipalToken.Name);
			string value6 = (SPSecurity.CurrentAppPrincipalToken.IsHostHeaderAppPrincipal ? "1" : "0");
			string value7 = UTF7Encode(SPSecurity.CurrentAppPrincipalToken.AppPrincipalPerms ?? string.Empty);
			headers.Add(AppPrincipalNameHeader, value5);
			headers.Add(IsHostHeaderAppPrincipalHeader, value6);
			headers.Add(AppPrincipalPermsHeader, value7);
		}
		HttpCookieCollection cookies = context.Response.Cookies;
		if (cookies != null && cookies.Count > 0)
		{
			bool supportsHttpOnly = SupportsHttpOnly();
			for (int i = 0; i < cookies.Count; i++)
			{
				HttpCookie cookie = cookies[i];
				string name = ManagedCookiesHeader + "_" + i.ToString(CultureInfo.InvariantCulture);
				string cookieString = GetCookieString(cookie, supportsHttpOnly);
				string value8 = UTF7Encode(cookieString);
				headers.Add(name, value8);
			}
		}
		NameValueCollection serverVariables = context.Request.ServerVariables;
		serverVariables.Remove("SPModuleLogOnEntityRead");
		if (serverVariables.Get("SPModuleRecordEntity") != null)
		{
			serverVariables.Set("SPModulePlaybackEntity", "1");
		}
	}

	private string GetCookieString(HttpCookie cookie, bool supportsHttpOnly)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(cookie.Name))
		{
			stringBuilder.Append(cookie.Name);
			stringBuilder.Append('=');
		}
		if (!string.IsNullOrEmpty(cookie.Value))
		{
			stringBuilder.Append(cookie.Value);
		}
		if (!string.IsNullOrEmpty(cookie.Domain))
		{
			stringBuilder.Append("; domain=");
			stringBuilder.Append(cookie.Domain);
		}
		if (cookie.Expires != DateTime.MinValue)
		{
			stringBuilder.Append("; expires=");
			stringBuilder.Append(FormatHttpCookieDateTime(cookie.Expires));
		}
		if (!string.IsNullOrEmpty(cookie.Path))
		{
			stringBuilder.Append("; path=");
			stringBuilder.Append(cookie.Path);
		}
		if (cookie.Secure)
		{
			stringBuilder.Append("; secure");
		}
		if (cookie.HttpOnly && supportsHttpOnly)
		{
			stringBuilder.Append("; HttpOnly");
		}
		return stringBuilder.ToString();
	}

	private static bool SupportsHttpOnly()
	{
		HttpContext current = HttpContext.Current;
		if (current != null && current.Request != null)
		{
			HttpBrowserCapabilities browser = current.Request.Browser;
			if (browser != null)
			{
				if (!(browser.Type != "IE5"))
				{
					return browser.Platform != "MacPPC";
				}
				return true;
			}
			return false;
		}
		return false;
	}

	private static string FormatHttpCookieDateTime(DateTime dt)
	{
		if (dt < DateTime.MaxValue.AddDays(-1.0) && dt > DateTime.MinValue.AddDays(1.0))
		{
			dt = dt.ToUniversalTime();
		}
		return dt.ToString("ddd, dd-MMM-yyyy HH':'mm':'ss 'GMT'", DateTimeFormatInfo.InvariantInfo);
	}

	private static string UTF7Encode(string input)
	{
		if (string.IsNullOrEmpty(input))
		{
			return string.Empty;
		}
		return Encoding.ASCII.GetString(Encoding.UTF7.GetBytes(input));
	}

	internal static void SetNativeRequestModuleServerVariables(HttpRequest req)
	{
		if (!req.FilePath.EndsWith("/_vti_bin/owssvr.dll", StringComparison.OrdinalIgnoreCase) || !SPUtility.StsCompareStrings(req.RequestType, "POST"))
		{
			return;
		}
		NameValueCollection serverVariables = req.ServerVariables;
		if (SPFarm.CheckFlag((ServerDebugFlags)2021))
		{
			serverVariables.Set("SPModuleLogOnEntityRead", "1");
		}
		if (SPFarm.CheckFlag((ServerDebugFlags)2022) && req.ContentLength <= 1048576)
		{
			serverVariables.Set("SPModuleRecordEntity", "1");
			if (SPFarm.CheckFlag((ServerDebugFlags)2023))
			{
				serverVariables.Set("SPModuleSimulateEmptyEntity", "1");
			}
		}
	}
}
