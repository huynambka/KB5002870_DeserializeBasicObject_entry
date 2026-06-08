using System;

namespace Microsoft.SharePoint.Administration.PrincipalMigration;

internal interface ISPAclMigrator
{
	bool TryMigrateAcl<T>(Guid tenantSiteSubscriptionId, SPAcl<T> acl);
}
