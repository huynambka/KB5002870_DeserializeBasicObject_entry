using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPGlobalExtensionUpgradeAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("51a10866-84fa-4a60-b6b4-282ff1b9372c")]
[Phase(2)]
[TargetSchemaVersion("16.0.8.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal class SPGlobalExtensionUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence
{
	internal override SqlSchema BaseSqlSchema => SPGlobalExtensionSchema.BuildBaseSchema();

	internal override SqlSchema UpgradedSqlSchema => SPGlobalExtensionSchema.BuildSchemaLatest(null);

	protected override Type ExtensionType => typeof(SPGlobalExtension);
}
