using System;
using System.Globalization;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CDA RID: 11482
	[Serializable]
	internal class ConstantRestriction : Restriction
	{
		// Token: 0x17009118 RID: 37144
		// (get) Token: 0x0601BCEF RID: 113903 RVA: 0x009745DD File Offset: 0x009727DD
		public string Constant
		{
			get
			{
				return this.m_constant;
			}
		}

		// Token: 0x0601BCF0 RID: 113904 RVA: 0x009745E5 File Offset: 0x009727E5
		public ConstantRestriction(string column, string constant)
			: base(column)
		{
			this.m_constant = constant;
		}

		// Token: 0x0601BCF1 RID: 113905 RVA: 0x009745F5 File Offset: 0x009727F5
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BCF2 RID: 113906 RVA: 0x009745F8 File Offset: 0x009727F8
		public override string GetWhere(Table table)
		{
			Column column = table.LookupLogicalColumns(base.ParamName);
			if (column == null || column.Nullable)
			{
				throw new InvalidOperationException(base.GetType().Name + " " + table.Name + base.ParamName);
			}
			return string.Format(CultureInfo.InvariantCulture, "{0} = {1}", new object[] { base.ParamName, this.Constant });
		}

		// Token: 0x040174A3 RID: 95395
		private string m_constant;
	}
}
