using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003358 RID: 13144
	[Phase(1)]
	[ActionBaseType(typeof(SPTimerServiceDatabaseSprocsAction))]
	[Guid("3CB602E7-5019-4E0F-B4FE-A8BDC74F6860")]
	[BackwardsCompatibleSchemaVersion("16.0.0.0")]
	[TargetSchemaVersion("16.0.0.0")]
	[TargetUpgradableObject(typeof(SPTimerServiceDatabase))]
	internal sealed class SPTimerServiceDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009F4E RID: 40782
		// (get) Token: 0x0601ED3D RID: 126269 RVA: 0x00A9D1AC File Offset: 0x00A9B3AC
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath(SPConstant.SqlFileMapping[7]);
			}
		}
	}
}
