using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000D45 RID: 3397
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class ApplicationAssociationsViewWebPart : WebPart
	{
		// Token: 0x060091FE RID: 37374 RVA: 0x003EF149 File Offset: 0x003ED349
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			this.m_ApplicationAssociationsView = (ApplicationAssociationsView)this.Page.LoadControl("~/_admin/ApplicationAssociationsView.ascx");
			this.Controls.Add(this.m_ApplicationAssociationsView);
		}

		// Token: 0x060091FF RID: 37375 RVA: 0x003EF177 File Offset: 0x003ED377
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			this.m_ApplicationAssociationsView.RenderControl(output);
		}

		// Token: 0x04005179 RID: 20857
		private ApplicationAssociationsView m_ApplicationAssociationsView;
	}
}
