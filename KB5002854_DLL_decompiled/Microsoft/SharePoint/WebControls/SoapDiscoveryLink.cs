using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SoapDiscoveryLink : SPControl
{
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("SoapDiscoverLink Control Render"))
		{
			SPWeb contextWeb = SPControl.GetContextWeb(Context);
			string discoPage = SPFarm.Local.Services.GetValue<SPWebService>().DiscoPage;
			string serverRelativeUrlFromUrl = contextWeb.GetServerRelativeUrlFromUrl("_vti_bin/" + discoPage);
			output.Write("<link type=\"text/xml\" rel=\"alternate\" href=\"");
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(serverRelativeUrlFromUrl, allowHashParameter: true, encodeUnicodeCharacters: true)));
			output.Write("\" />");
		}
	}
}
