using System;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DDA RID: 7642
	internal interface IMigrationSPSiteProcessor
	{
		// Token: 0x06012E0E RID: 77326
		bool TryProcessSPSiteForMigration(SPContentDatabase database, SPSite site, out Exception migrationException);
	}
}
