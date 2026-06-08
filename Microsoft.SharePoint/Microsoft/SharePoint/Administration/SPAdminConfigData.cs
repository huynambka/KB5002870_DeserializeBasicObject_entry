using System;
using System.Runtime.InteropServices;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000710 RID: 1808
	[Guid("964d53ed-526d-4356-b215-af63d967fdd6")]
	internal sealed class SPAdminConfigData : SPPersistedObject
	{
		// Token: 0x06004674 RID: 18036 RVA: 0x0022D427 File Offset: 0x0022B627
		public SPAdminConfigData()
		{
		}

		// Token: 0x06004675 RID: 18037 RVA: 0x0022D42F File Offset: 0x0022B62F
		public SPAdminConfigData(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x04002C9A RID: 11418
		[Persisted]
		public bool IsUpgrade;

		// Token: 0x04002C9B RID: 11419
		[Persisted]
		public Guid JobId;

		// Token: 0x04002C9C RID: 11420
		[Persisted]
		public string Results;

		// Token: 0x04002C9D RID: 11421
		[Persisted]
		public string ScenarioState;

		// Token: 0x04002C9E RID: 11422
		[Persisted]
		public string SiteName;

		// Token: 0x04002C9F RID: 11423
		[Persisted]
		public string SiteURL;
	}
}
