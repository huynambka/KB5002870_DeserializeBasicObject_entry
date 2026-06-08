using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E5 RID: 9189
	[NonVisualControl(true)]
	[ParseChildren(false)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DesignModeConsoleContainer : WebControl, INamingContainer
	{
		// Token: 0x06016932 RID: 92466 RVA: 0x008A1A0D File Offset: 0x0089FC0D
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			this.EnableViewState = false;
			base.OnInit(e);
		}

		// Token: 0x06016933 RID: 92467 RVA: 0x008A1A20 File Offset: 0x0089FC20
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			SPWebPartManager spwebPartManager = (SPWebPartManager)WebPartManager.GetCurrentWebPartManager(this.Page);
			if (this.Enabled && spwebPartManager != null && spwebPartManager.DisplayMode != WebPartManager.BrowseDisplayMode)
			{
				this.Enabled = true;
			}
			else
			{
				this.Enabled = false;
			}
			if (this.Enabled)
			{
				base.OnPreRender(e);
			}
		}

		// Token: 0x06016934 RID: 92468 RVA: 0x008A1A75 File Offset: 0x0089FC75
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter writer)
		{
			if (this.Enabled && WebPartManager.GetCurrentWebPartManager(this.Page) != null)
			{
				base.Render(writer);
			}
		}
	}
}
