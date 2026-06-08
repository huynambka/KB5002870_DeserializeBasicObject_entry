using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000650 RID: 1616
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal interface ISPSiteLookupProviderSiteMapDatabase
	{
		// Token: 0x06003FED RID: 16365
		void RegisterContentDatabase(Guid databaseId, Guid farmId, Guid applicationId);

		// Token: 0x06003FEE RID: 16366
		void UnregisterContentDatabase(Guid databaseId, Guid farmId, Guid applicationId);

		// Token: 0x06003FEF RID: 16367
		bool IsContentDatabaseRegistered(Guid databaseId, Guid farmId, Guid applicationId, out Guid foreignFarmId, out Guid foreignApplicationId);

		// Token: 0x06003FF0 RID: 16368
		List<Guid> GetRegisteredContentDatabases(Guid farmId, Guid applicationId);
	}
}
