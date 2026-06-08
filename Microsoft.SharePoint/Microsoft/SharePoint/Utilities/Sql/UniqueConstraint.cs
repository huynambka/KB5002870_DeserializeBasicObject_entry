using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CB7 RID: 11447
	[Serializable]
	internal class UniqueConstraint : Index
	{
		// Token: 0x0601BC56 RID: 113750 RVA: 0x00972780 File Offset: 0x00970980
		public UniqueConstraint(string uniqcnsName, Table tbl, bool clustered, FillFactor fillfactor, string[] uniqCols)
			: base(uniqcnsName, tbl, clustered ? IndexType.ClusteredUnique : IndexType.NonClusteredUnique, fillfactor, uniqCols, null, null, null)
		{
		}
	}
}
