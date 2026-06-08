using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003335 RID: 13109
	[ActionBaseType(typeof(AppManagementServiceDatabaseSprocsAction))]
	[TargetSchemaVersion("16.0.4.0")]
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[TargetUpgradableObject(typeof(AppManagementServiceDatabase))]
	[Guid("6991B02B-4B2D-400B-8D60-5F22F791300C")]
	[Phase(1)]
	internal sealed class AppManagementServiceDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009EE9 RID: 40681
		// (get) Token: 0x0601EC70 RID: 126064 RVA: 0x00A9917B File Offset: 0x00A9737B
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("template\\sql\\appmng.sql");
			}
		}
	}
}
