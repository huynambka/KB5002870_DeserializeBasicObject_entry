using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FB8 RID: 8120
	public class LogTableSchema<T>
	{
		// Token: 0x060140AD RID: 82093 RVA: 0x007C39A2 File Offset: 0x007C1BA2
		public LogTableSchema(string columnName, Func<T, string> getter)
		{
			this.ColumnName = columnName;
			this.Getter = getter;
		}

		// Token: 0x17006075 RID: 24693
		// (get) Token: 0x060140AE RID: 82094 RVA: 0x007C39B8 File Offset: 0x007C1BB8
		// (set) Token: 0x060140AF RID: 82095 RVA: 0x007C39C0 File Offset: 0x007C1BC0
		public string ColumnName { get; private set; }

		// Token: 0x17006076 RID: 24694
		// (get) Token: 0x060140B0 RID: 82096 RVA: 0x007C39C9 File Offset: 0x007C1BC9
		// (set) Token: 0x060140B1 RID: 82097 RVA: 0x007C39D1 File Offset: 0x007C1BD1
		public Func<T, string> Getter { get; private set; }
	}
}
