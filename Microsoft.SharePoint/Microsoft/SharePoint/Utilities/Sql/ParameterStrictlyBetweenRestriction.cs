using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE2 RID: 11490
	[Serializable]
	internal class ParameterStrictlyBetweenRestriction : TwoAliasParameterRestriction
	{
		// Token: 0x0601BD0E RID: 113934 RVA: 0x00974A0B File Offset: 0x00972C0B
		public ParameterStrictlyBetweenRestriction(string column)
			: base("GT" + column, "LT" + column, column)
		{
		}

		// Token: 0x0601BD0F RID: 113935 RVA: 0x00974A2C File Offset: 0x00972C2C
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "((@{1} IS NULL OR {0} > @{1}) AND (@{2} IS NULL OR {0} < @{2}))", new object[] { column.Name, base.Alias, base.Alias2 });
		}
	}
}
