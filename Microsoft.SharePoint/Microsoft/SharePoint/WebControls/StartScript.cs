using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D8D RID: 3469
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class StartScript : SPControl
	{
		// Token: 0x060095D1 RID: 38353 RVA: 0x004037EC File Offset: 0x004019EC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			DeltaPage deltaPage = this.Page as DeltaPage;
			if (deltaPage != null && DeltaPage.IsStartPage)
			{
				if (SPContext.IsCurrentContextInitialized)
				{
					NameValueCollection nameValueCollection = HttpUtility.ParseQueryString(base.PageUri.Query);
					string text = nameValueCollection["MDSLoginAllowedUrl"];
					if (!string.IsNullOrEmpty(text))
					{
						ULS.SendTraceTag(506472608U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.Render: precheck if MDSLoginAllowedUrl is valid to redirect");
						string empty = string.Empty;
						if (!SPUtility.DetermineRedirectUrl(text, SPRedirectFlags.Default, HttpContext.Current, "", out empty))
						{
							ULS.SendTraceTag(506472607U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DeltaPage.Render: MDSLoginAllowedUrl is invalid to redirect.");
							if (string.IsNullOrEmpty(empty))
							{
								nameValueCollection.Remove("MDSLoginAllowedUrl");
								ULS.SendTraceTag(506472606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.Render: MDS Redirect Url is empty");
							}
							else
							{
								nameValueCollection["MDSLoginAllowedUrl"] = Uri.EscapeDataString(empty);
								ULS.SendTraceTag(506472605U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "DeltaPage.Render: MDS Redirect Url is not empty, overwrite the MDSLoginAllowedUrl");
							}
							UriBuilder uriBuilder = new UriBuilder(base.PageUri)
							{
								Query = nameValueCollection.ToQueryString(false)
							};
							SPUtility.Redirect(uriBuilder.ToString(), SPRedirectFlags.Default, HttpContext.Current);
						}
					}
				}
				else
				{
					ULS.SendTraceTag(506472604U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "DeltaPage.Render: Context is not initialized");
				}
				string stringFromResource = GetStringFromFile.GetStringFromResource("MDSPrefetchFormat.txt");
				string text2 = string.Format(CultureInfo.InvariantCulture, stringFromResource, new object[]
				{
					deltaPage.CurrentMPToken,
					"/" + SPUtility.ContextLayoutsFolder + "/start.aspx",
					"MDSLoginAllowedUrl",
					"AjaxDelta",
					"isStartPlt1"
				});
				writer.Write(text2);
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(StartScript), "SubmitScripts", "\r\nfunction submitHook() {{return asyncDeltaManager._onFormSubmit();}}\r\nfunction _startOnSubmitStatement() {{return asyncDeltaManager._doSubmitStatements();}}\r\nfunction WebForm_OnSubmit() {{ return asyncDeltaManager._doSubmitStatements(); }}\r\n");
				SPPageContentManager.RegisterStartupScript(this.Page, typeof(StartScript), "hashSaverNavigateScript", "\r\nif (typeof(hashSaverUrl) != 'undefined' && hashSaverUrl && hashSaverUrl != '') {\r\n    if ( (function(u, d) {\r\n            var idxDb = u.indexOf('//');\r\n            if (-1 != idxDb) {\r\n                var idxDe = u.indexOf('/', idxDb+2);\r\n                if  (-1 == idxDe) idxDe = u.length;\r\n                var D = u.substring(idxDb+2, idxDe);\r\n                if (d.toUpperCase() != D.toUpperCase()) return true;\r\n            }\r\n            return false;\r\n        }) (hashSaverUrl, document.location.host)) { hashSaverUrl = '/';}\r\n    window.location.replace(STSPageUrlValidation(hashSaverUrl));\r\n}\r\n");
			}
			base.Render(writer);
		}

		// Token: 0x04005368 RID: 21352
		private const string hashSaverNavigateScript = "\r\nif (typeof(hashSaverUrl) != 'undefined' && hashSaverUrl && hashSaverUrl != '') {\r\n    if ( (function(u, d) {\r\n            var idxDb = u.indexOf('//');\r\n            if (-1 != idxDb) {\r\n                var idxDe = u.indexOf('/', idxDb+2);\r\n                if  (-1 == idxDe) idxDe = u.length;\r\n                var D = u.substring(idxDb+2, idxDe);\r\n                if (d.toUpperCase() != D.toUpperCase()) return true;\r\n            }\r\n            return false;\r\n        }) (hashSaverUrl, document.location.host)) { hashSaverUrl = '/';}\r\n    window.location.replace(STSPageUrlValidation(hashSaverUrl));\r\n}\r\n";

		// Token: 0x04005369 RID: 21353
		private const string SubmitScripts = "\r\nfunction submitHook() {{return asyncDeltaManager._onFormSubmit();}}\r\nfunction _startOnSubmitStatement() {{return asyncDeltaManager._doSubmitStatements();}}\r\nfunction WebForm_OnSubmit() {{ return asyncDeltaManager._doSubmitStatements(); }}\r\n";
	}
}
