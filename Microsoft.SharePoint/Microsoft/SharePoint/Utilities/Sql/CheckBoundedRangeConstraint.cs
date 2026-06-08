using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CBC RID: 11452
	[Serializable]
	internal class CheckBoundedRangeConstraint : CheckConstraint
	{
		// Token: 0x170090F4 RID: 37108
		// (get) Token: 0x0601BC71 RID: 113777 RVA: 0x00972D61 File Offset: 0x00970F61
		public string LowerBound
		{
			get
			{
				return this.m_lowerBound;
			}
		}

		// Token: 0x170090F5 RID: 37109
		// (get) Token: 0x0601BC72 RID: 113778 RVA: 0x00972D69 File Offset: 0x00970F69
		public string UpperBound
		{
			get
			{
				return this.m_upperBound;
			}
		}

		// Token: 0x0601BC73 RID: 113779 RVA: 0x00972D71 File Offset: 0x00970F71
		public CheckBoundedRangeConstraint(string name, Table tbl, string col, string lowerBound, string upperBound)
			: base(name, tbl, col)
		{
			this.m_lowerBound = lowerBound;
			this.m_upperBound = upperBound;
		}

		// Token: 0x170090F6 RID: 37110
		// (get) Token: 0x0601BC74 RID: 113780 RVA: 0x00972D8C File Offset: 0x00970F8C
		public override string Condition
		{
			get
			{
				return string.Concat(new string[]
				{
					"[",
					base.Column.Name,
					"]>=(",
					this.LowerBound,
					") AND [",
					base.Column.Name,
					"]<=(",
					this.UpperBound,
					")"
				});
			}
		}

		// Token: 0x0401745C RID: 95324
		private string m_lowerBound;

		// Token: 0x0401745D RID: 95325
		private string m_upperBound;
	}
}
