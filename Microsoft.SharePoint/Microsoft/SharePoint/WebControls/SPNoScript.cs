using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002253 RID: 8787
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SPNoScript : SPControl
	{
		// Token: 0x0601584B RID: 88139 RVA: 0x00843730 File Offset: 0x00841930
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			using (SPControl.NewSPMonitoredScope("SPNoScript Control Render"))
			{
				SPContext spcontext = SPContext.Current;
				if (spcontext != null)
				{
					SPWeb contextWeb = SPControl.GetContextWeb(spcontext.HttpRequestContext);
					if (contextWeb != null)
					{
						writer.Write("<noscript><div class='noindex'>");
						string text = string.Format(CultureInfo.InvariantCulture, SPHttpUtility.HtmlEncode(SPResource.GetString("NoScript", new object[0])), new object[0]);
						writer.Write(text);
						writer.Write("</div></noscript>");
					}
				}
			}
		}
	}
}
