using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.Project;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SuggestedTag
{
	public bool IsRejected { get; set; }

	public string Tag { get; set; }
}
