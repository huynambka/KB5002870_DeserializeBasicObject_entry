using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD6 RID: 11478
	[Serializable]
	internal class ParameterLEQRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCE7 RID: 113895 RVA: 0x00974415 File Offset: 0x00972615
		public ParameterLEQRestriction(string column)
			: base("LEQ" + column, column)
		{
		}

		// Token: 0x0601BCE8 RID: 113896 RVA: 0x0097442C File Offset: 0x0097262C
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} <= @{1}", new object[] { column.Name, base.Alias });
		}
	}
}
