using System;

namespace Microsoft.Office.Audit.Schema
{
	// Token: 0x02000290 RID: 656
	public struct CsvDataInfo
	{
		// Token: 0x06002098 RID: 8344 RVA: 0x001D6ABA File Offset: 0x001D4CBA
		public CsvDataInfo(string name, string data)
		{
			this.Name = name;
			this.Data = data;
		}

		// Token: 0x04001607 RID: 5639
		public readonly string Name;

		// Token: 0x04001608 RID: 5640
		public readonly string Data;
	}
}
