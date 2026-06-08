using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200235C RID: 9052
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HealthReportRepairButton : HealthReportRunNowButton
	{
		// Token: 0x060162B8 RID: 90808 RVA: 0x0087C164 File Offset: 0x0087A364
		protected override void InitUI()
		{
			this.Visible = this.ComputeVisibility();
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPUtility.GetLocalizedString("$Resources:core,cui_ButListFormDisplayHealthReportRepair;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/hlthrpr.png";
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("HealthAnalyzerButtonTextFixNowAK", new object[0]);
				}
			}
			base.InitUI();
		}

		// Token: 0x170069C8 RID: 27080
		// (get) Token: 0x060162B9 RID: 90809 RVA: 0x0087C20E File Offset: 0x0087A40E
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x170069C9 RID: 27081
		// (get) Token: 0x060162BA RID: 90810 RVA: 0x0087C216 File Offset: 0x0087A416
		protected override bool RepairAutomatically
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060162BB RID: 90811 RVA: 0x0087C21C File Offset: 0x0087A41C
		private bool ComputeVisibility()
		{
			if (this.Visible)
			{
				string text = base.Item["HealthReportSeverity"] as string;
				return !text.Equals(SPHealthAnalyzer.GetLocalizedSeverity(SPHealthCheckErrorLevel.Success), StringComparison.Ordinal) && SPHealthAnalyzer.CreateRuleInstanceFromTypeName(base.RuleType) is SPRepairableHealthAnalysisRule;
			}
			return false;
		}

		// Token: 0x0400E367 RID: 58215
		private string m_command = "Ribbon.ListForm.Display.HealthActions.HealthReportRepair";
	}
}
