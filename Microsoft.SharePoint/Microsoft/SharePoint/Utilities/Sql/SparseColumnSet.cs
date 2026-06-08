using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CCA RID: 11466
	[Serializable]
	internal class SparseColumnSet : Column
	{
		// Token: 0x0601BCD0 RID: 113872 RVA: 0x009740AD File Offset: 0x009722AD
		public SparseColumnSet(string name)
			: base(name, SqlDbType.Xml, true)
		{
		}

		// Token: 0x0601BCD1 RID: 113873 RVA: 0x009740B9 File Offset: 0x009722B9
		internal override string ToStringWithNoNullNoDefault()
		{
			return base.ToStringWithNoNullNoDefault() + " COLUMN_SET FOR ALL_SPARSE_COLUMNS";
		}

		// Token: 0x0601BCD2 RID: 113874 RVA: 0x009740CB File Offset: 0x009722CB
		public override string ToString()
		{
			return this.ToStringWithNoNullNoDefault();
		}
	}
}
