using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CCF RID: 11471
	[Serializable]
	internal class AliasedParameterRestriction : Restriction
	{
		// Token: 0x17009117 RID: 37143
		// (get) Token: 0x0601BCD9 RID: 113881 RVA: 0x00974118 File Offset: 0x00972318
		public string Alias
		{
			get
			{
				return this.m_alias;
			}
		}

		// Token: 0x0601BCDA RID: 113882 RVA: 0x00974120 File Offset: 0x00972320
		public AliasedParameterRestriction(string alias, string column)
			: base(column)
		{
			this.m_alias = alias;
		}

		// Token: 0x0601BCDB RID: 113883 RVA: 0x00974130 File Offset: 0x00972330
		public override string GetParameter(Table table)
		{
			return string.Format(CultureInfo.InvariantCulture, "@{0} {1}", new object[]
			{
				this.Alias,
				table.LookupLogicalColumns(base.ParamName).GetTypeAsString()
			});
		}

		// Token: 0x0601BCDC RID: 113884 RVA: 0x00974174 File Offset: 0x00972374
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column.Nullable)
			{
				return string.Format(CultureInfo.InvariantCulture, "((@{1} IS NULL AND {0} IS NULL) OR @{1}={0})", new object[] { column.Name, this.Alias });
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} = @{1}", new object[] { column.Name, this.Alias });
		}

		// Token: 0x040174A2 RID: 95394
		protected string m_alias;
	}
}
