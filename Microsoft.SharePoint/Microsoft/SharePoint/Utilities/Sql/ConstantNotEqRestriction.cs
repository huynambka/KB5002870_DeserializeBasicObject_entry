using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CDE RID: 11486
	[Serializable]
	internal class ConstantNotEqRestriction : Restriction
	{
		// Token: 0x0601BCFC RID: 113916 RVA: 0x00974757 File Offset: 0x00972957
		public ConstantNotEqRestriction(string column, string constant)
			: base(column)
		{
			this.m_constant = constant;
		}

		// Token: 0x0601BCFD RID: 113917 RVA: 0x00974767 File Offset: 0x00972967
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BCFE RID: 113918 RVA: 0x0097476C File Offset: 0x0097296C
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || column.Nullable)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.ParamName);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} <> {1}", new object[] { column.Name, this.Constant });
		}

		// Token: 0x17009119 RID: 37145
		// (get) Token: 0x0601BCFF RID: 113919 RVA: 0x009747E1 File Offset: 0x009729E1
		public string Constant
		{
			get
			{
				return this.m_constant;
			}
		}

		// Token: 0x040174A4 RID: 95396
		private string m_constant;
	}
}
