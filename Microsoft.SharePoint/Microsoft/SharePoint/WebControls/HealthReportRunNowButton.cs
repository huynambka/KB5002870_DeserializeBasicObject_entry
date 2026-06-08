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
	// Token: 0x0200235B RID: 9051
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HealthReportRunNowButton : HealthRuleRunNowButton
	{
		// Token: 0x060162B0 RID: 90800 RVA: 0x0087C044 File Offset: 0x0087A244
		protected override void InitUI()
		{
			if (this.Visible && string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPUtility.GetLocalizedString("$Resources:core,cui_ButListFormDisplayHealthReportRunNow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
			}
			base.InitUI();
		}

		// Token: 0x170069C3 RID: 27075
		// (get) Token: 0x060162B1 RID: 90801 RVA: 0x0087C095 File Offset: 0x0087A295
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x170069C4 RID: 27076
		// (get) Token: 0x060162B2 RID: 90802 RVA: 0x0087C09D File Offset: 0x0087A29D
		protected override string RuleItemUrl
		{
			get
			{
				return (string)base.ListItem["HealthRuleReportLink"];
			}
		}

		// Token: 0x170069C5 RID: 27077
		// (get) Token: 0x060162B3 RID: 90803 RVA: 0x0087C0B4 File Offset: 0x0087A2B4
		protected override string RuleService
		{
			get
			{
				return this.GetAssociatedRuleProperty<string>("HealthRuleService");
			}
		}

		// Token: 0x170069C6 RID: 27078
		// (get) Token: 0x060162B4 RID: 90804 RVA: 0x0087C0C1 File Offset: 0x0087A2C1
		protected override bool RepairAutomatically
		{
			get
			{
				return this.GetAssociatedRuleProperty<bool>("HealthRuleAutoRepairEnabled");
			}
		}

		// Token: 0x170069C7 RID: 27079
		// (get) Token: 0x060162B5 RID: 90805 RVA: 0x0087C0CE File Offset: 0x0087A2CE
		protected override SPHealthCheckScope RuleScope
		{
			get
			{
				return base.ParseScope(this.GetAssociatedRuleProperty<string>("HealthRuleScope"));
			}
		}

		// Token: 0x060162B6 RID: 90806 RVA: 0x0087C0E4 File Offset: 0x0087A2E4
		internal T GetAssociatedRuleProperty<T>(string name)
		{
			T t;
			using (SPHealthRulesList local = SPHealthRulesList.Local)
			{
				SPListItemCollection itemsByTitle = local.GetItemsByTitle(base.ListItem.Title, 1U);
				if (itemsByTitle.Count < 1)
				{
					t = default(T);
				}
				else
				{
					t = (T)((object)itemsByTitle[0][name]);
				}
			}
			return t;
		}

		// Token: 0x0400E366 RID: 58214
		private string m_command = "Ribbon.ListForm.Display.HealthActions.HealthReportRunNow";
	}
}
