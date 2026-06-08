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

namespace Microsoft.SharePoint.Utilities;

internal static class CSPHelpers
{
	private static string SCRIPTNONCEKEY = "SCRIPTNONCE";

	public static Guid SPFXCSPKillSwitch = new Guid("DAECB9CA-5ECB-4F9E-9BC1-C99769FCE499");

	public static bool NonceCreated
	{
		get
		{
			bool result = false;
			if (HttpContext.Current != null && HttpContext.Current.Items != null)
			{
				object obj = HttpContext.Current.Items[SCRIPTNONCEKEY];
				if (obj != null)
				{
					result = true;
				}
			}
			return result;
		}
	}

	public static string ScriptNonce
	{
		get
		{
			HttpContext current = HttpContext.Current;
			if (current != null && current.Items != null)
			{
				if (!current.Items.Contains(SCRIPTNONCEKEY))
				{
					current.Items[SCRIPTNONCEKEY] = Guid.NewGuid().ToString();
				}
				return current.Items[SCRIPTNONCEKEY].ToString();
			}
			return string.Empty;
		}
	}

	public static string FullScriptNonceAttribute
	{
		get
		{
			if (string.IsNullOrEmpty(ScriptNonce))
			{
				return string.Empty;
			}
			return " nonce='" + ScriptNonce + "' ";
		}
	}

	public static void AddCSPHeaders()
	{
		string scriptNonce = ScriptNonce;
		HttpContext current = HttpContext.Current;
		SPContext current2 = SPContext.Current;
		bool flag = current != null && current.Request != null && !string.IsNullOrEmpty(current.Request.UserAgent) && (Utility.BrowserIsEdge(current.Request.Browser) || Utility.BrowserIsIPad9(current.Request.Browser) || Utility.BrowserIsSafari(current.Request.Browser));
		if (!string.IsNullOrEmpty(scriptNonce) && current != null && current.Response != null && current2 != null && !flag)
		{
			string text = SPUrlUtility.CombineUrl(current2.Site.Url, SPUtility.ContextLayoutsFolder + "/CSPReporting.aspx");
			HttpResponse response = current.Response;
			string value = "script-src 'strict-dynamic' 'unsafe-eval' 'nonce-" + scriptNonce + "' ; report-uri " + text;
			bool isAnonymousUser = false;
			SPSecurity.RunWithElevatedSiteAndWeb(current2.Web, delegate(SPSite elevatedSite, SPWeb elevatedWeb)
			{
				isAnonymousUser = SPUtility.IsAnonymousAccess && elevatedWeb.AllowAnonymousAccess;
			});
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatXSSProtectionHeader))
			{
				response.AddHeader("Content-Security-Policy", value);
				response.AddHeader("X-XSS-Protection", "1");
			}
			else if (!isAnonymousUser)
			{
				response.AddHeader("Content-Security-Policy-Report-Only", value);
			}
		}
	}

	public static void AddCSPNonceAttribute(HtmlTextWriter writer)
	{
		Verify.ArgumentNotNullTag(36812682u, ULSCat.msoulscat_WSS_General, writer, "writer");
		string scriptNonce = ScriptNonce;
		if (!string.IsNullOrEmpty(scriptNonce))
		{
			writer.AddAttribute("nonce", scriptNonce);
		}
	}

	public static void LogReportingViolation()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		if (SPKillSwitch.IsActivated(new Guid("1DDEF8BA-839E-4DCA-A342-9AA9E26E2CC2"), "2018/04/02", "SPFX CSP Reporting"))
		{
			return;
		}
		ULS.SendTraceTag(36812683u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "CSP violation reported.");
		using StreamReader streamReader = new StreamReader(HttpContext.Current.Request.InputStream);
		JsonReader val = (JsonReader)new JsonTextReader((TextReader)streamReader);
		try
		{
			JsonSerializer val2 = new JsonSerializer();
			CSPReportRoot cSPReportRoot = val2.Deserialize<CSPReportRoot>(val);
			SPLogger.LogEvent(cSPReportRoot.cspReport, SPLogLevel.Information, "LogReportingViolation", "d:\\dbs\\el\\zlt\\dev\\sts\\stsom\\Utilities\\CSPSupport.cs", 240);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}
}
