using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014D4 RID: 5332
	[ClientCallableType(Name = "BaseType")]
	[SubsetCallableType]
	public enum SPBaseType
	{
		// Token: 0x0400885C RID: 34908
		[ClientCallable(Name = "None")]
		UnspecifiedBaseType = -1,
		// Token: 0x0400885D RID: 34909
		GenericList,
		// Token: 0x0400885E RID: 34910
		DocumentLibrary,
		// Token: 0x0400885F RID: 34911
		Unused,
		// Token: 0x04008860 RID: 34912
		DiscussionBoard,
		// Token: 0x04008861 RID: 34913
		Survey,
		// Token: 0x04008862 RID: 34914
		Issue
	}
}
