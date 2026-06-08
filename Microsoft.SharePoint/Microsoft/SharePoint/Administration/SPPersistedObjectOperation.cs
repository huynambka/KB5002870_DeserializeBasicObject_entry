using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC2 RID: 3010
	public enum SPPersistedObjectOperation
	{
		// Token: 0x04004803 RID: 18435
		DeleteObject,
		// Token: 0x04004804 RID: 18436
		StoreObject,
		// Token: 0x04004805 RID: 18437
		FetchObject,
		// Token: 0x04004806 RID: 18438
		FetchObjectFromFileSystem,
		// Token: 0x04004807 RID: 18439
		PutObjectInFileSystem,
		// Token: 0x04004808 RID: 18440
		RefreshCache,
		// Token: 0x04004809 RID: 18441
		FetchCollection,
		// Token: 0x0400480A RID: 18442
		FetchCollectionFromFile,
		// Token: 0x0400480B RID: 18443
		PutCollectionInFile
	}
}
