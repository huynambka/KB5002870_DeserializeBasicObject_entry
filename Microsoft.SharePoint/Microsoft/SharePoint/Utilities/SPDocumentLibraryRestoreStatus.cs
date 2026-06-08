using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002130 RID: 8496
	internal enum SPDocumentLibraryRestoreStatus
	{
		// Token: 0x0400D8C9 RID: 55497
		None,
		// Token: 0x0400D8CA RID: 55498
		Succeeded,
		// Token: 0x0400D8CB RID: 55499
		Failed,
		// Token: 0x0400D8CC RID: 55500
		Noop,
		// Token: 0x0400D8CD RID: 55501
		NoModificationFound,
		// Token: 0x0400D8CE RID: 55502
		NoVersionFound,
		// Token: 0x0400D8CF RID: 55503
		FileCheckedOut,
		// Token: 0x0400D8D0 RID: 55504
		NoAttempt,
		// Token: 0x0400D8D1 RID: 55505
		ItemNotFound
	}
}
