using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002272 RID: 8818
	[NonVisualControl]
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class BrowseStyleBlock : Control
	{
		// Token: 0x060159DC RID: 88540 RVA: 0x0084BADD File Offset: 0x00849CDD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x060159DD RID: 88541 RVA: 0x0084BAE8 File Offset: 0x00849CE8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			DeltaPage deltaPage = null;
			if (this.Page is DeltaPage)
			{
				deltaPage = this.Page as DeltaPage;
			}
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				TextWriter output = deltaPage.Output;
				StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
				HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
				deltaPage.Output = htmlTextWriter.InnerWriter;
				this.RenderChildren(htmlTextWriter);
				deltaPage.Output = output;
				deltaPage.RegisterStyleBlock(stringWriter.ToString(), this.ClientID);
				htmlTextWriter.Close();
				stringWriter.Close();
				return;
			}
			WebPartManager currentWebPartManager = WebPartManager.GetCurrentWebPartManager(this.Page);
			if (currentWebPartManager != null && currentWebPartManager.DisplayMode == WebPartManager.BrowseDisplayMode)
			{
				writer.InnerWriter.Write("<style type=\"text/css\">");
				this.RenderChildren(writer);
				writer.InnerWriter.Write("</style>");
			}
		}
	}
}
