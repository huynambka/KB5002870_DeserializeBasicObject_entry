using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PortalConnection : SPControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("PortalConnection Control Render"))
		{
			if (Context != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(Context);
				SPRequest request = contextWeb.Request;
				request.GetPortalServerSettings(contextWeb.Url, bGetParentWebInfo: true, out var pbstrPortalUrl, out var pbstrPortalName);
				if (pbstrPortalUrl.Length > 0 && pbstrPortalName.Length > 0)
				{
					output.Write("<a id=\"onetidPortalConn\" href=\"");
					output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(pbstrPortalUrl, allowHashParameter: true)));
					output.Write("\"><nobr>");
					SPHttpUtility.HtmlEncode(SPResource.GetString("UpToParentWeb", pbstrPortalName), output);
					output.Write("</nobr></a>");
				}
			}
		}
	}
}
