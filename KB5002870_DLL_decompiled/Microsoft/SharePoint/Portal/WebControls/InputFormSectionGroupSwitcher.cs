using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(ChildrenAsProperties = false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class InputFormSectionGroupSwitcher : Control
{
	public string BackButton = string.Empty;

	public string NextButton = string.Empty;

	public string Selected
	{
		get
		{
			object obj = ViewState["Selected"];
			if (obj == null)
			{
				return string.Empty;
			}
			return (string)obj;
		}
		set
		{
			ViewState["Selected"] = value;
		}
	}

	public bool MoveSelection(GroupSwitcherNavigationDirection dirToMove)
	{
		ControlCollection controls = Controls;
		int count = controls.Count;
		bool flag = false;
		InputFormSectionGroup inputFormSectionGroup = null;
		InputFormSectionGroup inputFormSectionGroup2 = null;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			if (!(controls[i] is InputFormSectionGroup { Active: not false } inputFormSectionGroup3))
			{
				continue;
			}
			if (flag && dirToMove == GroupSwitcherNavigationDirection.Next)
			{
				Selected = inputFormSectionGroup3.ID;
				return false;
			}
			if (inputFormSectionGroup3.ID == Selected)
			{
				if (dirToMove == GroupSwitcherNavigationDirection.Back && inputFormSectionGroup != null)
				{
					Selected = inputFormSectionGroup.ID;
					return false;
				}
				flag = true;
			}
			else
			{
				flag = false;
			}
			inputFormSectionGroup = inputFormSectionGroup3;
		}
		return true;
	}

	protected override void OnPreRender(EventArgs ea)
	{
		ControlCollection controls = Controls;
		int count = controls.Count;
		Control control = null;
		InputFormSectionGroup inputFormSectionGroup = null;
		InputFormSectionGroup inputFormSectionGroup2 = null;
		InputFormSectionGroup inputFormSectionGroup3 = null;
		InputFormSectionGroup inputFormSectionGroup4 = null;
		for (int i = 0; i < count; i = checked(i + 1))
		{
			control = controls[i];
			if (!(control is InputFormSectionGroup inputFormSectionGroup5))
			{
				control.Visible = false;
				continue;
			}
			if (!inputFormSectionGroup5.Active)
			{
				inputFormSectionGroup5.Visible = false;
				continue;
			}
			if (inputFormSectionGroup == null)
			{
				inputFormSectionGroup = inputFormSectionGroup5;
			}
			if (inputFormSectionGroup5.ID == Selected)
			{
				control.Visible = true;
				inputFormSectionGroup2 = inputFormSectionGroup5;
			}
			else
			{
				control.Visible = false;
			}
			inputFormSectionGroup3 = inputFormSectionGroup5;
		}
		InputFormSectionGroup inputFormSectionGroup6 = inputFormSectionGroup3;
		InputFormButtonAtBottomWizardBackNext inputFormButtonAtBottomWizardBackNext = null;
		if (BackButton != null && BackButton.Length > 0)
		{
			inputFormButtonAtBottomWizardBackNext = FindControl(BackButton) as InputFormButtonAtBottomWizardBackNext;
		}
		InputFormButtonAtBottomWizardBackNext inputFormButtonAtBottomWizardBackNext2 = null;
		if (NextButton != null && NextButton.Length > 0)
		{
			inputFormButtonAtBottomWizardBackNext2 = FindControl(NextButton) as InputFormButtonAtBottomWizardBackNext;
		}
		if (inputFormSectionGroup == inputFormSectionGroup6)
		{
			if (inputFormButtonAtBottomWizardBackNext != null)
			{
				inputFormButtonAtBottomWizardBackNext.Text = inputFormButtonAtBottomWizardBackNext.LastGroupText;
				inputFormButtonAtBottomWizardBackNext.Enabled = false;
			}
			if (inputFormButtonAtBottomWizardBackNext2 != null)
			{
				inputFormButtonAtBottomWizardBackNext2.Text = inputFormButtonAtBottomWizardBackNext2.LastGroupText;
			}
		}
		else if (inputFormSectionGroup == inputFormSectionGroup2)
		{
			if (inputFormButtonAtBottomWizardBackNext != null)
			{
				inputFormButtonAtBottomWizardBackNext.Text = inputFormButtonAtBottomWizardBackNext.FirstGroupText;
				inputFormButtonAtBottomWizardBackNext.Enabled = false;
			}
			if (inputFormButtonAtBottomWizardBackNext2 != null)
			{
				inputFormButtonAtBottomWizardBackNext2.Text = inputFormButtonAtBottomWizardBackNext2.FirstGroupText;
			}
		}
		else if (inputFormSectionGroup6 == inputFormSectionGroup2)
		{
			if (inputFormButtonAtBottomWizardBackNext != null)
			{
				inputFormButtonAtBottomWizardBackNext.Text = inputFormButtonAtBottomWizardBackNext.LastGroupText;
				inputFormButtonAtBottomWizardBackNext.Enabled = true;
			}
			if (inputFormButtonAtBottomWizardBackNext2 != null)
			{
				inputFormButtonAtBottomWizardBackNext2.Text = inputFormButtonAtBottomWizardBackNext2.LastGroupText;
			}
		}
		else
		{
			if (inputFormButtonAtBottomWizardBackNext != null)
			{
				inputFormButtonAtBottomWizardBackNext.Text = inputFormButtonAtBottomWizardBackNext.MiddleGroupText;
				inputFormButtonAtBottomWizardBackNext.Enabled = true;
			}
			if (inputFormButtonAtBottomWizardBackNext2 != null)
			{
				inputFormButtonAtBottomWizardBackNext2.Text = inputFormButtonAtBottomWizardBackNext2.MiddleGroupText;
			}
		}
		base.OnPreRender(ea);
	}

	protected override void Render(HtmlTextWriter output)
	{
		base.Render(output);
	}
}
