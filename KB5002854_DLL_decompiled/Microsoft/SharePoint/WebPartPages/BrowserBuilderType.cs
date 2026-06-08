using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class BrowserBuilderType
{
	public const string NoBuilder = "MSO_NoBuilder";

	public const string Dynamic = "MSO_DynamicBuilder";
}
