using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CBE RID: 11454
	[Serializable]
	internal class CheckNotEqualConstraint : CheckConstraint
	{
		// Token: 0x170090F9 RID: 37113
		// (get) Token: 0x0601BC78 RID: 113784 RVA: 0x00972E3A File Offset: 0x0097103A
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0601BC79 RID: 113785 RVA: 0x00972E42 File Offset: 0x00971042
		public CheckNotEqualConstraint(string name, Table tbl, string col, string value)
			: base(name, tbl, col)
		{
			this.m_value = value;
		}

		// Token: 0x170090FA RID: 37114
		// (get) Token: 0x0601BC7A RID: 113786 RVA: 0x00972E55 File Offset: 0x00971055
		public override string Condition
		{
			get
			{
				return "[" + base.Column.Name + "] <> " + this.Value;
			}
		}

		// Token: 0x0401745F RID: 95327
		private string m_value;
	}
}
