using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.WebParts;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class PWAPartTemplateContainer : Control, INamingContainer
{
	private PWAPart _webpart;

	public object WebPart => _webpart;

	public PWAPartTemplateContainer(PWAPart webpart)
	{
		_webpart = webpart;
	}
}
