using System;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface IMigrationSPSiteProcessor
{
	bool TryProcessSPSiteForMigration(SPContentDatabase database, SPSite site, out Exception migrationException);
}
