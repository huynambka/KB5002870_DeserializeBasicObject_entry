using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSubscriptionSettingsDatabaseSprocsAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("F854394B-67FC-4A0C-8DEB-E4A2AA43C31F")]
[Phase(1)]
[TargetSchemaVersion("16.0.0.0")]
[TargetUpgradableObject(typeof(SPSubscriptionSettingsDatabase))]
internal sealed class SPSubscriptionSettingsDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
{
	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[6]);
}
