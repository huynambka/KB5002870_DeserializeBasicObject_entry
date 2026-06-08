using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002359 RID: 9049
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class DistributionListsApprovalButton : ApprovalButton
	{
		// Token: 0x170069BC RID: 27068
		// (get) Token: 0x060162A1 RID: 90785 RVA: 0x0087BD5B File Offset: 0x00879F5B
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162A2 RID: 90786 RVA: 0x0087BD64 File Offset: 0x00879F64
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.Visible)
			{
				string text = Convert.ToString(base.ItemId, CultureInfo.InvariantCulture);
				base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl("_admin/dmscmd.aspx?ID=") + SPHttpUtility.UrlKeyValueEncode(text) + "&Cmd=Moderate&View=1";
			}
		}

		// Token: 0x0400E364 RID: 58212
		private string m_command = "Ribbon.ListForm.Display.Manage.DistributionListsApproval";
	}
}
