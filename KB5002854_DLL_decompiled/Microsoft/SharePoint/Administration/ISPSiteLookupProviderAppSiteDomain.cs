using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISPSiteLookupProviderAppSiteDomain
{
	List<SPSiteUrl> SetAppSiteDomainPrefix(Guid siteId, string subscriptionName, bool overwrite, string appSiteDomainIdToUse, out string newAppSiteDomainId);

	string CreateNewAppSiteDomainIds(int count, string subscriptionName);
}
