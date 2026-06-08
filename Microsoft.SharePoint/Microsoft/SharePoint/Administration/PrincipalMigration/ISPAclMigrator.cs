using System;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DC8 RID: 7624
	internal interface ISPAclMigrator
	{
		// Token: 0x06012D53 RID: 77139
		bool TryMigrateAcl<T>(Guid tenantSiteSubscriptionId, SPAcl<T> acl);
	}
}
