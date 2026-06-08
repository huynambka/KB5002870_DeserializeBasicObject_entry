using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.SoapServer;

public class ExcelRest : UnsecuredLayoutsPageBase
{
	internal const string BI_AZURE_APP_ID = "00000009-0000-0000-c000-000000000000";

	internal const string BI_AZURE_FAIRFAX_APP_ID = "fc4979e5-0aa5-429f-b13a-5d1365be5566";

	protected override bool AllowAnonymousAccess => true;

	protected override void OnLoad(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnLoad(e);
		HttpContext current = HttpContext.Current;
		ProcessExcelRestRequest(current);
	}

	internal static void ProcessExcelRestRequest(HttpContext context)
	{
		VerifyAppIdAuthorization();
		string url = SPHttpUtility.UrlPathDecode(SPAlternateUrl.ContextUri.AbsolutePath, true);
		ULS.SendTraceTag(2220504u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "ExcelRest.ProcessRequest: Got REST request for {0}", new object[1] { url });
		StringBuilder stringBuilder = new StringBuilder();
		string text;
		do
		{
			text = GetFirstUrlPart(ref url);
			if (text.Equals("_vti_bin", StringComparison.OrdinalIgnoreCase))
			{
				text = GetFirstUrlPart(ref url);
				continue;
			}
			stringBuilder.Append(text);
			if (text.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".xlsb", StringComparison.OrdinalIgnoreCase) || text.EndsWith(".xlsm", StringComparison.OrdinalIgnoreCase))
			{
				text = null;
			}
			else
			{
				stringBuilder.Append("/");
			}
		}
		while (!string.IsNullOrEmpty(text));
		string text2 = stringBuilder.ToString();
		if (!string.IsNullOrEmpty(text2))
		{
			string leftPart = SPAlternateUrl.ContextUri.GetLeftPart(UriPartial.Authority);
			text2 = SPUrlUtility.CombineUrl(leftPart, text2);
		}
		ULS.SendTraceTag(2220506u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)100, "ExcelRest: Decomposed REST request. File requested is:'{0}' and resource requested is: '{1}'", new object[2] { text2, url });
		string webPathForFile = GetWebPathForFile(text2);
		string extension = Path.GetExtension(text2);
		string frameUrl;
		if (SPWOPIHost.IsWOPIEnabled(extension, (string)null, (SPWOPIAction)10, false))
		{
			frameUrl = SPWOPIHost.GetFrameUrl(webPathForFile, text2, (SPWOPIAction)10, (string)null, (string)null);
			frameUrl += "&framemode=proxy";
			SPWOPIHost.SuppressUniqueIdRedirect(true);
		}
		else
		{
			frameUrl = GetXlRestUrl(webPathForFile, text2);
		}
		AppendRestParameters(ref frameUrl, url);
		if (SPMonitoredScope.Current != null)
		{
			context.Request.Headers["X-WOPI-CorrelationID"] = SPMonitoredScope.Current.Id.ToString();
		}
		context.Server.TransferRequest(frameUrl, preserveForm: true, context.Request.HttpMethod, context.Request.Headers);
	}

	private static string GetWebPathForFile(string fileUrl)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPSite val = new SPSite(fileUrl);
		try
		{
			SPWeb val2 = val.OpenWeb();
			try
			{
				return val2.ServerRelativeUrl;
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetXlRestUrl(string webUrl, string file)
	{
		string text = SPUrlUtility.CombineUrl(SPUrlUtility.CombineUrl(webUrl, SPUtility.ContextLayoutsFolder), "XlRestInternal.aspx");
		return string.Format(CultureInfo.InvariantCulture, "{0}?id={1}", new object[2]
		{
			text,
			SPHttpUtility.UrlKeyValueEncode(file)
		});
	}

	private static void AppendRestParameters(ref string url, string restPart)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("&wdRestPart=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(restPart));
		stringBuilder.Append("&wdRestQuery=");
		stringBuilder.Append(SPHttpUtility.UrlKeyValueEncode(SPAlternateUrl.ContextUri.Query.TrimStart('?')));
		url += stringBuilder.ToString();
	}

	private static string GetFirstUrlPart(ref string url)
	{
		int i;
		for (i = 0; i < url.Length && url[i] == '/'; i++)
		{
		}
		if (i >= url.Length)
		{
			url = string.Empty;
			return url;
		}
		if (url[0] == '/')
		{
			i = 1;
		}
		int num = url.IndexOf('/', i);
		string result;
		if (num == -1)
		{
			result = url.Substring(i);
			url = string.Empty;
		}
		else
		{
			result = url.Substring(i, num - i);
			url = url.Substring(num + 1);
		}
		return result;
	}

	private static void VerifyAppIdAuthorization()
	{
		if (SPAppRequestContext.Current != null)
		{
			SPAppPrincipalIdentityProvider appPrincipalIdentityProvider = SPAppRequestContext.Current.AppPrincipalIdentityProvider;
			string clientId = SPAppRequestContext.Current.ClientId;
			ULS.SendTraceTag(4327070u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "ExcelRest.VerifyAppIdAuthorization: SPAppPrincipalIdentityProvider: {0}, ClientId: {1}", new object[2] { appPrincipalIdentityProvider, clientId });
			if ((appPrincipalIdentityProvider != SPAppPrincipalIdentityProvider.External || !string.Equals("00000009-0000-0000-c000-000000000000", clientId, StringComparison.OrdinalIgnoreCase)) && (SPKillSwitch.IsActivated(new Guid("{E29DE57B-3CE3-468C-9491-00B5443030AE}"), "3/3/2017", "Use well known app principal for PowerBI Fairfax") || appPrincipalIdentityProvider != SPAppPrincipalIdentityProvider.External || !string.Equals("fc4979e5-0aa5-429f-b13a-5d1365be5566", clientId, StringComparison.OrdinalIgnoreCase)))
			{
				ULS.SendTraceTag(4327071u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_WOPI, (ULSTraceLevel)50, "ExcelRest.VerifyAppIdAuthorization: App id is not authorized for Excel services. Context app id: {0}, allowed app id: {1}", new object[2] { clientId, "00000009-0000-0000-c000-000000000000" });
				throw new UnauthorizedAccessException();
			}
		}
	}
}
