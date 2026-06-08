using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD9 RID: 11481
	[Serializable]
	internal class ParameterLikeRestrictionNoNull : ParameterLikeRestriction
	{
		// Token: 0x0601BCED RID: 113901 RVA: 0x00974565 File Offset: 0x00972765
		public ParameterLikeRestrictionNoNull(string column)
			: base(column)
		{
		}

		// Token: 0x0601BCEE RID: 113902 RVA: 0x00974570 File Offset: 0x00972770
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} LIKE @{1}", new object[] { column.Name, base.Alias });
		}
	}
}
