using System;
using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class DeactivateSolutionItemButton : SolutionItemButton
{
	private string m_command = "Ribbon.ListForm.Display.Solution.DeactivateSolution";

	[Category("Behavior")]
	[DefaultValue("")]
	public override string RibbonCommand => m_command;

	public DeactivateSolutionItemButton()
		: base("diidIODeactivateSolutionItem", "DEA", SPResource.GetString("ButtonTextDeactivateSolution"))
	{
	}

	protected override void OnClick(EventArgs e)
	{
		DeactivateItem();
	}
}
