using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(AppManagementServiceDatabaseSprocsAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("6991B02B-4B2D-400B-8D60-5F22F791300C")]
[Phase(1)]
[TargetSchemaVersion("16.0.4.0")]
[TargetUpgradableObject(typeof(AppManagementServiceDatabase))]
internal sealed class AppManagementServiceDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("template\\sql\\appmng.sql");
}
