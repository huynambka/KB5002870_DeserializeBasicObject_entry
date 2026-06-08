using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration
{
	// Token: 0x02001DDD RID: 7645
	internal interface IMigratableSPAclStore
	{
		// Token: 0x06012E16 RID: 77334
		IDictionary<Guid, ICollection<string>> GetPrincipalNamesFromExternalAcls(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants);

		// Token: 0x06012E17 RID: 77335
		string GetStoreDisplayNameForLogging();

		// Token: 0x06012E18 RID: 77336
		bool MigrateTenantScopedSPAcls(IEnumerable<Guid> tenants, ISPAclMigrator migrator, out ICollection<Guid> failedTenants);
	}
}
