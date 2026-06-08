using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal class SPPageComponent : WebControl
{
	private string m_id;

	private SPContext m_renderContext;

	public virtual string Id
	{
		get
		{
			return m_id;
		}
		internal set
		{
			m_id = value;
		}
	}

	public SPContext RenderContext
	{
		get
		{
			if (m_renderContext == null)
			{
				return SPContext.Current;
			}
			return m_renderContext;
		}
		set
		{
			m_renderContext = value;
		}
	}

	public SPPageComponent(string id)
	{
		m_id = id;
	}

	public void RenderOutput(HtmlTextWriter output)
	{
		Render(output);
	}
}
