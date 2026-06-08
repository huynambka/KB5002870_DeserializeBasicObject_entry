using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B29 RID: 6953
	internal sealed class SPClaimMigrationForTenantGroupsConfiguration : SPFormsClaimMigrationConfiguration
	{
		// Token: 0x0601148E RID: 70798 RVA: 0x006B78A5 File Offset: 0x006B5AA5
		public SPClaimMigrationForTenantGroupsConfiguration(HashSet<string> sourceEntitiesToSkip, Dictionary<string, SPMigrationMappingData> entityMappingData)
			: base("membership", "rolemanager", null, sourceEntitiesToSkip, entityMappingData)
		{
		}
	}
}
