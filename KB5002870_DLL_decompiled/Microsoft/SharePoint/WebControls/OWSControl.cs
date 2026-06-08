using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class has been deprecated.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class OWSControl : SPControl
{
	private OWSForm m_parentOWSFrm;

	public OWSForm ParentOWSForm
	{
		get
		{
			if (m_parentOWSFrm != null)
			{
				return m_parentOWSFrm;
			}
			for (Control parent = Parent; parent != null; parent = parent.Parent)
			{
				if (parent is OWSForm)
				{
					m_parentOWSFrm = (OWSForm)parent;
					return m_parentOWSFrm;
				}
			}
			return null;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("OWSControl Control Render"))
		{
			if (ParentOWSForm == null)
			{
				throw new SPException(SPResource.GetString("InvalidOWSControlUse"));
			}
		}
	}
}
