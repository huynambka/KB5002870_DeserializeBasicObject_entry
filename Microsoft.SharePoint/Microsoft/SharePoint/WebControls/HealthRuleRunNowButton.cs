using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200235A RID: 9050
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class HealthRuleRunNowButton : FormButton
	{
		// Token: 0x060162A4 RID: 90788 RVA: 0x0087BDCC File Offset: 0x00879FCC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			this.Enabled = !this.TimerJobExists();
			if (this.Enabled)
			{
				base.OnClientClick = this.Page.ClientScript.GetPostBackClientHyperlink(this, string.Empty);
			}
			this.InitUI();
		}

		// Token: 0x170069BD RID: 27069
		// (get) Token: 0x060162A5 RID: 90789 RVA: 0x0087BE19 File Offset: 0x0087A019
		[Category("Behavior")]
		[DefaultValue("")]
		public override string RibbonCommand
		{
			get
			{
				return this.m_command;
			}
		}

		// Token: 0x060162A6 RID: 90790 RVA: 0x0087BE24 File Offset: 0x0087A024
		protected virtual void InitUI()
		{
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPUtility.GetLocalizedString("$Resources:core,cui_ButListFormDisplayHealthRuleRunNow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
				}
				if (string.IsNullOrEmpty(base.ImageUrl))
				{
					base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/hlthrun.png";
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("HealthAnalyzerButtonTextRunNowAK", new object[0]);
				}
			}
			base.PermissionContext = PermissionContext.CurrentSite;
			base.PermissionMode = PermissionMode.Any;
			if (base.Permissions == SPBasePermissions.EmptyMask)
			{
				base.Permissions = SPBasePermissions.ViewListItems;
			}
		}

		// Token: 0x060162A7 RID: 90791 RVA: 0x0087BEDC File Offset: 0x0087A0DC
		protected bool TimerJobExists()
		{
			return SPHealthAnalyzerSingleRuleJobDefinition.JobExistsForRule(this.RuleType);
		}

		// Token: 0x060162A8 RID: 90792 RVA: 0x0087BEEC File Offset: 0x0087A0EC
		protected override void OnClick(EventArgs e)
		{
			base.OnClick(e);
			if (this.TimerJobExists())
			{
				ULS.SendTraceTag(946239336U, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The rule of type {0} will not be run on demand because another on-demand job for the rule already exists.", new object[] { this.RuleType });
			}
			else
			{
				SPHealthAnalyzerSingleRuleJobDefinition.Ensure(new RuleExecutionParameters
				{
					ClassName = this.RuleType,
					RepairErrorsAutomatically = this.RepairAutomatically,
					RuleListItemUrl = this.RuleItemUrl
				}, this.RuleScope, SPHealthAnalyzer.LookupType(this.RuleService));
			}
			this.Enabled = false;
		}

		// Token: 0x170069BE RID: 27070
		// (get) Token: 0x060162A9 RID: 90793 RVA: 0x0087BF7C File Offset: 0x0087A17C
		protected virtual string RuleItemUrl
		{
			get
			{
				SPHealthRulesList sphealthRulesList = base.List as SPHealthRulesList;
				if (sphealthRulesList != null)
				{
					return sphealthRulesList.GenerateDisplayFormUrlForItem(base.ItemId);
				}
				return (string)base.ListItem["HealthRuleReportLink"];
			}
		}

		// Token: 0x170069BF RID: 27071
		// (get) Token: 0x060162AA RID: 90794 RVA: 0x0087BFBA File Offset: 0x0087A1BA
		protected virtual bool RepairAutomatically
		{
			get
			{
				return (bool)base.ListItem["HealthRuleAutoRepairEnabled"];
			}
		}

		// Token: 0x170069C0 RID: 27072
		// (get) Token: 0x060162AB RID: 90795 RVA: 0x0087BFD1 File Offset: 0x0087A1D1
		protected string RuleType
		{
			get
			{
				return (string)base.ListItem["HealthRuleType"];
			}
		}

		// Token: 0x170069C1 RID: 27073
		// (get) Token: 0x060162AC RID: 90796 RVA: 0x0087BFE8 File Offset: 0x0087A1E8
		protected virtual string RuleService
		{
			get
			{
				return (string)base.ListItem["HealthRuleService"];
			}
		}

		// Token: 0x170069C2 RID: 27074
		// (get) Token: 0x060162AD RID: 90797 RVA: 0x0087BFFF File Offset: 0x0087A1FF
		protected virtual SPHealthCheckScope RuleScope
		{
			get
			{
				return this.ParseScope((string)base.ListItem["HealthRuleScope"]);
			}
		}

		// Token: 0x060162AE RID: 90798 RVA: 0x0087C01C File Offset: 0x0087A21C
		internal SPHealthCheckScope ParseScope(string scopeString)
		{
			if (scopeString.Equals(SPHealthAnalyzer.GetLocalizedScope(SPHealthCheckScope.All), StringComparison.Ordinal))
			{
				return SPHealthCheckScope.All;
			}
			return SPHealthCheckScope.Any;
		}

		// Token: 0x0400E365 RID: 58213
		private string m_command = "Ribbon.ListForm.Display.HealthActions.HealthRuleRunNow";
	}
}
