using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F75 RID: 3957
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class TopologyViewWebPart : WebPart
	{
		// Token: 0x0600A13B RID: 41275 RVA: 0x0041630C File Offset: 0x0041450C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
		protected override void CreateChildControls()
		{
			this.m_TopologyView = (TopologyView)this.Page.LoadControl("~/_admin/TopologyView.ascx");
			this.m_TopologyView.ShowRemoveLink = false;
			this.Controls.Add(this.m_TopologyView);
		}

		// Token: 0x0600A13C RID: 41276 RVA: 0x00416346 File Offset: 0x00414546
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void RenderWebPart(HtmlTextWriter output)
		{
			this.m_TopologyView.RenderControl(output);
		}

		// Token: 0x04005CC2 RID: 23746
		private TopologyView m_TopologyView;
	}
}
