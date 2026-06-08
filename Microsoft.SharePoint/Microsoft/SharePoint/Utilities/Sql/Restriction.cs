using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CCE RID: 11470
	[Serializable]
	internal abstract class Restriction
	{
		// Token: 0x0601BCD5 RID: 113877 RVA: 0x00974101 File Offset: 0x00972301
		public Restriction(string paramName)
		{
			this.m_paramName = paramName;
		}

		// Token: 0x17009116 RID: 37142
		// (get) Token: 0x0601BCD6 RID: 113878 RVA: 0x00974110 File Offset: 0x00972310
		public string ParamName
		{
			get
			{
				return this.m_paramName;
			}
		}

		// Token: 0x0601BCD7 RID: 113879
		public abstract string GetParameter(Table table);

		// Token: 0x0601BCD8 RID: 113880
		public abstract string GetWhere(Table table);

		// Token: 0x040174A1 RID: 95393
		protected string m_paramName;
	}
}
