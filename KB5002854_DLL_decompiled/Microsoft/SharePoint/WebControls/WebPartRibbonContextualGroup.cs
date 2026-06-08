using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class WebPartRibbonContextualGroup
{
	public string Id { get; set; }

	public string VisibilityContext { get; set; }

	public string Command { get; set; }
}
