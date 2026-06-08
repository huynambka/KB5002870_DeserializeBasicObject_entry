using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD4 RID: 11476
	[Serializable]
	internal class ParameterLTRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCE3 RID: 113891 RVA: 0x0097430E File Offset: 0x0097250E
		public ParameterLTRestriction(string column)
			: base("LT" + column, column)
		{
		}

		// Token: 0x0601BCE4 RID: 113892 RVA: 0x00974324 File Offset: 0x00972524
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} < @{1}", new object[] { column.Name, base.Alias });
		}
	}
}
