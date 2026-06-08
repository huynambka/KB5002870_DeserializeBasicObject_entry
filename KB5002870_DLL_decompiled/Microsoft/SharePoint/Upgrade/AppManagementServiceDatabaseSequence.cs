using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(AppManagementServiceDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.27.0")]
[Guid("d40b0ae0-1511-42d3-a1d3-f2d6dfcfe4d7")]
[Phase(0)]
[TargetSchemaVersion("16.0.6.0")]
[TargetUpgradableObject(typeof(AppManagementServiceDatabase))]
internal sealed class AppManagementServiceDatabaseSequence : SPDatabaseWssSequence
{
	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPAppManagementSqlSchema.Schema15.Copy();

	internal override SqlSchema UpgradedSqlSchema => SPAppManagementSqlSchema.SchemaUpgraded;
}
