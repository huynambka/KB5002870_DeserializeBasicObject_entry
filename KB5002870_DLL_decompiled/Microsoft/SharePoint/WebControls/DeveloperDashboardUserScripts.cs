using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeveloperDashboardUserScripts : Control
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (new SPMonitoredScope("Rendering user scripts for Developer Dashboard", TraceSeverity.Verbose, new SPExecutionTimeCounter()))
		{
			writer.WriteLine("<!-- Begin user-defined scripts -->");
			foreach (string userScript in SPWebService.ContentService.DeveloperDashboardSettings.UserScripts)
			{
				writer.Write("<script type=\"text/javascript\" src=\"");
				writer.Write(SPEncode.UrlEncodeAsUrl(userScript));
				writer.WriteLine("\"></script>");
			}
			writer.WriteLine("<!-- End user-defined scripts -->");
		}
	}
}
