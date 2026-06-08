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
public sealed class ActivateSolutionItemButton : SolutionItemButton
{
	private string m_command = "Ribbon.ListForm.Display.Solution.ActivateSolution";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	public ActivateSolutionItemButton()
		: base("diidIOActivateSolutionItem", "ACT", SPResource.GetString("ButtonTextActivateSolution"))
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnInit(EventArgs e)
	{
		base.OnInit(e);
		if (SPUtility.ParseBoolean(base.ListItem.Properties["SolutionHasAssemblies"]) && !SPUserCodeService.Local.IsEnabled)
		{
			Enabled = false;
			ToolTip = SPResource.GetString("ActivatingSolutionNotPossibleWhileUserCodeServiceNotRunning");
		}
		if (!IsSandboxedCodeActivationAllowed())
		{
			Enabled = false;
			ToolTip = SPUtility.CreateSandboxCodeActivationCapabilityMessage(asHtml: true);
		}
	}

	protected override void OnClick(EventArgs e)
	{
		ActivateItem();
	}
}
