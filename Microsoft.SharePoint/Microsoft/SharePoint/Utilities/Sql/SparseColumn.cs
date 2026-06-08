using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CC9 RID: 11465
	[Serializable]
	internal class SparseColumn : Column
	{
		// Token: 0x0601BCCD RID: 113869 RVA: 0x00974084 File Offset: 0x00972284
		public SparseColumn(string name, SqlDbType type)
			: base(name, type, true)
		{
		}

		// Token: 0x0601BCCE RID: 113870 RVA: 0x0097408F File Offset: 0x0097228F
		public SparseColumn(string name, SqlDbType type, int size)
			: base(name, type, size, true)
		{
		}

		// Token: 0x0601BCCF RID: 113871 RVA: 0x0097409B File Offset: 0x0097229B
		internal override string ToStringWithNoNullNoDefault()
		{
			return base.ToStringWithNoNullNoDefault() + " SPARSE";
		}
	}
}
