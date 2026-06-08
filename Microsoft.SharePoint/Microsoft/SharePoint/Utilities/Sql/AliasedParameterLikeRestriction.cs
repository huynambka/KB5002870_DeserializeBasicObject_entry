using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD7 RID: 11479
	[Serializable]
	internal class AliasedParameterLikeRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCE9 RID: 113897 RVA: 0x00974499 File Offset: 0x00972699
		public AliasedParameterLikeRestriction(string alias, string column)
			: base(alias, column)
		{
		}

		// Token: 0x0601BCEA RID: 113898 RVA: 0x009744A4 File Offset: 0x009726A4
		public override string GetParameter(Table table)
		{
			return string.Format(CultureInfo.InvariantCulture, "@{0} {1}", new object[] { base.Alias, "nvarchar(1024)" });
		}

		// Token: 0x0601BCEB RID: 113899 RVA: 0x009744DC File Offset: 0x009726DC
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || column.Nullable)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} LIKE @{1}", new object[] { column.Name, base.Alias });
		}
	}
}
