using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface ISPUserEnumerator
{
	IEnumerable<SPUser> GetSiteUsers(SPSite site);
}
