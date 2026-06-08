using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CDF RID: 11487
	[Serializable]
	internal class ConstantGTRestriction : Restriction
	{
		// Token: 0x1700911A RID: 37146
		// (get) Token: 0x0601BD00 RID: 113920 RVA: 0x009747E9 File Offset: 0x009729E9
		public string Constant
		{
			get
			{
				return this.m_constant;
			}
		}

		// Token: 0x0601BD01 RID: 113921 RVA: 0x009747F1 File Offset: 0x009729F1
		public ConstantGTRestriction(string column, string constant)
			: base(column)
		{
			this.m_constant = constant;
		}

		// Token: 0x0601BD02 RID: 113922 RVA: 0x00974801 File Offset: 0x00972A01
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BD03 RID: 113923 RVA: 0x00974804 File Offset: 0x00972A04
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || column.Nullable)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.ParamName);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} > {1}", new object[] { base.ParamName, this.Constant });
		}

		// Token: 0x040174A5 RID: 95397
		private string m_constant;
	}
}
