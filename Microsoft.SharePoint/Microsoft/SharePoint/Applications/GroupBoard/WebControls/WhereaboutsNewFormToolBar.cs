using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls
{
	// Token: 0x0200357A RID: 13690
	[EditorBrowsable(EditorBrowsableState.Never)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WhereaboutsNewFormToolBar : FormToolBar
	{
		// Token: 0x1700A387 RID: 41863
		// (get) Token: 0x0601FD85 RID: 130437 RVA: 0x00B0A3DC File Offset: 0x00B085DC
		protected override string DefaultTemplateName
		{
			get
			{
				return "GroupBoardWhereaboutsNewFormToolBar";
			}
		}

		// Token: 0x0601FD86 RID: 130438 RVA: 0x00B0A3E4 File Offset: 0x00B085E4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			SPRibbon current = SPRibbon.GetCurrent(this.Page);
			if (current != null)
			{
				current.TrimById("Ribbon.ListForm.Edit.EditTemplate");
			}
		}

		// Token: 0x0601FD87 RID: 130439 RVA: 0x00B0A412 File Offset: 0x00B08612
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (base.RenderContext.CurrentPageComponent != null)
			{
				base.RenderContext.CurrentPageComponent.RenderOutput(output);
			}
		}
	}
}
