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

namespace Microsoft.SharePoint.ApplicationRuntime
{
	// Token: 0x02000FF2 RID: 4082
	internal class SPHeaderManager
	{
		// Token: 0x0600A5B9 RID: 42425 RVA: 0x004362BC File Offset: 0x004344BC
		public void AddIsapiHeaders(HttpContext context, string encodedUrl, NameValueCollection headers)
		{
			if (SPMonitoredScope.Current != null)
			{
				context.Request.ServerVariables.Set("VTI_CORRELATION_ID", SPMonitoredScope.Current.Id.ToString("B"));
			}
			headers.Add("VTI_REQUEST_METHOD", context.Request.HttpMethod);
			headers.Add("VTI_SCRIPT_NAME", encodedUrl);
			SPAggregateResourceTally spaggregateResourceTally = SPAggregateResourceTally.Current;
			if (spaggregateResourceTally != null)
			{
				context.Request.ServerVariables.Set("VTI_AGGREGATERESOURCETALLY", spaggregateResourceTally.ReferenceAsString());
			}
			string text = context.Request.ServerVariables["HTTP_TRANSLATE"];
			if (string.IsNullOrEmpty(text))
			{
				text = context.Request.Headers["TRANSLATE"];
			}
			if (!string.IsNullOrEmpty(text))
			{
				headers.Add("VTI_TRANSLATE", text);
			}
			headers.Add(this.AppDomainIdHeader, AppDomain.CurrentDomain.Id.ToString(CultureInfo.InvariantCulture));
			headers.Add(this.ContentLengthHeader, context.Request.ContentLength.ToString(CultureInfo.InvariantCulture));
			if (SPSecurity.AuthenticationMode != AuthenticationMode.Windows)
			{
				headers.Add(this.AuthModeHeader, "Forms");
				if (SPSecurity.UseMembershipUserKey && context.User.Identity.IsAuthenticated)
				{
					string fullUserKeyFromIdentity = SPUtility.GetFullUserKeyFromIdentity(context.User.Identity);
					string text2 = SPHeaderManager.UTF7Encode(fullUserKeyFromIdentity);
					headers.Add(this.MembershipUserKeyHeader, text2);
				}
				string text3 = SPHeaderManager.UTF7Encode(Membership.Provider.Name);
				headers.Add(this.AuthProviderHeader, text3);
				uint num;
				string text4;
				SPSecurity.GetRolesForUser(out num, out text4);
				if (num > 0U)
				{
					headers.Add(this.RoleCountHeader, num.ToString(CultureInfo.InvariantCulture));
					string text5 = SPHeaderManager.UTF7Encode(text4);
					if (text5.Length > 65535)
					{
						int i = 0;
						int num2 = 0;
						while (i < text5.Length)
						{
							headers.Add(this.RolesHeader + "_" + num2.ToString(CultureInfo.InvariantCulture), text5.Substring(i, Math.Min(65535, text5.Length - i)));
							i += Math.Min(65535, text5.Length - i);
							num2++;
						}
					}
					else
					{
						headers.Add(this.RolesHeader, text5);
					}
				}
				string claimsUserEmail = SPSecurity.GetClaimsUserEmail();
				if (!string.IsNullOrEmpty(claimsUserEmail))
				{
					string text6 = SPHeaderManager.UTF7Encode(claimsUserEmail);
					headers.Add(this.ClaimsUserEmailHeader, text6);
				}
			}
			else
			{
				headers.Add(this.AuthModeHeader, "Windows");
			}
			if (SPSecurity.CurrentAppPrincipalToken != null)
			{
				string text7 = SPHeaderManager.UTF7Encode(SPSecurity.CurrentAppPrincipalToken.Name);
				string text8 = (SPSecurity.CurrentAppPrincipalToken.IsHostHeaderAppPrincipal ? "1" : "0");
				string text9 = SPHeaderManager.UTF7Encode(SPSecurity.CurrentAppPrincipalToken.AppPrincipalPerms ?? string.Empty);
				headers.Add(this.AppPrincipalNameHeader, text7);
				headers.Add(this.IsHostHeaderAppPrincipalHeader, text8);
				headers.Add(this.AppPrincipalPermsHeader, text9);
			}
			HttpCookieCollection cookies = context.Response.Cookies;
			if (cookies != null && cookies.Count > 0)
			{
				bool flag = SPHeaderManager.SupportsHttpOnly();
				for (int j = 0; j < cookies.Count; j++)
				{
					HttpCookie httpCookie = cookies[j];
					string text10 = this.ManagedCookiesHeader + "_" + j.ToString(CultureInfo.InvariantCulture);
					string cookieString = this.GetCookieString(httpCookie, flag);
					string text11 = SPHeaderManager.UTF7Encode(cookieString);
					headers.Add(text10, text11);
				}
			}
			NameValueCollection serverVariables = context.Request.ServerVariables;
			serverVariables.Remove("SPModuleLogOnEntityRead");
			if (serverVariables.Get("SPModuleRecordEntity") != null)
			{
				serverVariables.Set("SPModulePlaybackEntity", "1");
			}
		}

		// Token: 0x1700325B RID: 12891
		// (get) Token: 0x0600A5BA RID: 42426 RVA: 0x00436678 File Offset: 0x00434878
		private string Hash
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_hash))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_hash))
						{
							ULS.SendTraceTag(946109047U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHeaderManager:GetHash started");
							using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
							{
								SPHeaderManager.s_hash = requestNoAuth.GetHash();
							}
							ULS.SendTraceTag(946109048U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPHeaderManager:GetHash finished");
						}
					}
				}
				return SPHeaderManager.s_hash;
			}
		}

		// Token: 0x1700325C RID: 12892
		// (get) Token: 0x0600A5BB RID: 42427 RVA: 0x00436724 File Offset: 0x00434924
		private string MembershipUserKeyHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_MembershipUserKeyHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_MembershipUserKeyHeader))
						{
							SPHeaderManager.s_MembershipUserKeyHeader = "MEMBERSHIPUSERKEY_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_MembershipUserKeyHeader;
			}
		}

		// Token: 0x1700325D RID: 12893
		// (get) Token: 0x0600A5BC RID: 42428 RVA: 0x00436790 File Offset: 0x00434990
		private string AuthModeHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_AuthModeHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_AuthModeHeader))
						{
							SPHeaderManager.s_AuthModeHeader = "SPAUTHMODE_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_AuthModeHeader;
			}
		}

		// Token: 0x1700325E RID: 12894
		// (get) Token: 0x0600A5BD RID: 42429 RVA: 0x004367FC File Offset: 0x004349FC
		private string AuthProviderHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_AuthProviderHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_AuthProviderHeader))
						{
							SPHeaderManager.s_AuthProviderHeader = "SPAUTHPROVIDER_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_AuthProviderHeader;
			}
		}

		// Token: 0x1700325F RID: 12895
		// (get) Token: 0x0600A5BE RID: 42430 RVA: 0x00436868 File Offset: 0x00434A68
		private string RoleCountHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_RoleCountHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_RoleCountHeader))
						{
							SPHeaderManager.s_RoleCountHeader = "SPROLE_COUNT_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_RoleCountHeader;
			}
		}

		// Token: 0x17003260 RID: 12896
		// (get) Token: 0x0600A5BF RID: 42431 RVA: 0x004368D4 File Offset: 0x00434AD4
		private string RolesHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_RolesHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_RolesHeader))
						{
							SPHeaderManager.s_RolesHeader = "SPROLES_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_RolesHeader;
			}
		}

		// Token: 0x17003261 RID: 12897
		// (get) Token: 0x0600A5C0 RID: 42432 RVA: 0x00436940 File Offset: 0x00434B40
		private string AppPrincipalNameHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_AppPrincipalNameHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_AppPrincipalNameHeader))
						{
							SPHeaderManager.s_AppPrincipalNameHeader = "SPAPPPRINCIPALNAME_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_AppPrincipalNameHeader;
			}
		}

		// Token: 0x17003262 RID: 12898
		// (get) Token: 0x0600A5C1 RID: 42433 RVA: 0x004369AC File Offset: 0x00434BAC
		private string AppPrincipalPermsHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_AppPrincipalPermsHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_AppPrincipalPermsHeader))
						{
							SPHeaderManager.s_AppPrincipalPermsHeader = "SPAPPPRINCIPALPERMS_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_AppPrincipalPermsHeader;
			}
		}

		// Token: 0x17003263 RID: 12899
		// (get) Token: 0x0600A5C2 RID: 42434 RVA: 0x00436A18 File Offset: 0x00434C18
		private string IsHostHeaderAppPrincipalHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_IsHostHeaderAppPrincipalHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_IsHostHeaderAppPrincipalHeader))
						{
							SPHeaderManager.s_IsHostHeaderAppPrincipalHeader = "SPISHOSTHEADERAPPPRINCIPAL_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_IsHostHeaderAppPrincipalHeader;
			}
		}

		// Token: 0x17003264 RID: 12900
		// (get) Token: 0x0600A5C3 RID: 42435 RVA: 0x00436A84 File Offset: 0x00434C84
		private string AppDomainIdHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_AppDomainIdHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_AppDomainIdHeader))
						{
							SPHeaderManager.s_AppDomainIdHeader = "APPDOMAINID_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_AppDomainIdHeader;
			}
		}

		// Token: 0x17003265 RID: 12901
		// (get) Token: 0x0600A5C4 RID: 42436 RVA: 0x00436AF0 File Offset: 0x00434CF0
		private string ContentLengthHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_ContentLengthHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_ContentLengthHeader))
						{
							SPHeaderManager.s_ContentLengthHeader = "SPCONTENT_LENGTH_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_ContentLengthHeader;
			}
		}

		// Token: 0x17003266 RID: 12902
		// (get) Token: 0x0600A5C5 RID: 42437 RVA: 0x00436B5C File Offset: 0x00434D5C
		private string ManagedCookiesHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_Cookies))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_Cookies))
						{
							SPHeaderManager.s_Cookies = "SET_COOKIE_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_Cookies;
			}
		}

		// Token: 0x17003267 RID: 12903
		// (get) Token: 0x0600A5C6 RID: 42438 RVA: 0x00436BC8 File Offset: 0x00434DC8
		private string ClaimsUserEmailHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_ClaimsUserEmailHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_ClaimsUserEmailHeader))
						{
							SPHeaderManager.s_ClaimsUserEmailHeader = "SPCLAIMSUSEREMAIL_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_ClaimsUserEmailHeader;
			}
		}

		// Token: 0x17003268 RID: 12904
		// (get) Token: 0x0600A5C7 RID: 42439 RVA: 0x00436C34 File Offset: 0x00434E34
		private string PolicyBehaviorsHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_PolicyBehaviorsHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_PolicyBehaviorsHeader))
						{
							SPHeaderManager.s_PolicyBehaviorsHeader = "SPPOLICYBEHAVIORSHEADER_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_PolicyBehaviorsHeader;
			}
		}

		// Token: 0x17003269 RID: 12905
		// (get) Token: 0x0600A5C8 RID: 42440 RVA: 0x00436CA0 File Offset: 0x00434EA0
		private string SessionAttributesHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_SessionAttributesHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_SessionAttributesHeader))
						{
							SPHeaderManager.s_SessionAttributesHeader = "SPSESSIONATTRIBUTESHEADER_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_SessionAttributesHeader;
			}
		}

		// Token: 0x1700326A RID: 12906
		// (get) Token: 0x0600A5C9 RID: 42441 RVA: 0x00436D0C File Offset: 0x00434F0C
		private string SharingLinkSessionIdHeader
		{
			get
			{
				if (string.IsNullOrEmpty(SPHeaderManager.s_SharingLinkSessionIdHeader))
				{
					lock (SPHeaderManager.s_lock)
					{
						if (string.IsNullOrEmpty(SPHeaderManager.s_SharingLinkSessionIdHeader))
						{
							SPHeaderManager.s_SharingLinkSessionIdHeader = "SPSHARINGLINKSESSIONID_" + this.Hash;
						}
					}
				}
				return SPHeaderManager.s_SharingLinkSessionIdHeader;
			}
		}

		// Token: 0x0600A5CA RID: 42442 RVA: 0x00436D78 File Offset: 0x00434F78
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
				stringBuilder.Append(SPHeaderManager.FormatHttpCookieDateTime(cookie.Expires));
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

		// Token: 0x0600A5CB RID: 42443 RVA: 0x00436E78 File Offset: 0x00435078
		private static bool SupportsHttpOnly()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && httpContext.Request != null)
			{
				HttpBrowserCapabilities browser = httpContext.Request.Browser;
				return browser != null && (browser.Type != "IE5" || browser.Platform != "MacPPC");
			}
			return false;
		}

		// Token: 0x0600A5CC RID: 42444 RVA: 0x00436ED0 File Offset: 0x004350D0
		private static string FormatHttpCookieDateTime(DateTime dt)
		{
			if (dt < DateTime.MaxValue.AddDays(-1.0) && dt > DateTime.MinValue.AddDays(1.0))
			{
				dt = dt.ToUniversalTime();
			}
			return dt.ToString("ddd, dd-MMM-yyyy HH':'mm':'ss 'GMT'", DateTimeFormatInfo.InvariantInfo);
		}

		// Token: 0x0600A5CD RID: 42445 RVA: 0x00436F33 File Offset: 0x00435133
		private static string UTF7Encode(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return string.Empty;
			}
			return Encoding.ASCII.GetString(Encoding.UTF7.GetBytes(input));
		}

		// Token: 0x0600A5CE RID: 42446 RVA: 0x00436F58 File Offset: 0x00435158
		internal static void SetNativeRequestModuleServerVariables(HttpRequest req)
		{
			if (req.FilePath.EndsWith("/_vti_bin/owssvr.dll", StringComparison.OrdinalIgnoreCase) && SPUtility.StsCompareStrings(req.RequestType, "POST"))
			{
				NameValueCollection serverVariables = req.ServerVariables;
				if (SPFarm.CheckFlag(ServerDebugFlags.LogUnexpectedEntityReads))
				{
					serverVariables.Set("SPModuleLogOnEntityRead", "1");
				}
				if (SPFarm.CheckFlag(ServerDebugFlags.ReplayUnexpectedEntityReads) && req.ContentLength <= 1048576)
				{
					serverVariables.Set("SPModuleRecordEntity", "1");
					if (SPFarm.CheckFlag(ServerDebugFlags.BlockUnexpectedEntityReads))
					{
						serverVariables.Set("SPModuleSimulateEmptyEntity", "1");
					}
				}
			}
		}

		// Token: 0x04005F9C RID: 24476
		private const int c_MaxRoleSize = 65535;

		// Token: 0x04005F9D RID: 24477
		private const string LogOnEntityRead = "SPModuleLogOnEntityRead";

		// Token: 0x04005F9E RID: 24478
		private const string RecordEntity = "SPModuleRecordEntity";

		// Token: 0x04005F9F RID: 24479
		private const string SimulateEmptyEntity = "SPModuleSimulateEmptyEntity";

		// Token: 0x04005FA0 RID: 24480
		private const int MaxContentLengthToRecord = 1048576;

		// Token: 0x04005FA1 RID: 24481
		private const string PlaybackEntity = "SPModulePlaybackEntity";

		// Token: 0x04005FA2 RID: 24482
		private static object s_lock = new object();

		// Token: 0x04005FA3 RID: 24483
		private static string s_hash = string.Empty;

		// Token: 0x04005FA4 RID: 24484
		private static string s_MembershipUserKeyHeader = string.Empty;

		// Token: 0x04005FA5 RID: 24485
		private static string s_AuthModeHeader = string.Empty;

		// Token: 0x04005FA6 RID: 24486
		private static string s_AuthProviderHeader = string.Empty;

		// Token: 0x04005FA7 RID: 24487
		private static string s_RoleCountHeader = string.Empty;

		// Token: 0x04005FA8 RID: 24488
		private static string s_RolesHeader = string.Empty;

		// Token: 0x04005FA9 RID: 24489
		private static string s_AppPrincipalNameHeader = string.Empty;

		// Token: 0x04005FAA RID: 24490
		private static string s_AppPrincipalPermsHeader = string.Empty;

		// Token: 0x04005FAB RID: 24491
		private static string s_IsHostHeaderAppPrincipalHeader = string.Empty;

		// Token: 0x04005FAC RID: 24492
		private static string s_AppDomainIdHeader = string.Empty;

		// Token: 0x04005FAD RID: 24493
		private static string s_ContentLengthHeader = string.Empty;

		// Token: 0x04005FAE RID: 24494
		private static string s_Cookies = string.Empty;

		// Token: 0x04005FAF RID: 24495
		private static string s_ClaimsUserEmailHeader = string.Empty;

		// Token: 0x04005FB0 RID: 24496
		private static string s_PolicyBehaviorsHeader = string.Empty;

		// Token: 0x04005FB1 RID: 24497
		private static string s_SessionAttributesHeader = string.Empty;

		// Token: 0x04005FB2 RID: 24498
		private static string s_SharingLinkSessionIdHeader = string.Empty;
	}
}
