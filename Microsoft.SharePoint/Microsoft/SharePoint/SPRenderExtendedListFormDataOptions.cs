using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020014E4 RID: 5348
	[ClientCallableType(ServerTypeId = "442958de-c36c-4ef2-a4b9-cf37aa2891b1", ValueObject = true, Name = "RenderListFormDataOptions", IsBeta = true)]
	[Flags]
	internal enum SPRenderExtendedListFormDataOptions
	{
		// Token: 0x04008932 RID: 35122
		None = 0,
		// Token: 0x04008933 RID: 35123
		ExcludeListSchema = 1,
		// Token: 0x04008934 RID: 35124
		IncludeAttachments = 2,
		// Token: 0x04008935 RID: 35125
		IncludeListViewData = 4,
		// Token: 0x04008936 RID: 35126
		IncludeAppendOnlyData = 8
	}
}
