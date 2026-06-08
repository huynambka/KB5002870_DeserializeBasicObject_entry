using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200096A RID: 2410
	internal class SPPODRComparerByDependantId : Comparer<SPPersistedObjectDependencyRecord>
	{
		// Token: 0x060063CB RID: 25547 RVA: 0x002EF1E8 File Offset: 0x002ED3E8
		public override int Compare(SPPersistedObjectDependencyRecord r1, SPPersistedObjectDependencyRecord r2)
		{
			int num = r1.DependantId.CompareTo(r2.DependantId);
			if (num == 0)
			{
				num = r1.ObjectId.CompareTo(r2.ObjectId);
			}
			return num;
		}
	}
}
