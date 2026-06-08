using System;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002206 RID: 8710
	[ParseChildren(ChildrenAsProperties = false)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class PageTitle : HtmlTitle
	{
		// Token: 0x0601564D RID: 87629 RVA: 0x0083ACC5 File Offset: 0x00838EC5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			if (DeltaPage.IsStartPage)
			{
				this.Controls.Clear();
				return;
			}
			base.OnInit(e);
		}

		// Token: 0x0601564E RID: 87630 RVA: 0x0083ACE1 File Offset: 0x00838EE1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (!DeltaPage.IsStartPage)
			{
				base.OnLoad(e);
			}
		}

		// Token: 0x0601564F RID: 87631 RVA: 0x0083ACF1 File Offset: 0x00838EF1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderChildren(HtmlTextWriter output)
		{
			if (!DeltaPage.IsStartPage)
			{
				base.RenderChildren(output);
			}
		}

		// Token: 0x06015650 RID: 87632 RVA: 0x0083AD01 File Offset: 0x00838F01
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (!DeltaPage.IsStartPage)
			{
				base.OnPreRender(e);
			}
		}

		// Token: 0x06015651 RID: 87633 RVA: 0x0083AD14 File Offset: 0x00838F14
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			DeltaPage deltaPage = this.Page as DeltaPage;
			if (!DeltaPage.IsStartPage)
			{
				if (deltaPage != null && deltaPage.RenderDelta)
				{
					TextWriter output = deltaPage.Output;
					StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
					HtmlTextWriter htmlTextWriter = new HtmlTextWriter(stringWriter);
					deltaPage.Output = htmlTextWriter.InnerWriter;
					this.RenderChildren(htmlTextWriter);
					deltaPage.Output = output;
					deltaPage.ContentTitle = SPHttpUtility.HtmlDecode(stringWriter.ToString());
					htmlTextWriter.Close();
					stringWriter.Close();
					return;
				}
				base.Render(writer);
			}
		}
	}
}
