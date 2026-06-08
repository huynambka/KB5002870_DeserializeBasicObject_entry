using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Web;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.ClientSideComponent
{
	// Token: 0x0200109B RID: 4251
	public class SPClientSideDevCookie : IClientSideDevCookie
	{
		// Token: 0x0600ABA1 RID: 43937 RVA: 0x0045043E File Offset: 0x0044E63E
		public SPClientSideDevCookie()
		{
			this.Initialize();
		}

		// Token: 0x170033FF RID: 13311
		// (get) Token: 0x0600ABA2 RID: 43938 RVA: 0x0045044C File Offset: 0x0044E64C
		public bool IsEmpty
		{
			get
			{
				return this.devCookiePairs == null || this.devCookiePairs.Count == 0;
			}
		}

		// Token: 0x17003400 RID: 13312
		// (get) Token: 0x0600ABA3 RID: 43939 RVA: 0x00450468 File Offset: 0x0044E668
		public string BuildId
		{
			get
			{
				string text = string.Empty;
				if (this.devCookiePairs != null)
				{
					text = this.devCookiePairs["buildId"];
				}
				return text;
			}
		}

		// Token: 0x17003401 RID: 13313
		// (get) Token: 0x0600ABA4 RID: 43940 RVA: 0x00450498 File Offset: 0x0044E698
		public IEnumerable<string> ComponentIds
		{
			get
			{
				string text = string.Empty;
				if (this.devCookiePairs != null)
				{
					text = this.devCookiePairs["componentIds"];
				}
				if (string.IsNullOrWhiteSpace(text))
				{
					return null;
				}
				return text.Split(new char[] { ',' });
			}
		}

		// Token: 0x17003402 RID: 13314
		// (get) Token: 0x0600ABA5 RID: 43941 RVA: 0x004504E4 File Offset: 0x0044E6E4
		public string ModuleLoaderPath
		{
			get
			{
				string text = string.Empty;
				if (this.devCookiePairs != null)
				{
					text = this.devCookiePairs["moduleLoader"];
				}
				return text;
			}
		}

		// Token: 0x17003403 RID: 13315
		// (get) Token: 0x0600ABA6 RID: 43942 RVA: 0x00450514 File Offset: 0x0044E714
		public string ListItemSerializationOption
		{
			get
			{
				string text = string.Empty;
				if (this.devCookiePairs != null)
				{
					string text2 = this.devCookiePairs["select"];
					string text3 = this.devCookiePairs["expand"];
					if ((SPKillSwitch.IsActivated(SPClientSideDevCookie.DevCookieGateKeepingKillSwitch, "02/15/2017", "DevCookieGateKeepingKillSwitch") && SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled()) || VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatListItemSerializationOption))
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

		// Token: 0x17003404 RID: 13316
		// (get) Token: 0x0600ABA7 RID: 43943 RVA: 0x004505CC File Offset: 0x0044E7CC
		public bool NoRedirectOnJSError
		{
			get
			{
				string text = null;
				if (this.devCookiePairs != null)
				{
					text = this.devCookiePairs["noredir"];
				}
				return text != null && text.Equals("true");
			}
		}

		// Token: 0x17003405 RID: 13317
		// (get) Token: 0x0600ABA8 RID: 43944 RVA: 0x00450604 File Offset: 0x0044E804
		public bool UseDebugScripts
		{
			get
			{
				string text = null;
				if (this.devCookiePairs != null)
				{
					text = this.devCookiePairs["debug"];
				}
				if (!SPKillSwitch.IsActivated(new Guid("{CF88EFD4-C7B7-4914-AA7B-B8BE3CF6DB2C}"), "2017/06/27", "Debug manifest file enables debug scripts"))
				{
					bool flag = text != null && text.Equals("true");
					flag |= !string.IsNullOrEmpty(this.DebugManifestsFile);
					return flag & (text == null || !text.Equals("false"));
				}
				return text != null && text.Equals("true");
			}
		}

		// Token: 0x17003406 RID: 13318
		// (get) Token: 0x0600ABA9 RID: 43945 RVA: 0x00450694 File Offset: 0x0044E894
		public string DebugManifestsFile
		{
			get
			{
				string text = string.Empty;
				if (this.devCookiePairs != null)
				{
					text = this.devCookiePairs["debugManifestsFile"];
				}
				return text;
			}
		}

		// Token: 0x17003407 RID: 13319
		// (get) Token: 0x0600ABAA RID: 43946 RVA: 0x004506C4 File Offset: 0x0044E8C4
		public CultureInfo CurrentCulture
		{
			get
			{
				CultureInfo cultureInfo = null;
				if (this.devCookiePairs != null)
				{
					cultureInfo = SPClientSideDevCookie.GetCurrentCultureInfo(this.devCookiePairs["market"]);
				}
				return cultureInfo;
			}
		}

		// Token: 0x0600ABAB RID: 43947 RVA: 0x004506F4 File Offset: 0x0044E8F4
		private void Initialize()
		{
			if ((SPKillSwitch.IsActivated(SPClientSideDevCookie.DevCookieGateKeepingKillSwitch, "02/15/2017", "DevCookieGateKeepingKillSwitch") && SPClientSideFrameworkFlights.IsClientSideAllFlightsEnabled()) || SPClientSideFrameworkFlights.IsDebuggingEnabled())
			{
				HttpContext httpContext = HttpContext.Current;
				this.ExpireOrExtractDevCookies(httpContext);
				NameValueCollection nameValueCollection = this.ProcessQueryParams(httpContext);
				if (nameValueCollection.Count > 0)
				{
					this.UpdateCachedPairsAndResponseCookie(httpContext, nameValueCollection);
				}
			}
		}

		// Token: 0x0600ABAC RID: 43948 RVA: 0x0045074C File Offset: 0x0044E94C
		private void ExpireOrExtractDevCookies(HttpContext currentHttpContext)
		{
			bool value = SPRequestParameterUtility.GetValue<bool>(currentHttpContext.Request, "reset", SPRequestParameterSource.QueryStringValues);
			if (value)
			{
				HttpCookie httpCookie = currentHttpContext.Request.Cookies[SPClientSideDevCookie.ClientSideFrameworkDevCookieName];
				if (httpCookie != null)
				{
					httpCookie.Expires = DateTime.Now.AddDays(-1.0);
					currentHttpContext.Response.Cookies.Add(httpCookie);
				}
				this.devCookiePairs = null;
				return;
			}
			HttpCookie httpCookie2 = currentHttpContext.Request.Cookies[SPClientSideDevCookie.ClientSideFrameworkDevCookieName];
			this.devCookiePairs = ((httpCookie2 != null) ? httpCookie2.Values : null);
		}

		// Token: 0x0600ABAD RID: 43949 RVA: 0x004507E4 File Offset: 0x0044E9E4
		private NameValueCollection ProcessQueryParams(HttpContext currentHttpContext)
		{
			NameValueCollection nameValueCollection = new NameValueCollection();
			foreach (string text in SPClientSideDevCookie.QueryParams)
			{
				string value = SPRequestParameterUtility.GetValue<string>(currentHttpContext.Request, text, SPRequestParameterSource.QueryStringValues);
				if (!string.IsNullOrWhiteSpace(value))
				{
					nameValueCollection.Add(text, value);
				}
			}
			return nameValueCollection;
		}

		// Token: 0x0600ABAE RID: 43950 RVA: 0x00450834 File Offset: 0x0044EA34
		private void UpdateCachedPairsAndResponseCookie(HttpContext currentHttpContext, NameValueCollection tempDevCookiePairs)
		{
			HttpCookie httpCookie = currentHttpContext.Request.Cookies[SPClientSideDevCookie.ClientSideFrameworkDevCookieName];
			if (httpCookie == null)
			{
				httpCookie = new HttpCookie(SPClientSideDevCookie.ClientSideFrameworkDevCookieName);
			}
			foreach (string text in tempDevCookiePairs.AllKeys)
			{
				if (httpCookie.Values.Get(text) != null)
				{
					httpCookie.Values.Remove(text);
				}
				httpCookie.Values.Add(text, tempDevCookiePairs.Get(text));
			}
			this.devCookiePairs = httpCookie.Values;
			httpCookie.Expires = DateTime.Now.AddDays(1.0);
			currentHttpContext.Response.Cookies.Add(httpCookie);
		}

		// Token: 0x0600ABAF RID: 43951 RVA: 0x004508E8 File Offset: 0x0044EAE8
		internal static CultureInfo GetCurrentCultureInfo(string marketOverride)
		{
			CultureInfo cultureInfo = null;
			if (!string.IsNullOrEmpty(marketOverride))
			{
				try
				{
					return new CultureInfo(marketOverride);
				}
				catch (CultureNotFoundException)
				{
					cultureInfo = CultureInfo.CurrentUICulture;
					ULS.SendTraceTag(21780420U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Unexpected, "Could not find the override culture for '{0}'. Using current UI culture '{1}'.", new object[] { marketOverride, cultureInfo.Name });
					return cultureInfo;
				}
			}
			cultureInfo = CultureInfo.CurrentUICulture;
			return cultureInfo;
		}

		// Token: 0x04006262 RID: 25186
		private const string CookieNameReset = "reset";

		// Token: 0x04006263 RID: 25187
		internal const string CookieNameSelect = "select";

		// Token: 0x04006264 RID: 25188
		internal const string CookieNameExpand = "expand";

		// Token: 0x04006265 RID: 25189
		internal const string CookieNameBuildId = "buildId";

		// Token: 0x04006266 RID: 25190
		internal const string CookieNameComponentIds = "componentIds";

		// Token: 0x04006267 RID: 25191
		internal const string CookieNameModuleLoader = "moduleLoader";

		// Token: 0x04006268 RID: 25192
		internal const string CookieNameMarket = "market";

		// Token: 0x04006269 RID: 25193
		internal const string CookieNameNoRedirect = "noredir";

		// Token: 0x0400626A RID: 25194
		internal const string CookieNameDebug = "debug";

		// Token: 0x0400626B RID: 25195
		internal const string CookieNameDebugManifestsFile = "debugManifestsFile";

		// Token: 0x0400626C RID: 25196
		private NameValueCollection devCookiePairs;

		// Token: 0x0400626D RID: 25197
		internal static readonly string ClientSideFrameworkDevCookieName = "SPClientSideFrameworkDevCookie-9076A2B0-2161-43C6-8BEA-9FECB7EA459B";

		// Token: 0x0400626E RID: 25198
		private static readonly string[] QueryParams = new string[] { "noredir", "market", "moduleloader", "componentIds", "buildId", "expand", "select", "debug", "debugManifestsFile" };

		// Token: 0x0400626F RID: 25199
		private static readonly Guid DevCookieGateKeepingKillSwitch = new Guid("5B523FBA-93A0-4071-8633-232699B9A972");
	}
}
