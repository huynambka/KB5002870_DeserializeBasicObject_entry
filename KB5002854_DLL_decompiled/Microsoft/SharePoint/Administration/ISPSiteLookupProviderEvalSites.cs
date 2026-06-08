using System;
using System.Collections;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPSiteLookupProviderEvalSites
{
	void SetSourceSiteId(Guid siteId, Guid souceSiteId);

	ArrayList LookupEvalSites(SPWebApplication application, Guid siteSubscriptionId);
}
