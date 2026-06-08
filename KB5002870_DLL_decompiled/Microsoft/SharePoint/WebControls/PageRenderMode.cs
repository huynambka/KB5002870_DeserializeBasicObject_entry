using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PageRenderMode : SPControl
{
	private PageRenderModeType renderModeType = PageRenderModeType.MinimalDownload;

	public PageRenderModeType RenderModeType
	{
		get
		{
			return renderModeType;
		}
		set
		{
			renderModeType = value;
		}
	}
}
