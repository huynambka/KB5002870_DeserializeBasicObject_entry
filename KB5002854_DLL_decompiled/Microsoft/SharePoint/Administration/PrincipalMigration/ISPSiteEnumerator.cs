using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface ISPSiteEnumerator
{
	IEnumerable<SPSite> GetSitesToMigrate(SPContentDatabase contentDatabase);
}
