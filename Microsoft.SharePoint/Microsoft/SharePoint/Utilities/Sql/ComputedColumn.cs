using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC7 RID: 11463
	[Serializable]
	internal class ComputedColumn : Column
	{
		// Token: 0x17009115 RID: 37141
		// (get) Token: 0x0601BCC6 RID: 113862 RVA: 0x00973FFF File Offset: 0x009721FF
		// (set) Token: 0x0601BCC7 RID: 113863 RVA: 0x00974007 File Offset: 0x00972207
		public string Formula { get; set; }

		// Token: 0x0601BCC8 RID: 113864 RVA: 0x00974010 File Offset: 0x00972210
		public ComputedColumn(string name, string expression)
			: base(name, SqlDbType.Udt, 0, false, null)
		{
			this.Formula = expression;
		}

		// Token: 0x0601BCC9 RID: 113865 RVA: 0x00974025 File Offset: 0x00972225
		public override string ToString()
		{
			return "[" + base.Name + "] AS " + this.Formula;
		}
	}
}
