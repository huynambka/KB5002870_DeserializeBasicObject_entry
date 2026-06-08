using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PWAPartTemplate : Control
{
	private ITemplate _renderTemplate;

	[TemplateContainer(typeof(PWAPartTemplateContainer))]
	public ITemplate Template
	{
		get
		{
			return _renderTemplate;
		}
		set
		{
			_renderTemplate = value;
		}
	}
}
