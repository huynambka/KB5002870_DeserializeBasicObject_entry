using System;
using System.Data;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CCB RID: 11467
	[Serializable]
	internal class CollatedColumn : Column
	{
		// Token: 0x0601BCD3 RID: 113875 RVA: 0x009740D3 File Offset: 0x009722D3
		public CollatedColumn(string name, SqlDbType type, int size, string collation, bool nullable)
			: base(name, type, size, nullable, null)
		{
			this.m_coll = collation;
		}

		// Token: 0x0601BCD4 RID: 113876 RVA: 0x009740E9 File Offset: 0x009722E9
		internal override string ToStringWithNoNullNoDefault()
		{
			return base.ToStringWithNoNullNoDefault() + " COLLATE " + this.m_coll;
		}

		// Token: 0x04017494 RID: 95380
		private string m_coll;
	}
}
