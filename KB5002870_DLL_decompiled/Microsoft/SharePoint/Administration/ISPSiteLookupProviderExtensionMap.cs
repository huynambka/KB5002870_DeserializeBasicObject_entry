using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISPSiteLookupProviderExtensionMap
{
	Dictionary<Guid, int> GetExtensionMap(Guid siteSubscriptionId);

	Dictionary<Guid, int> GetAllExtensionMap(int mapValueMask);

	void SetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue);

	void RestoreExtensionMap(Dictionary<Guid, int> extensionMapEntries, Guid databaseId, int extensionMapValue, int countRootSiteCollection);

	void ResetExtensionMap(Guid siteSubscriptionId, Guid databaseId, int mapValue);

	Guid GetDefaultExtensionDataHost(Guid siteSubscriptionId);
}
