using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD5 RID: 11477
	[Serializable]
	internal class ParameterGTRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCE5 RID: 113893 RVA: 0x00974391 File Offset: 0x00972591
		public ParameterGTRestriction(string column)
			: base("GT" + column, column)
		{
		}

		// Token: 0x0601BCE6 RID: 113894 RVA: 0x009743A8 File Offset: 0x009725A8
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} > @{1}", new object[] { column.Name, base.Alias });
		}
	}
}
