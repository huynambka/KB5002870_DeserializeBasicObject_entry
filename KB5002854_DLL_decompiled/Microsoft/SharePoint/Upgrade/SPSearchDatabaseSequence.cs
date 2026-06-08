using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSearchDatabaseAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(SPSearchDatabaseExtension))]
[Guid("4868d461-1977-4c60-b0a6-8bb7670833cf")]
[Phase(0)]
[TargetSchemaVersion("16.0.25.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class SPSearchDatabaseSequence : SPContentDatabaseExtensionUpgradeSequence, ISchemaVersioned
{
	protected override Type ExtensionType => typeof(SPSearchDatabaseExtension);

	internal override SqlSchema BaseSqlSchema => (SqlSchema)SPSearchDatabaseSchema.Schema15.Copy();

	internal override SqlSchema UpgradedSqlSchema => SPSearchDatabaseSchema.SchemaUpgraded;
}
