using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPNoScript : SPControl
{
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		using (SPControl.NewSPMonitoredScope("SPNoScript Control Render"))
		{
			SPContext current = SPContext.Current;
			if (current != null)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(current.HttpRequestContext);
				if (contextWeb != null)
				{
					writer.Write("<noscript><div class='noindex'>");
					string value = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("NoScript")));
					writer.Write(value);
					writer.Write("</div></noscript>");
				}
			}
		}
	}
}
