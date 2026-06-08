using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CDD RID: 11485
	[Serializable]
	internal class ConstantAllRestriction : Restriction
	{
		// Token: 0x0601BCF9 RID: 113913 RVA: 0x00974740 File Offset: 0x00972940
		public ConstantAllRestriction()
			: base(string.Empty)
		{
		}

		// Token: 0x0601BCFA RID: 113914 RVA: 0x0097474D File Offset: 0x0097294D
		public override string GetParameter(Table table)
		{
			return null;
		}

		// Token: 0x0601BCFB RID: 113915 RVA: 0x00974750 File Offset: 0x00972950
		public override string GetWhere(Table table)
		{
			return "1 = 1";
		}
	}
}
