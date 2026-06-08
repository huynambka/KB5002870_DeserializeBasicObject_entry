using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020022D3 RID: 8915
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class UnlinkCopyButton : FormComponent
	{
		// Token: 0x1700681B RID: 26651
		// (get) Token: 0x06015DDE RID: 89566 RVA: 0x00860827 File Offset: 0x0085EA27
		// (set) Token: 0x06015DDF RID: 89567 RVA: 0x00860859 File Offset: 0x0085EA59
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return base.ControlMode != SPControlMode.New && !base.ItemContext.InSavePostBack && CopySourceInfo.IsCopySourceValid(this.ListItem.CopySource) && base.Visible;
			}
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x1700681C RID: 26652
		// (get) Token: 0x06015DE0 RID: 89568 RVA: 0x00860862 File Offset: 0x0085EA62
		public override bool ComponentRequiresPostback
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700681D RID: 26653
		// (get) Token: 0x06015DE1 RID: 89569 RVA: 0x00860865 File Offset: 0x0085EA65
		protected override string DefaultTemplateName
		{
			get
			{
				return "UnlinkCopyButton";
			}
		}

		// Token: 0x06015DE2 RID: 89570 RVA: 0x0086086C File Offset: 0x0085EA6C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override bool OnBubbleEvent(object source, EventArgs e)
		{
			bool flag = false;
			if (e is CommandEventArgs)
			{
				CommandEventArgs e2 = (CommandEventArgs)e;
				if (e2.CommandName == "UnlinkCopy")
				{
					SPListItem itemById = this.ListItem.ListItems.GetItemById(this.ListItem.ID);
					itemById.UnlinkFromCopySource();
					itemById.Update();
					this.ListItem["owshiddenversion"] = itemById["owshiddenversion"];
					flag = true;
				}
			}
			return flag;
		}
	}
}
