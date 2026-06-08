using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002233 RID: 8755
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class PortalConnection : SPControl
	{
		// Token: 0x060157AC RID: 87980 RVA: 0x00840E50 File Offset: 0x0083F050
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("PortalConnection Control Render"))
			{
				if (this.Context != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
					SPRequest request = contextWeb.Request;
					string text;
					string text2;
					request.GetPortalServerSettings(contextWeb.Url, true, out text, out text2);
					if (text.Length > 0 && text2.Length > 0)
					{
						output.Write("<a id=\"onetidPortalConn\" href=\"");
						output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(text, true)));
						output.Write("\"><nobr>");
						SPHttpUtility.HtmlEncode(SPResource.GetString("UpToParentWeb", new object[] { text2 }), output);
						output.Write("</nobr></a>");
					}
				}
			}
		}
	}
}
