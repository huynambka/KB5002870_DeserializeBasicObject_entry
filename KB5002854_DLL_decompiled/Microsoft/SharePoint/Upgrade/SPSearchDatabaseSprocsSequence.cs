using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSearchDatabaseActionSprocs))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(SPSearchDatabaseExtension))]
[Guid("79288d52-5c5d-48a7-9fdd-a10131b9e3bf")]
[Phase(0)]
[TargetSchemaVersion("16.0.0.30")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class SPSearchDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("template\\sql\\spsearch.sql");

	protected override string SchemaName => "spsearch";

	public static Type GetContentDatabaseExtensionType()
	{
		return typeof(SPSearchDatabaseExtension);
	}
}
