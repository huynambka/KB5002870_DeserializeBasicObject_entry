using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002341 RID: 9025
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ActivateSolutionItemButton : SolutionItemButton
	{
		// Token: 0x06016234 RID: 90676 RVA: 0x00878A56 File Offset: 0x00876C56
		public ActivateSolutionItemButton()
			: base("diidIOActivateSolutionItem", "ACT", SPResource.GetString("ButtonTextActivateSolution", new object[0]))
		{
		}

		// Token: 0x17006998 RID: 27032
		// (get) Token: 0x06016235 RID: 90677 RVA: 0x00878A83 File Offset: 0x00876C83
		[DefaultValue("")]
		[Category("Behavior")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x06016236 RID: 90678 RVA: 0x00878A8C File Offset: 0x00876C8C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			if (SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]) && !SPUserCodeService.Local.IsEnabled)
			{
				this.Enabled = false;
				this.ToolTip = SPResource.GetString("ActivatingSolutionNotPossibleWhileUserCodeServiceNotRunning", new object[0]);
			}
			if (!base.IsSandboxedCodeActivationAllowed())
			{
				this.Enabled = false;
				this.ToolTip = SPUtility.CreateSandboxCodeActivationCapabilityMessage(true);
			}
		}

		// Token: 0x06016237 RID: 90679 RVA: 0x00878B00 File Offset: 0x00876D00
		protected override void OnClick(EventArgs e)
		{
			base.ActivateItem();
		}

		// Token: 0x0400E351 RID: 58193
		private string m_command = "Ribbon.ListForm.Display.Solution.ActivateSolution";
	}
}
