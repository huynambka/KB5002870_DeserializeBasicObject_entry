using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CDB RID: 11483
	[Serializable]
	internal class ConstantIsNotNullRestriction : Restriction
	{
		// Token: 0x0601BCF3 RID: 113907 RVA: 0x0097466D File Offset: 0x0097286D
		public ConstantIsNotNullRestriction(string column)
			: base(column)
		{
		}

		// Token: 0x0601BCF4 RID: 113908 RVA: 0x00974676 File Offset: 0x00972876
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BCF5 RID: 113909 RVA: 0x0097467C File Offset: 0x0097287C
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || !column.Nullable)
			{
				throw new InvalidOperationException(table.Name + base.ParamName);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} IS NOT NULL", new object[] { column.Name });
		}
	}
}
