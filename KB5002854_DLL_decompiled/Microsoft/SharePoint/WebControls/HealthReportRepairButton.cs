using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using Microsoft.SharePoint.Administration.Health;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class HealthReportRepairButton : HealthReportRunNowButton
{
	private string m_command = "Ribbon.ListForm.Display.HealthActions.HealthReportRepair";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	protected override bool RepairAutomatically => true;

	protected override void InitUI()
	{
		Visible = ComputeVisibility();
		if (Visible)
		{
			if (string.IsNullOrEmpty(base.Text))
			{
				base.Text = SPHttpUtility.NoEncode(SPUtility.GetLocalizedString("$Resources:core,cui_ButListFormDisplayHealthReportRepair;", "core", (uint)Thread.CurrentThread.CurrentUICulture.LCID));
			}
			if (string.IsNullOrEmpty(base.ImageUrl))
			{
				base.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/hlthrpr.png";
			}
			if (string.IsNullOrEmpty(AccessKey))
			{
				AccessKey = SPResource.GetString("HealthAnalyzerButtonTextFixNowAK");
			}
		}
		base.InitUI();
	}

	private bool ComputeVisibility()
	{
		if (Visible)
		{
			string text = base.Item["HealthReportSeverity"] as string;
			if (text.Equals(SPHealthAnalyzer.GetLocalizedSeverity(SPHealthCheckErrorLevel.Success), StringComparison.Ordinal))
			{
				return false;
			}
			if (!(SPHealthAnalyzer.CreateRuleInstanceFromTypeName(base.RuleType) is SPRepairableHealthAnalysisRule))
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
