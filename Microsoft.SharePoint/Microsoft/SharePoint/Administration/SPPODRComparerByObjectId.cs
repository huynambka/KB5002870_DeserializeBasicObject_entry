using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000969 RID: 2409
	internal class SPPODRComparerByObjectId : Comparer<SPPersistedObjectDependencyRecord>
	{
		// Token: 0x060063C9 RID: 25545 RVA: 0x002EF1A4 File Offset: 0x002ED3A4
		public override int Compare(SPPersistedObjectDependencyRecord r1, SPPersistedObjectDependencyRecord r2)
		{
			int num = r1.ObjectId.CompareTo(r2.ObjectId);
			if (num == 0)
			{
				num = r1.DependantId.CompareTo(r2.DependantId);
			}
			return num;
		}
	}
}
