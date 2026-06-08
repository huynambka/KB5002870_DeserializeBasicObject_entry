using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ToolBarButtonClickEventArgs : EventArgs
{
	private ToolBarButton m_btnClicked;

	public ToolBarButton ButtonClicked => m_btnClicked;

	public ToolBarButtonClickEventArgs(ToolBarButtonClickEventArgs bcea)
		: this(bcea?.ButtonClicked)
	{
	}

	public ToolBarButtonClickEventArgs(ToolBarButton btnClicked)
	{
		m_btnClicked = btnClicked;
	}
}
