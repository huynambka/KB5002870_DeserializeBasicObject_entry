using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001667 RID: 5735
	[Serializable]
	public class SPImportMigrationParameters : SPMigrationParameters
	{
		// Token: 0x17004722 RID: 18210
		// (get) Token: 0x0600E8DF RID: 59615 RVA: 0x005B1FD1 File Offset: 0x005B01D1
		// (set) Token: 0x0600E8E0 RID: 59616 RVA: 0x005B1FD9 File Offset: 0x005B01D9
		public Guid WebId { get; set; }

		// Token: 0x17004723 RID: 18211
		// (get) Token: 0x0600E8E1 RID: 59617 RVA: 0x005B1FE2 File Offset: 0x005B01E2
		// (set) Token: 0x0600E8E2 RID: 59618 RVA: 0x005B1FEA File Offset: 0x005B01EA
		public SPMigrationNameConflictBehavior NameConflictBehavior { get; set; }
	}
}
