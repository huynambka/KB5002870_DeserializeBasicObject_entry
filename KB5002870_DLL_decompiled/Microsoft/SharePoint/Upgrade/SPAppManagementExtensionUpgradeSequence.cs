using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPAppManagementExtensionUpgradeAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(SPAppManagementExtension))]
[Guid("46B326E0-8841-4541-966C-90FB1BE346BE")]
[Phase(101)]
[TargetSchemaVersion("16.0.2.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal class SPAppManagementExtensionUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence, ISchemaVersioned
{
	protected override Type ExtensionType => typeof(SPAppManagementExtension);

	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPAppManagementDatabaseExtensionSchema.BuildBaseMinDbSchema().Copy();
}
