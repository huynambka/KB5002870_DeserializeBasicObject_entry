using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CBA RID: 11450
	[Serializable]
	internal abstract class CheckConstraint
	{
		// Token: 0x170090EE RID: 37102
		// (get) Token: 0x0601BC69 RID: 113769 RVA: 0x00972CB4 File Offset: 0x00970EB4
		public string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170090EF RID: 37103
		// (get) Token: 0x0601BC6A RID: 113770 RVA: 0x00972CBC File Offset: 0x00970EBC
		public Table Table
		{
			get
			{
				return this.m_tbl;
			}
		}

		// Token: 0x170090F0 RID: 37104
		// (get) Token: 0x0601BC6B RID: 113771 RVA: 0x00972CC4 File Offset: 0x00970EC4
		public Column Column
		{
			get
			{
				return this.m_col;
			}
		}

		// Token: 0x0601BC6C RID: 113772 RVA: 0x00972CCC File Offset: 0x00970ECC
		public CheckConstraint(string name, Table tbl, string col)
		{
			this.m_name = name;
			this.m_tbl = tbl;
			this.m_col = tbl.LookupLogicalColumns(col);
		}

		// Token: 0x170090F1 RID: 37105
		// (get) Token: 0x0601BC6D RID: 113773
		public abstract string Condition { get; }

		// Token: 0x04017458 RID: 95320
		private string m_name;

		// Token: 0x04017459 RID: 95321
		private Table m_tbl;

		// Token: 0x0401745A RID: 95322
		private Column m_col;
	}
}
