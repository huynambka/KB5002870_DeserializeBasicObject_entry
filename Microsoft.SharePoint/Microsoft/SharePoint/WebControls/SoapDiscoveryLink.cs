using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002243 RID: 8771
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SoapDiscoveryLink : SPControl
	{
		// Token: 0x06015812 RID: 88082 RVA: 0x00842CD0 File Offset: 0x00840ED0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[SharePointPermission(SecurityAction.Assert, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("SoapDiscoverLink Control Render"))
			{
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				string discoPage = SPFarm.Local.Services.GetValue<SPWebService>().DiscoPage;
				string serverRelativeUrlFromUrl = contextWeb.GetServerRelativeUrlFromUrl("_vti_bin/" + discoPage);
				output.Write("<link type=\"text/xml\" rel=\"alternate\" href=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(serverRelativeUrlFromUrl, true, true)));
				output.Write("\" />");
			}
		}
	}
}
