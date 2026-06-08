using System.ComponentModel;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Applications.GroupBoard.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[EditorBrowsable(EditorBrowsableState.Never)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class TimecardLinkButton : SPLinkButton
{
	private SPContext m_renderContext;

	public override SPContext RenderContext
	{
		get
		{
			if (m_renderContext == null)
			{
				TemplateBasedControl parentTemplateBasedControl = TemplateBasedControl.GetParentTemplateBasedControl(this);
				if (parentTemplateBasedControl != null)
				{
					m_renderContext = parentTemplateBasedControl.RenderContext;
				}
				else
				{
					m_renderContext = SPContext.Current;
				}
			}
			return m_renderContext;
		}
		set
		{
			m_renderContext = value;
		}
	}
}
