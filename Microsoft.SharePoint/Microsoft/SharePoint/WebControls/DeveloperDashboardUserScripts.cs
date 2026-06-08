using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002285 RID: 8837
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DeveloperDashboardUserScripts : Control
	{
		// Token: 0x06015B5B RID: 88923 RVA: 0x00851ACC File Offset: 0x0084FCCC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (new SPMonitoredScope("Rendering user scripts for Developer Dashboard", TraceSeverity.Verbose, new ISPScopedPerformanceMonitor[]
			{
				new SPExecutionTimeCounter()
			}))
			{
				writer.WriteLine("<!-- Begin user-defined scripts -->");
				foreach (string text in SPWebService.ContentService.DeveloperDashboardSettings.UserScripts)
				{
					writer.Write("<script type=\"text/javascript\" src=\"");
					writer.Write(SPEncode.UrlEncodeAsUrl(text));
					writer.WriteLine("\"></script>");
				}
				writer.WriteLine("<!-- End user-defined scripts -->");
			}
		}
	}
}
