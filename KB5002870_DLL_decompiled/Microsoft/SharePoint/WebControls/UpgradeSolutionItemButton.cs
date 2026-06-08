using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class UpgradeSolutionItemButton : SolutionItemButton
{
	private string m_command = "Ribbon.ListForm.Display.Solution.UpgradeSolution";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	public UpgradeSolutionItemButton()
		: base("diidIOUpgradeSolutionItem", "UPG", SPResource.GetString("ButtonTextUpgradeSolution"))
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]) && !SPUserCodeService.Local.IsEnabled)
		{
			Enabled = false;
			ToolTip = SPResource.GetString("UpgradingSolutionNotPossibleWhileUserCodeServiceNotRunning");
		}
		if (!IsSandboxedCodeActivationAllowed())
		{
			Enabled = false;
			ToolTip = SPUtility.CreateSandboxCodeActivationCapabilityMessage(asHtml: true);
		}
	}

	protected override void OnClick(EventArgs e)
	{
		if (!SPUserCodeService.Local.IsEnabled && base.ListItem != null)
		{
			string text = base.ListItem["SolutionId"] as string;
			if (!string.IsNullOrEmpty(text))
			{
				Guid solutionId = new Guid(text);
				SPUserSolutionCollection solutions = base.ListItem.Web.Site.Solutions;
				if (solutions != null)
				{
					SPUserSolution sPUserSolution = solutions[solutionId];
					if (sPUserSolution != null && sPUserSolution.HasAssemblies)
					{
						throw new InvalidOperationException(SPResource.GetString("ActivatingSolutionFailedUserCodeServiceNotRunning"));
					}
				}
			}
		}
		ActivateItem();
	}
}
