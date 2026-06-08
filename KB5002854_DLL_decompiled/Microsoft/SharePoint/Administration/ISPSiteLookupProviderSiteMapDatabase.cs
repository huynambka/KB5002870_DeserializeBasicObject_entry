using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal interface ISPSiteLookupProviderSiteMapDatabase
{
	void RegisterContentDatabase(Guid databaseId, Guid farmId, Guid applicationId);

	void UnregisterContentDatabase(Guid databaseId, Guid farmId, Guid applicationId);

	bool IsContentDatabaseRegistered(Guid databaseId, Guid farmId, Guid applicationId, out Guid foreignFarmId, out Guid foreignApplicationId);

	List<Guid> GetRegisteredContentDatabases(Guid farmId, Guid applicationId);
}
