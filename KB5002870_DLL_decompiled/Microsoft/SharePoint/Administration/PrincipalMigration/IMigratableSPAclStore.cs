using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface IMigratableSPAclStore
{
	IDictionary<Guid, ICollection<string>> GetPrincipalNamesFromExternalAcls(IEnumerable<Guid> tenants, out ICollection<Guid> failedTenants);

	string GetStoreDisplayNameForLogging();

	bool MigrateTenantScopedSPAcls(IEnumerable<Guid> tenants, ISPAclMigrator migrator, out ICollection<Guid> failedTenants);
}
