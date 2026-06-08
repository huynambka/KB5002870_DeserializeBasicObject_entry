using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001410 RID: 5136
	[SubsetCallableType]
	[ClientCallableType(Name = "AddFieldOptions", ServerTypeId = "{2b6ef6c5-00b4-48ef-bc7c-2db4eb650057}")]
	[Flags]
	public enum SPAddFieldOptions
	{
		// Token: 0x040083DC RID: 33756
		[ClientCallable(Name = "DefaultValue")]
		Default = 0,
		// Token: 0x040083DD RID: 33757
		AddToDefaultContentType = 1,
		// Token: 0x040083DE RID: 33758
		AddToNoContentType = 2,
		// Token: 0x040083DF RID: 33759
		AddToAllContentTypes = 4,
		// Token: 0x040083E0 RID: 33760
		AddFieldInternalNameHint = 8,
		// Token: 0x040083E1 RID: 33761
		AddFieldToDefaultView = 16,
		// Token: 0x040083E2 RID: 33762
		AddFieldCheckDisplayName = 32
	}
}
