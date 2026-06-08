using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPTimerServiceDatabaseSprocsAction))]
[BackwardsCompatibleSchemaVersion("16.0.0.0")]
[Guid("3CB602E7-5019-4E0F-B4FE-A8BDC74F6860")]
[Phase(1)]
[TargetSchemaVersion("16.0.0.0")]
[TargetUpgradableObject(typeof(SPTimerServiceDatabase))]
internal sealed class SPTimerServiceDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[7]);
}
