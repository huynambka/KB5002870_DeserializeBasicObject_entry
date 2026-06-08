using System;

namespace Microsoft.SharePoint.UserCode
{
	// Token: 0x02001F82 RID: 8066
	internal class SPAssemblyMetaDataTableLookup
	{
		// Token: 0x1700600C RID: 24588
		// (get) Token: 0x06013E64 RID: 81508 RVA: 0x007B3C4E File Offset: 0x007B1E4E
		// (set) Token: 0x06013E65 RID: 81509 RVA: 0x007B3C56 File Offset: 0x007B1E56
		public SPAssemblyMetaDataTableId TableId
		{
			get
			{
				return this.tableId;
			}
			set
			{
				this.tableId = value;
			}
		}

		// Token: 0x1700600D RID: 24589
		// (get) Token: 0x06013E66 RID: 81510 RVA: 0x007B3C5F File Offset: 0x007B1E5F
		// (set) Token: 0x06013E67 RID: 81511 RVA: 0x007B3C67 File Offset: 0x007B1E67
		public long Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		// Token: 0x1700600E RID: 24590
		// (get) Token: 0x06013E68 RID: 81512 RVA: 0x007B3C70 File Offset: 0x007B1E70
		public SPAssemblyMetaDataTable Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x06013E69 RID: 81513 RVA: 0x007B3C78 File Offset: 0x007B1E78
		internal SPAssemblyMetaDataTableLookup(SPAssemblyMetaDataTable table)
		{
			this.table = table;
		}

		// Token: 0x0400D0D9 RID: 53465
		private SPAssemblyMetaDataTableId tableId;

		// Token: 0x0400D0DA RID: 53466
		private long index;

		// Token: 0x0400D0DB RID: 53467
		private SPAssemblyMetaDataTable table;
	}
}
