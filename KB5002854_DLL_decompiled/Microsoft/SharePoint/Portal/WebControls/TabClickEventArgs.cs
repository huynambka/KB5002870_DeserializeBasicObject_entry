using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.WebControls;

[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class TabClickEventArgs : EventArgs
{
	private Tab m_tabClicked;

	public Tab TabClicked => m_tabClicked;

	public TabClickEventArgs(TabClickEventArgs tcea)
		: this(tcea?.TabClicked)
	{
	}

	public TabClickEventArgs(Tab tabClicked)
	{
		m_tabClicked = tabClicked;
	}
}
