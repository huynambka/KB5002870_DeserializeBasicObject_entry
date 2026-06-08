using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CBB RID: 11451
	[Serializable]
	internal class CheckSetConstraint : CheckConstraint
	{
		// Token: 0x170090F2 RID: 37106
		// (get) Token: 0x0601BC6E RID: 113774 RVA: 0x00972CEF File Offset: 0x00970EEF
		public string ValidExpressionsCsv
		{
			get
			{
				return this.m_validExpsCsv;
			}
		}

		// Token: 0x0601BC6F RID: 113775 RVA: 0x00972CF7 File Offset: 0x00970EF7
		public CheckSetConstraint(Table tbl, string col, string[] validValues)
			: base("", tbl, col)
		{
			this.m_validExpsCsv = SqlSchema.ArrayToDelimitedString(validValues, ",");
		}

		// Token: 0x170090F3 RID: 37107
		// (get) Token: 0x0601BC70 RID: 113776 RVA: 0x00972D18 File Offset: 0x00970F18
		public override string Condition
		{
			get
			{
				return string.Concat(new string[]
				{
					"[",
					base.Column.Name,
					"] NOT IN (",
					this.ValidExpressionsCsv,
					")"
				});
			}
		}

		// Token: 0x0401745B RID: 95323
		private string m_validExpsCsv;
	}
}
