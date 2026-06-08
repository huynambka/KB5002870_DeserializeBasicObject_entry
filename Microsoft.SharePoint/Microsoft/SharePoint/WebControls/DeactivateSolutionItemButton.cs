using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002342 RID: 9026
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class DeactivateSolutionItemButton : SolutionItemButton
	{
		// Token: 0x06016238 RID: 90680 RVA: 0x00878B08 File Offset: 0x00876D08
		public DeactivateSolutionItemButton()
			: base("diidIODeactivateSolutionItem", "DEA", SPResource.GetString("ButtonTextDeactivateSolution", new object[0]))
		{
		}

		// Token: 0x17006999 RID: 27033
		// (get) Token: 0x06016239 RID: 90681 RVA: 0x00878B35 File Offset: 0x00876D35
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x0601623A RID: 90682 RVA: 0x00878B3D File Offset: 0x00876D3D
		protected override void OnClick(EventArgs e)
		{
			base.DeactivateItem();
		}

		// Token: 0x0400E352 RID: 58194
		private string m_command = "Ribbon.ListForm.Display.Solution.DeactivateSolution";
	}
}
