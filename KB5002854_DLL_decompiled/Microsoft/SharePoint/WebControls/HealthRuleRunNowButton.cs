using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HealthRuleRunNowButton : FormButton
{
	private string m_command = "Ribbon.ListForm.Display.HealthActions.HealthRuleRunNow";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	protected virtual string RuleItemUrl
	{
		get
		{
			if (base.List is SPHealthRulesList sPHealthRulesList)
			{
				return sPHealthRulesList.GenerateDisplayFormUrlForItem(base.ItemId);
			}
			return (string)base.ListItem["HealthRuleReportLink"];
		}
	}

	protected virtual bool RepairAutomatically => (bool)base.ListItem["HealthRuleAutoRepairEnabled"];

	protected string RuleType => (string)base.ListItem["HealthRuleType"];

	protected virtual string RuleService => (string)base.ListItem["HealthRuleService"];

	protected virtual SPHealthCheckScope RuleScope => ParseScope((string)base.ListItem["HealthRuleScope"]);

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		Enabled = !TimerJobExists();
		if (Enabled)
		{
			base.OnClientClick = Page.ClientScript.GetPostBackClientHyperlink(this, string.Empty);
		}
		InitUI();
	}

	protected virtual void InitUI()
	{
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPUtility.GetLocalizedString("$Resources:core,cui_ButListFormDisplayHealthRuleRunNow;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/hlthrun.png";
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("HealthAnalyzerButtonTextRunNowAK");
			}
		}
		base.PermissionContext = PermissionContext.CurrentSite;
		base.PermissionMode = PermissionMode.Any;
		if (base.Permissions == SPBasePermissions.EmptyMask)
		{
			base.Permissions = SPBasePermissions.ViewListItems;
		}
	}

	protected bool TimerJobExists()
	{
		return SPHealthAnalyzerSingleRuleJobDefinition.JobExistsForRule(RuleType);
	}

	protected override void OnClick(EventArgs e)
	{
		base.OnClick(e);
		if (TimerJobExists())
		{
			ULS.SendTraceTag(946239336u, ULSCat.msoulscat_WSS_Health, ULSTraceLevel.Medium, "The rule of type {0} will not be run on demand because another on-demand job for the rule already exists.", RuleType);
		}
		else
		{
			RuleExecutionParameters ruleExecutionParameters = new RuleExecutionParameters();
			ruleExecutionParameters.ClassName = RuleType;
			ruleExecutionParameters.RepairErrorsAutomatically = RepairAutomatically;
			ruleExecutionParameters.RuleListItemUrl = RuleItemUrl;
			SPHealthAnalyzerSingleRuleJobDefinition.Ensure(ruleExecutionParameters, RuleScope, SPHealthAnalyzer.LookupType(RuleService));
		}
		Enabled = false;
	}

	internal SPHealthCheckScope ParseScope(string scopeString)
	{
		if (scopeString.Equals(SPHealthAnalyzer.GetLocalizedScope(SPHealthCheckScope.All), StringComparison.Ordinal))
		{
			return SPHealthCheckScope.All;
		}
		return SPHealthCheckScope.Any;
	}
}
