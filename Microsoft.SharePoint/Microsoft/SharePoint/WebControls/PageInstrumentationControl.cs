using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.PageInstrumentation;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020038D3 RID: 14547
	[NonVisualControl]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class PageInstrumentationControl : Control
	{
		// Token: 0x06021B3F RID: 138047 RVA: 0x00BBEAC4 File Offset: 0x00BBCCC4
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			PageImpressionManager current = PageImpressionManager.GetCurrent(this.Page);
			if (current != null)
			{
				current.RegisterClientScripts(this.Page);
			}
		}

		// Token: 0x06021B40 RID: 138048 RVA: 0x00BBEAF4 File Offset: 0x00BBCCF4
		protected override void Render(HtmlTextWriter writer)
		{
			PageImpressionManager current = PageImpressionManager.GetCurrent(this.Page);
			if (current != null)
			{
				current.AddMapAndWriteData(this.Page, writer);
			}
			base.Render(writer);
		}
	}
}
