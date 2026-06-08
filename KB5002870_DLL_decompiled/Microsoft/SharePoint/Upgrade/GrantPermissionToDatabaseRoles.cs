using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.6.0")]
internal class GrantPermissionToDatabaseRoles : SPGlobalExtensionUpgradeAction
{
	public override string Description => "Grant permission to database roles";

	public override void Upgrade()
	{
		ExecuteSql(string.Format(CultureInfo.InvariantCulture, SPGlobalExtensionSchema.GrantPermissionToDatabaseRolesSqlText));
	}
}
