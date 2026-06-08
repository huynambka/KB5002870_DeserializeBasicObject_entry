using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200096F RID: 2415
	internal class SPPOCFComparerById : Comparer<SPPersistedObjectContainerFields>
	{
		// Token: 0x060063D3 RID: 25555 RVA: 0x002EF3F4 File Offset: 0x002ED5F4
		public override int Compare(SPPersistedObjectContainerFields f1, SPPersistedObjectContainerFields f2)
		{
			return f1.Id.CompareTo(f2.Id);
		}
	}
}
