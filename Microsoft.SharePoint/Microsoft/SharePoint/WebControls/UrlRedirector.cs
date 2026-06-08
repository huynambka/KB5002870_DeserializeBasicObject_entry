using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002240 RID: 8768
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class UrlRedirector : SPControl
	{
		// Token: 0x06015808 RID: 88072 RVA: 0x0084291C File Offset: 0x00840B1C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("UrlRedirector Control Render"))
			{
				SPContext spcontext = SPContext.Current;
				SPListItem splistItem = spcontext.Item as SPListItem;
				if (splistItem != null && splistItem.Fields.GetFieldById(SPBuiltInFieldId.URL, false) != null && splistItem[SPBuiltInFieldId.URL] != null)
				{
					string text = splistItem[SPBuiltInFieldId.URL].ToString();
					SPFieldUrlValue spfieldUrlValue = new SPFieldUrlValue(text);
					text = SPHttpUtility.UrlPathDecode(spfieldUrlValue.Url, false);
					SPUtility.Redirect(text, SPRedirectFlags.Trusted | SPRedirectFlags.RetainUrlHash, this.Context);
				}
				else
				{
					ULS.SendTraceTag(1668036968U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "UrlRedirector control used on a page without an item with a valid URL property.");
				}
			}
		}

		// Token: 0x0400DE86 RID: 56966
		private HttpResponse response = HttpContext.Current.Response;

		// Token: 0x0400DE87 RID: 56967
		private HttpRequest request = HttpContext.Current.Request;
	}
}
