using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class RenderingTemplate : Control
{
	private ITemplate m_renderTemplate;

	[PersistenceMode(PersistenceMode.InnerProperty)]
	[TemplateContainer(typeof(RenderingTemplateContainer))]
	public ITemplate Template
	{
		get
		{
			return m_renderTemplate;
		}
		set
		{
			m_renderTemplate = value;
		}
	}
}
