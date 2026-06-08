using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CD3 RID: 11475
	[Serializable]
	internal class ParameterScaleOutPartitionKeyLTRestriction : AliasedParameterRestriction
	{
		// Token: 0x0601BCE1 RID: 113889 RVA: 0x0097427D File Offset: 0x0097247D
		public ParameterScaleOutPartitionKeyLTRestriction(string column)
			: base("ScaleOutPartitionKeyLT" + column, column)
		{
		}

		// Token: 0x0601BCE2 RID: 113890 RVA: 0x00974294 File Offset: 0x00972494
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.Alias);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} < ISNULL(@{1}, CAST(REPLICATE(0xFF, {2}) AS varbinary({2})))", new object[] { column.Name, base.Alias, 901 });
		}
	}
}
