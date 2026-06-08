using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Claims;

internal sealed class SPClaimMigrationForTenantGroupsConfiguration : SPFormsClaimMigrationConfiguration
{
	public SPClaimMigrationForTenantGroupsConfiguration(HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
		: base("membership", "rolemanager", null, sourceEntitiesToSkip, entityMappingData)
	{
	}
}
