using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Project.PWA.CommonControls;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[ParseChildren(true)]
[PersistChildren(false)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public class ComparisonItemTemplate : Control
{
	[TemplateContainer(typeof(ComparisonItemTemplateContainer))]
	public ITemplate DefaultTemplate { get; set; }

	[TemplateContainer(typeof(ComparisonItemTemplateContainer))]
	public ITemplate JpnKorTemplate { get; set; }
}
