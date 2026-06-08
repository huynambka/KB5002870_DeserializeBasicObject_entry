using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class StopEventReceiver
{
	private bool m_fStopped;

	protected bool Stopped
	{
		get
		{
			return m_fStopped;
		}
		set
		{
			m_fStopped = value;
		}
	}

	internal void StopEventHandlerMethod(object sender, EventArgs args)
	{
		m_fStopped = true;
	}
}
