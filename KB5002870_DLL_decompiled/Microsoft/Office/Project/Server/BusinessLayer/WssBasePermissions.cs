using Microsoft.SharePoint;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class WssBasePermissions
{
	public const SPBasePermissions AdminPerms = (SPBasePermissions)9223372036854775807uL;

	public const SPBasePermissions ProjectManagerPerms = (SPBasePermissions)1856489069567uL;

	public const SPBasePermissions TeamMemberPerms = (SPBasePermissions)1856432706303uL;

	public const SPBasePermissions ReaderPerms = (SPBasePermissions)756048662625uL;
}
