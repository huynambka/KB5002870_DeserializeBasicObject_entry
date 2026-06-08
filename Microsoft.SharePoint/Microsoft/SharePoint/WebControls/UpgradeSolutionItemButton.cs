using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002343 RID: 9027
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class UpgradeSolutionItemButton : SolutionItemButton
	{
		// Token: 0x0601623B RID: 90683 RVA: 0x00878B45 File Offset: 0x00876D45
		public UpgradeSolutionItemButton()
			: base("diidIOUpgradeSolutionItem", "UPG", SPResource.GetString("ButtonTextUpgradeSolution", new object[0]))
		{
		}

		// Token: 0x1700699A RID: 27034
		// (get) Token: 0x0601623C RID: 90684 RVA: 0x00878B72 File Offset: 0x00876D72
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x0601623D RID: 90685 RVA: 0x00878B7C File Offset: 0x00876D7C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]) && !SPUserCodeService.Local.IsEnabled)
			{
				this.Enabled = false;
				this.ToolTip = SPResource.GetString("UpgradingSolutionNotPossibleWhileUserCodeServiceNotRunning", new object[0]);
			}
			if (!base.IsSandboxedCodeActivationAllowed())
			{
				this.Enabled = false;
				this.ToolTip = SPUtility.CreateSandboxCodeActivationCapabilityMessage(true);
			}
		}

		// Token: 0x0601623E RID: 90686 RVA: 0x00878BF0 File Offset: 0x00876DF0
		protected override void OnClick(EventArgs e)
		{
			if (!SPUserCodeService.Local.IsEnabled && base.ListItem != null)
			{
				string text = base.ListItem["SolutionId"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					Guid guid = new Guid(text);
					SPUserSolutionCollection solutions = base.ListItem.Web.Site.Solutions;
					if (solutions != null)
					{
						SPUserSolution spuserSolution = solutions[guid];
						if (spuserSolution != null && spuserSolution.HasAssemblies)
						{
							throw new InvalidOperationException(SPResource.GetString("ActivatingSolutionFailedUserCodeServiceNotRunning", new object[0]));
						}
					}
				}
			}
			base.ActivateItem();
		}

		// Token: 0x0400E353 RID: 58195
		private string m_command = "Ribbon.ListForm.Display.Solution.UpgradeSolution";
	}
}
