using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint
{
	// Token: 0x02002725 RID: 10021
	internal class SPScaleOutDatabaseMapEntries
	{
		// Token: 0x0601828D RID: 98957 RVA: 0x0091F37C File Offset: 0x0091D57C
		public SPScaleOutDatabaseMapEntries()
		{
			this.Entries = new List<SPScaleOutDatabaseMapEntry>();
			this.Version = Guid.NewGuid();
			this.CreationTime = DateTime.UtcNow;
		}

		// Token: 0x17007472 RID: 29810
		// (get) Token: 0x0601828E RID: 98958 RVA: 0x0091F3A5 File Offset: 0x0091D5A5
		// (set) Token: 0x0601828F RID: 98959 RVA: 0x0091F3AD File Offset: 0x0091D5AD
		public List<SPScaleOutDatabaseMapEntry> Entries { get; private set; }

		// Token: 0x17007473 RID: 29811
		// (get) Token: 0x06018290 RID: 98960 RVA: 0x0091F3B6 File Offset: 0x0091D5B6
		// (set) Token: 0x06018291 RID: 98961 RVA: 0x0091F3BE File Offset: 0x0091D5BE
		public Guid Version { get; private set; }

		// Token: 0x17007474 RID: 29812
		// (get) Token: 0x06018292 RID: 98962 RVA: 0x0091F3C7 File Offset: 0x0091D5C7
		// (set) Token: 0x06018293 RID: 98963 RVA: 0x0091F3CF File Offset: 0x0091D5CF
		public DateTime CreationTime { get; private set; }
	}
}
