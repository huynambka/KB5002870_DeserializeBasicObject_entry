using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003466 RID: 13414
	internal interface ISyncResourcePointer
	{
		// Token: 0x0601F487 RID: 128135
		SPListItem GetItemFromList(SPList list, ISyncView view);

		// Token: 0x0601F488 RID: 128136
		bool IsResourcePtrRootFolder(SPList list);
	}
}
