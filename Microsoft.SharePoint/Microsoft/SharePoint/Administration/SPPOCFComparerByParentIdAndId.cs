using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200096E RID: 2414
	internal class SPPOCFComparerByParentIdAndId : Comparer<SPPersistedObjectContainerFields>
	{
		// Token: 0x060063D1 RID: 25553 RVA: 0x002EF3B0 File Offset: 0x002ED5B0
		public override int Compare(SPPersistedObjectContainerFields f1, SPPersistedObjectContainerFields f2)
		{
			int num = f1.ParentId.CompareTo(f2.ParentId);
			if (num == 0)
			{
				num = f1.Id.CompareTo(f2.Id);
			}
			return num;
		}
	}
}
