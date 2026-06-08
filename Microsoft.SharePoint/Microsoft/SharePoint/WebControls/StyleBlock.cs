using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200237D RID: 9085
	[NonVisualControl]
	[ParseChildren(false)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class StyleBlock : Control
	{
		// Token: 0x0601634C RID: 90956 RVA: 0x0088299E File Offset: 0x00880B9E
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
		}

		// Token: 0x0601634D RID: 90957 RVA: 0x008829A8 File Offset: 0x00880BA8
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
			writer.InnerWriter.Write("<style type=\"text/css\">");
			this.RenderChildren(writer);
			writer.InnerWriter.Write("</style>");
		}
	}
}
