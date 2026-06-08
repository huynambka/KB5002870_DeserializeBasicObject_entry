using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000944 RID: 2372
	internal class SPMigrationXSiteJobDefinition : SPMigrationJobDefinition
	{
		// Token: 0x0600629B RID: 25243 RVA: 0x002E5945 File Offset: 0x002E3B45
		public SPMigrationXSiteJobDefinition()
		{
		}

		// Token: 0x0600629C RID: 25244 RVA: 0x002E594D File Offset: 0x002E3B4D
		public SPMigrationXSiteJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}
	}
}
