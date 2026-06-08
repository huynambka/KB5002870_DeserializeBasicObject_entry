using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD2 RID: 11474
	[Serializable]
	internal class ParameterGEQRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCDF RID: 113887 RVA: 0x009741FC File Offset: 0x009723FC
		public ParameterGEQRestriction(string column)
			: base("GEQ" + column, column)
		{
		}

		// Token: 0x0601BCE0 RID: 113888 RVA: 0x00974210 File Offset: 0x00972410
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} >= @{1}", new object[] { column.Name, base.Alias });
		}
	}
}
