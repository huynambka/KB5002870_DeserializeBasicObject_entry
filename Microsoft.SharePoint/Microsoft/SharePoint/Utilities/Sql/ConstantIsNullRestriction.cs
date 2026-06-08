using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CDC RID: 11484
	[Serializable]
	internal class ConstantIsNullRestriction : Restriction
	{
		// Token: 0x0601BCF6 RID: 113910 RVA: 0x009746D8 File Offset: 0x009728D8
		public ConstantIsNullRestriction(string column)
			: base(column)
		{
		}

		// Token: 0x0601BCF7 RID: 113911 RVA: 0x009746E1 File Offset: 0x009728E1
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BCF8 RID: 113912 RVA: 0x009746E4 File Offset: 0x009728E4
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || !column.Nullable)
			{
				throw new InvalidOperationException(table.Name + base.ParamName);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} IS NULL", new object[] { column.Name });
		}
	}
}
