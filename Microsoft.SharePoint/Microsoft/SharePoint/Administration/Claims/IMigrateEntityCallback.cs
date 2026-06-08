using System;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B1F RID: 6943
	public interface IMigrateEntityCallback
	{
		// Token: 0x0601141F RID: 70687
		SPMigrateEntityCallbackResult ConvertEntity(SPClaimMigrationContext context, SPMigrationEntity entity);
	}
}
