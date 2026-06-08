using System.Security.Permissions;
using System.Web;

namespace Microsoft.SharePoint.WebPartPages;

[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
public sealed class DesignerBuilderType
{
	public const string File = "file";

	public const string Date = "date";

	public const string Color = "color";

	public const string Font = "font";

	public const string Picture = "picture";

	public const string String = "string";
}
