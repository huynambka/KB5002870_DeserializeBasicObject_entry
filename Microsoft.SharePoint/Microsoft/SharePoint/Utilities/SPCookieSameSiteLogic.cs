using System;
using System.Text.RegularExpressions;
using System.Web;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x0200203F RID: 8255
	public static class SPCookieSameSiteLogic
	{
		// Token: 0x17006187 RID: 24967
		// (get) Token: 0x0601450E RID: 83214 RVA: 0x007DCFF8 File Offset: 0x007DB1F8
		private static Regex IOsNoSameSiteSuport
		{
			get
			{
				return SPCookieSameSiteLogic.s_IOsNoSameSiteSuportV1;
			}
		}

		// Token: 0x17006188 RID: 24968
		// (get) Token: 0x0601450F RID: 83215 RVA: 0x007DD00C File Offset: 0x007DB20C
		private static Regex IPadOsNoSameSiteSuportV1
		{
			get
			{
				return SPCookieSameSiteLogic.s_IPadOsNoSameSiteSuportV1;
			}
		}

		// Token: 0x17006189 RID: 24969
		// (get) Token: 0x06014510 RID: 83216 RVA: 0x007DD020 File Offset: 0x007DB220
		private static Regex EdgeNoSameSiteSuport
		{
			get
			{
				return SPCookieSameSiteLogic.s_EdgeNoSameSiteSuportV1;
			}
		}

		// Token: 0x1700618A RID: 24970
		// (get) Token: 0x06014511 RID: 83217 RVA: 0x007DD034 File Offset: 0x007DB234
		private static Regex ChromeNoSameSiteSuport
		{
			get
			{
				return SPCookieSameSiteLogic.s_ChromeNoSameSiteSuportV1;
			}
		}

		// Token: 0x1700618B RID: 24971
		// (get) Token: 0x06014512 RID: 83218 RVA: 0x007DD048 File Offset: 0x007DB248
		private static Regex FireFoxNoSameSiteSuport
		{
			get
			{
				return SPCookieSameSiteLogic.s_FireFoxNoSameSiteSuportV1;
			}
		}

		// Token: 0x1700618C RID: 24972
		// (get) Token: 0x06014513 RID: 83219 RVA: 0x007DD05C File Offset: 0x007DB25C
		private static Regex MacOsNoSameSiteSuport
		{
			get
			{
				return SPCookieSameSiteLogic.s_MacOsNoSameSiteSuportV1;
			}
		}

		// Token: 0x06014514 RID: 83220 RVA: 0x007DD070 File Offset: 0x007DB270
		private static bool SupportsSameSiteNone(string userAgent)
		{
			return !string.IsNullOrWhiteSpace(userAgent) && !SPCookieSameSiteLogic.IOsNoSameSiteSuport.IsMatch(userAgent) && !SPCookieSameSiteLogic.IPadOsNoSameSiteSuportV1.IsMatch(userAgent) && !SPCookieSameSiteLogic.EdgeNoSameSiteSuport.IsMatch(userAgent) && !SPCookieSameSiteLogic.FireFoxNoSameSiteSuport.IsMatch(userAgent) && !SPCookieSameSiteLogic.ChromeNoSameSiteSuport.IsMatch(userAgent) && (userAgent.IndexOf("Safari", StringComparison.InvariantCultureIgnoreCase) == -1 || userAgent.IndexOf("Version/", StringComparison.InvariantCultureIgnoreCase) == -1 || !SPCookieSameSiteLogic.MacOsNoSameSiteSuport.IsMatch(userAgent)) && userAgent.IndexOf("MSIE", StringComparison.InvariantCultureIgnoreCase) == -1 && (userAgent.IndexOf("Trident/", StringComparison.InvariantCultureIgnoreCase) == -1 || userAgent.IndexOf("rv:11", StringComparison.InvariantCultureIgnoreCase) == -1);
		}

		// Token: 0x06014515 RID: 83221 RVA: 0x007DD130 File Offset: 0x007DB330
		private static bool CacheSupportsSameSiteNone(HttpContext context)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(0U), ULSCat.msoulscat_WSS_Auth, "context", context);
			bool flag;
			if (SPCookieSameSiteLogic.SupportsSameSiteNone(context.Request.UserAgent))
			{
				ULS.SendTraceTag(51401028U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The browser does support SameSite at revision 3 of RFC6265.");
				context.Items["CookieSameSiteNoneSupportKey"] = bool.TrueString;
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(51401029U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Medium, "The browser does not support SameSite at revision 3 of RFC6265.");
				context.Items["CookieSameSiteNoneSupportKey"] = bool.FalseString;
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014516 RID: 83222 RVA: 0x007DD1C4 File Offset: 0x007DB3C4
		public static bool SupportsSameSiteNone(HttpContext context)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(51401030U), ULSCat.msoulscat_WSS_Auth, "context", context);
			bool flag = false;
			try
			{
				if (context.Items == null)
				{
					ULS.SendTraceTag(51401031U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The HttpContext is has no items. Throwing.");
					throw new InvalidOperationException();
				}
				if (!context.Items.Contains("CookieSameSiteNoneSupportKey") || context.Items["CookieSameSiteNoneSupportKey"] == null)
				{
					flag = SPCookieSameSiteLogic.CacheSupportsSameSiteNone(context);
				}
				else
				{
					string text = context.Items["CookieSameSiteNoneSupportKey"] as string;
					if (!bool.TryParse(text, out flag))
					{
						ULS.SendTraceTag(51401032U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The cached value is invalid for SameSite support of RFC6265 revision 3. Value: '{0}'.", new object[] { text });
						flag = SPCookieSameSiteLogic.CacheSupportsSameSiteNone(context);
					}
					else
					{
						ULS.SendTraceTag(51401033U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.VerboseEx, "Got cached value is for SameSite support of RFC6265 revision 3. Value: '{0}'.", new object[] { flag });
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(51401034U, ULSCat.msoulscat_WSS_Auth, ULSTraceLevel.Unexpected, "The check for SameSite support of RFC6265 revision 3 failed. Exception: '{0}'.", new object[] { ex });
				flag = false;
			}
			return flag;
		}

		// Token: 0x06014517 RID: 83223 RVA: 0x007DD2F4 File Offset: 0x007DB4F4
		public static bool SetSameSiteCookieValue(HttpContext context, HttpCookie cookie, SPSameSiteMode requestedMode)
		{
			SPArgumentHelper.LogAndThrowOnInvalid(TaggingUtilities.ReserveTag(51401035U), ULSCat.msoulscat_WSS_Cookies, "context", context);
			SPArgumentHelper.LogAndThrowOnNull(TaggingUtilities.ReserveTag(51401036U), ULSCat.msoulscat_WSS_Cookies, "cookie", cookie);
			bool flag = true;
			if (requestedMode == SPSameSiteMode.Unspecified)
			{
				ULS.SendTraceTag(51401037U, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Verbose, "The requested value for SameSite is to not include a value. Name: '{0}'.", new object[] { cookie.Name });
				flag = true;
			}
			else if (!SPCookieSameSiteLogic.SupportsSameSiteNone(context))
			{
				ULS.SendTraceTag(51401038U, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Verbose, "The cookie needs SameSite set but the browser doesn't support it. Name: '{0}', Value: '{1}'.", new object[] { cookie.Name, requestedMode });
				flag = false;
			}
			else
			{
				if (string.IsNullOrWhiteSpace(cookie.Path))
				{
					ULS.SendTraceTag(51401039U, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Unexpected, "The cookie has a null or empty path. Throwing. Name: '{0}'.", new object[] { cookie.Name });
					throw new InvalidOperationException();
				}
				switch (requestedMode)
				{
				case SPSameSiteMode.None:
					cookie.Path += "; SameSite=None";
					break;
				case SPSameSiteMode.Lax:
					cookie.Path += "; SameSite=Lax";
					break;
				case SPSameSiteMode.Strict:
					cookie.Path += "; SameSite=Strict";
					break;
				default:
					ULS.SendTraceTag(51401040U, ULSCat.msoulscat_WSS_Cookies, ULSTraceLevel.Unexpected, "The SameSite value is unsupported. Throwing. Name: '{0}', Value: '{1}'.", new object[] { cookie.Name, requestedMode });
					throw new InvalidOperationException();
				}
			}
			return flag;
		}

		// Token: 0x0400D4DB RID: 54491
		private const string CookieSameSiteNoneSupportKey = "CookieSameSiteNoneSupportKey";

		// Token: 0x0400D4DC RID: 54492
		private static Regex s_IOsNoSameSiteSuportV1 = new Regex("CPU\\siPhone\\sOS\\s([1-9]|[1][0-2])([_]|\\s)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x0400D4DD RID: 54493
		private static Regex s_IPadOsNoSameSiteSuportV1 = new Regex("iPad;\\sCPU\\sOS\\s([1-9]|[1][0-2])([_]|\\s)", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x0400D4DE RID: 54494
		private static Regex s_EdgeNoSameSiteSuportV1 = new Regex("(Edge|Edg)/([1-9]|[1-6][0-9])\\.", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x0400D4DF RID: 54495
		private static Regex s_ChromeNoSameSiteSuportV1 = new Regex("Chrome/([1-9]|[1-6][0-9])\\.", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x0400D4E0 RID: 54496
		private static Regex s_FireFoxNoSameSiteSuportV1 = new Regex("Firefox/([1-9]|[1-5][0-9])\\.", RegexOptions.IgnoreCase | RegexOptions.Compiled);

		// Token: 0x0400D4E1 RID: 54497
		private static Regex s_MacOsNoSameSiteSuportV1 = new Regex("Macintosh;\\sIntel\\sMac\\sOS\\sX\\s10_([1-9]|[1][0-4])(\\)|_)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}
}
