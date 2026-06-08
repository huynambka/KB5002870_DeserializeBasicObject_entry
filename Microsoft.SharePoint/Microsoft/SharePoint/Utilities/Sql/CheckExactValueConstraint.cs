using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CBD RID: 11453
	[Serializable]
	internal class CheckExactValueConstraint : CheckConstraint
	{
		// Token: 0x170090F7 RID: 37111
		// (get) Token: 0x0601BC75 RID: 113781 RVA: 0x00972DFD File Offset: 0x00970FFD
		public string Value
		{
			get
			{
				return this.m_value;
			}
		}

		// Token: 0x0601BC76 RID: 113782 RVA: 0x00972E05 File Offset: 0x00971005
		public CheckExactValueConstraint(string name, Table tbl, string col, string value)
			: base(name, tbl, col)
		{
			this.m_value = value;
		}

		// Token: 0x170090F8 RID: 37112
		// (get) Token: 0x0601BC77 RID: 113783 RVA: 0x00972E18 File Offset: 0x00971018
		public override string Condition
		{
			get
			{
				return "[" + base.Column.Name + "] = " + this.Value;
			}
		}

		// Token: 0x0401745E RID: 95326
		private string m_value;
	}
}
