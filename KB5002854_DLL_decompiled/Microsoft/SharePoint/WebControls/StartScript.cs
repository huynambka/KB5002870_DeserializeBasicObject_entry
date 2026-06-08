using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class StartScript : SPControl
{
	private const string hashSaverNavigateScript = "\r\nif (typeof(hashSaverUrl) != 'undefined' && hashSaverUrl && hashSaverUrl != '') {\r\n    if ( (function(u, d) {\r\n            var idxDb = u.indexOf('//');\r\n            if (-1 != idxDb) {\r\n                var idxDe = u.indexOf('/', idxDb+2);\r\n                if  (-1 == idxDe) idxDe = u.length;\r\n                var D = u.substring(idxDb+2, idxDe);\r\n                if (d.toUpperCase() != D.toUpperCase()) return true;\r\n            }\r\n            return false;\r\n        }) (hashSaverUrl, document.location.host)) { hashSaverUrl = '/';}\r\n    window.location.replace(STSPageUrlValidation(hashSaverUrl));\r\n}\r\n";

	private const string SubmitScripts = "\r\nfunction submitHook() {{return asyncDeltaManager._onFormSubmit();}}\r\nfunction _startOnSubmitStatement() {{return asyncDeltaManager._doSubmitStatements();}}\r\nfunction WebForm_OnSubmit() {{ return asyncDeltaManager._doSubmitStatements(); }}\r\n";

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		if (Page is DeltaPage deltaPage && DeltaPage.IsStartPage)
		{
			if (SPContext.IsCurrentContextInitialized)
			{
				NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(base.PageUri.Query);
				string text = nameValueCollection["MDSLoginAllowedUrl"];
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(506472608u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.Render: precheck if MDSLoginAllowedUrl is valid to redirect");
					string urlRedirect = string.Empty;
					if (!SPUtility.DetermineRedirectUrl(text, SPRedirectFlags.Default, HttpContext.Current, "", out urlRedirect))
					{
						ULS.SendTraceTag(506472607u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DeltaPage.Render: MDSLoginAllowedUrl is invalid to redirect.");
						if (string.IsNullOrEmpty(urlRedirect))
						{
							nameValueCollection.Remove("MDSLoginAllowedUrl");
							ULS.SendTraceTag(506472606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.Render: MDS Redirect Url is empty");
						}
						else
						{
							nameValueCollection["MDSLoginAllowedUrl"] = Uri.EscapeDataString(urlRedirect);
							ULS.SendTraceTag(506472605u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.Render: MDS Redirect Url is not empty, overwrite the MDSLoginAllowedUrl");
						}
						UriBuilder uriBuilder = new UriBuilder(base.PageUri);
						uriBuilder.Query = nameValueCollection.ToQueryString();
						UriBuilder uriBuilder2 = uriBuilder;
						SPUtility.Redirect(uriBuilder2.ToString(), SPRedirectFlags.Default, HttpContext.Current);
					}
				}
			}
			else
			{
				ULS.SendTraceTag(506472604u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DeltaPage.Render: Context is not initialized");
			}
			string stringFromResource = GetStringFromFile.GetStringFromResource("MDSPrefetchFormat.txt");
			string value = string.Format(CultureInfo.InvariantCulture, stringFromResource, deltaPage.CurrentMPToken, "/" + SPUtility.ContextLayoutsFolder + "/start.aspx", "MDSLoginAllowedUrl", "AjaxDelta", "isStartPlt1");
			writer.Write(value);
			SPPageContentManager.RegisterStartupScript(Page, typeof(StartScript), "SubmitScripts", "\r\nfunction submitHook() {{return asyncDeltaManager._onFormSubmit();}}\r\nfunction _startOnSubmitStatement() {{return asyncDeltaManager._doSubmitStatements();}}\r\nfunction WebForm_OnSubmit() {{ return asyncDeltaManager._doSubmitStatements(); }}\r\n");
			SPPageContentManager.RegisterStartupScript(Page, typeof(StartScript), "hashSaverNavigateScript", "\r\nif (typeof(hashSaverUrl) != 'undefined' && hashSaverUrl && hashSaverUrl != '') {\r\n    if ( (function(u, d) {\r\n            var idxDb = u.indexOf('//');\r\n            if (-1 != idxDb) {\r\n                var idxDe = u.indexOf('/', idxDb+2);\r\n                if  (-1 == idxDe) idxDe = u.length;\r\n                var D = u.substring(idxDb+2, idxDe);\r\n                if (d.toUpperCase() != D.toUpperCase()) return true;\r\n            }\r\n            return false;\r\n        }) (hashSaverUrl, document.location.host)) { hashSaverUrl = '/';}\r\n    window.location.replace(STSPageUrlValidation(hashSaverUrl));\r\n}\r\n");
		}
		base.Render(writer);
	}
}
