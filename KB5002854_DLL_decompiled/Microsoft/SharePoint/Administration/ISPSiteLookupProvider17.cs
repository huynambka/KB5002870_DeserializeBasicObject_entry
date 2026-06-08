using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface ISPSiteLookupProvider17
{
	List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites);

	List<Guid> GetSiteInfoDatabases(SPWebApplication wa, string strPathLike, Guid? siteSubscriptionId, bool? bHostHeader, SPHostHeaderSiteUriScheme? uriScheme, Guid dbIdStart, Guid siteIdStart, bool bIncludeDeletedSites, string strExcludePathLike, bool? bHostHeaderExcludePath, SPHostHeaderSiteUriScheme? uriSchemeExcludePath);
}
