using System;
using System.IO;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebPartPages;
using Newtonsoft.Json;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FDC RID: 8156
	internal static class CSPHelpers
	{
		// Token: 0x170060A1 RID: 24737
		// (get) Token: 0x0601418E RID: 82318 RVA: 0x007C7CD4 File Offset: 0x007C5ED4
		public static bool NonceCreated
		{
			get
			{
				bool flag = false;
				if (HttpContext.Current != null && HttpContext.Current.Items != null)
				{
					object obj = HttpContext.Current.Items[CSPHelpers.SCRIPTNONCEKEY];
					if (obj != null)
					{
						flag = true;
					}
				}
				return flag;
			}
		}

		// Token: 0x170060A2 RID: 24738
		// (get) Token: 0x0601418F RID: 82319 RVA: 0x007C7D14 File Offset: 0x007C5F14
		public static string ScriptNonce
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext != null && httpContext.Items != null)
				{
					if (!httpContext.Items.Contains(CSPHelpers.SCRIPTNONCEKEY))
					{
						httpContext.Items[CSPHelpers.SCRIPTNONCEKEY] = Guid.NewGuid().ToString();
					}
					return httpContext.Items[CSPHelpers.SCRIPTNONCEKEY].ToString();
				}
				return string.Empty;
			}
		}

		// Token: 0x170060A3 RID: 24739
		// (get) Token: 0x06014190 RID: 82320 RVA: 0x007C7D82 File Offset: 0x007C5F82
		public static string FullScriptNonceAttribute
		{
			get
			{
				if (string.IsNullOrEmpty(CSPHelpers.ScriptNonce))
				{
					return string.Empty;
				}
				return " nonce='" + CSPHelpers.ScriptNonce + "' ";
			}
		}

		// Token: 0x06014191 RID: 82321 RVA: 0x007C7DCC File Offset: 0x007C5FCC
		public static void AddCSPHeaders()
		{
			string scriptNonce = CSPHelpers.ScriptNonce;
			HttpContext httpContext = HttpContext.Current;
			SPContext spcontext = SPContext.Current;
			bool flag = httpContext != null && httpContext.Request != null && !string.IsNullOrEmpty(httpContext.Request.UserAgent) && (Utility.BrowserIsEdge(httpContext.Request.Browser) || Utility.BrowserIsIPad9(httpContext.Request.Browser) || Utility.BrowserIsSafari(httpContext.Request.Browser));
			if (!string.IsNullOrEmpty(scriptNonce) && httpContext != null && httpContext.Response != null && spcontext != null && !flag)
			{
				string text = SPUrlUtility.CombineUrl(spcontext.Site.Url, SPUtility.ContextLayoutsFolder + "/CSPReporting.aspx");
				HttpResponse response = httpContext.Response;
				string text2 = "script-src 'strict-dynamic' 'unsafe-eval' 'nonce-" + scriptNonce + "' ; report-uri " + text;
				bool isAnonymousUser = false;
				SPSecurity.RunWithElevatedSiteAndWeb(spcontext.Web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
				{
					isAnonymousUser = SPUtility.IsAnonymousAccess && elevatedWeb.AllowAnonymousAccess;
				});
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatXSSProtectionHeader))
				{
					response.AddHeader("Content-Security-Policy", text2);
					response.AddHeader("X-XSS-Protection", "1");
					return;
				}
				if (!isAnonymousUser)
				{
					response.AddHeader("Content-Security-Policy-Report-Only", text2);
				}
			}
		}

		// Token: 0x06014192 RID: 82322 RVA: 0x007C7F18 File Offset: 0x007C6118
		public static void AddCSPNonceAttribute(HtmlTextWriter writer)
		{
			Verify.ArgumentNotNullTag(36812682U, ULSCat.msoulscat_WSS_General, writer, "writer");
			string scriptNonce = CSPHelpers.ScriptNonce;
			if (!string.IsNullOrEmpty(scriptNonce))
			{
				writer.AddAttribute("nonce", scriptNonce);
			}
		}

		// Token: 0x06014193 RID: 82323 RVA: 0x007C7F54 File Offset: 0x007C6154
		public static void LogReportingViolation()
		{
			if (!SPKillSwitch.IsActivated(new Guid("1DDEF8BA-839E-4DCA-A342-9AA9E26E2CC2"), "2018/04/02", "SPFX CSP Reporting"))
			{
				ULS.SendTraceTag(36812683U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CSP violation reported.");
				using (StreamReader streamReader = new StreamReader(HttpContext.Current.Request.InputStream))
				{
					using (JsonReader jsonReader = new JsonTextReader(streamReader))
					{
						JsonSerializer jsonSerializer = new JsonSerializer();
						CSPReportRoot cspreportRoot = jsonSerializer.Deserialize<CSPReportRoot>(jsonReader);
						SPLogger.LogEvent(cspreportRoot.cspReport, SPLogLevel.Information, "LogReportingViolation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\CSPSupport.cs", 240);
					}
				}
			}
		}

		// Token: 0x0400D28F RID: 53903
		private static string SCRIPTNONCEKEY = "SCRIPTNONCE";

		// Token: 0x0400D290 RID: 53904
		public static Guid SPFXCSPKillSwitch = new Guid("DAECB9CA-5ECB-4F9E-9BC1-C99769FCE499");
	}
}
