using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003356 RID: 13142
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[TargetUpgradableObject(typeof(SPSubscriptionSettingsDatabase))]
	[Guid("F854394B-67FC-4A0C-8DEB-E4A2AA43C31F")]
	[Phase(1)]
	[TargetSchemaVersion("16.0.0.0")]
	[ActionBaseType(typeof(SPSubscriptionSettingsDatabaseSprocsAction))]
	internal sealed class SPSubscriptionSettingsDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009F49 RID: 40777
		// (get) Token: 0x0601ED36 RID: 126262 RVA: 0x00A9D15C File Offset: 0x00A9B35C
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[6]);
			}
		}
	}
}
