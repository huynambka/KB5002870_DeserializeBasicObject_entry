using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000965 RID: 2405
	internal class SPPOCRComparer : Comparer<SPPersistedObjectClassRecord>
	{
		// Token: 0x060063BD RID: 25533 RVA: 0x002EEEF4 File Offset: 0x002ED0F4
		public override int Compare(SPPersistedObjectClassRecord r1, SPPersistedObjectClassRecord r2)
		{
			int num = r1.BaseClassId.CompareTo(r2.BaseClassId);
			if (num == 0)
			{
				num = r1.Id.CompareTo(r2.Id);
			}
			return num;
		}
	}
}
