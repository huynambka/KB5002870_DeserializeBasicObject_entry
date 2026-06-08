using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExternalApplicationRegistrationInformation
{
	public string Description { get; set; }

	public string HyperlinkUrl { get; set; }

	public string HyperlinkText { get; set; }

	public int DialogWidth { get; set; }

	public int DialogHeight { get; set; }
}
