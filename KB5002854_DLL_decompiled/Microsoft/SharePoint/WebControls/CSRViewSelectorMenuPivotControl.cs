using System;
using System.Collections;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class CSRViewSelectorMenuPivotControl : ViewSelectorMenu
{
	private bool m_optionsSet;

	private ClientPivotControl m_pivotControl;

	internal ClientPivotControl PivotControl => m_pivotControl;

	internal ArrayList ViewPivotOptions
	{
		get
		{
			EnsureViewOptions();
			return PivotControl.AllOptions;
		}
	}

	public CSRViewSelectorMenuPivotControl()
	{
		m_pivotControl = new ClientPivotControl();
	}

	private void EnsureViewOptions()
	{
		if (m_optionsSet)
		{
			return;
		}
		EnsureChildControls();
		if (base.MenuTemplateControl != null)
		{
			ControlCollection controls = base.MenuTemplateControl.Controls;
			foreach (Control item in controls)
			{
				if (item is MenuItemTemplate menuItemTemplate)
				{
					if (!menuItemTemplate.MenuItemTemplateHidden)
					{
						ClientPivotControlMenuOption clientPivotControlMenuOption = new ClientPivotControlMenuOption();
						clientPivotControlMenuOption.DisplayText = menuItemTemplate.Text;
						clientPivotControlMenuOption.Description = menuItemTemplate.Description;
						clientPivotControlMenuOption.OnClickAction = menuItemTemplate.ClientOnClickScript;
						if (!string.IsNullOrEmpty(menuItemTemplate.ImageUrl))
						{
							clientPivotControlMenuOption.ImageUrl = new Uri(menuItemTemplate.ImageUrl, UriKind.Relative);
						}
						PivotControl.AddMenuOption(clientPivotControlMenuOption);
					}
				}
				else if (item is MenuSeparatorTemplate)
				{
					PivotControl.AddMenuSeparator();
				}
			}
		}
		m_optionsSet = true;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
	}
}
