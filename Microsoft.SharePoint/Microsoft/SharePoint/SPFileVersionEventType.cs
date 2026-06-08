using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001484 RID: 5252
	[SubsetCallableType]
	[ClientCallableType(Name = "FileVersionEventType", ServerTypeId = "{44282FBA-E69B-4928-8306-4957E5FB2AA3}")]
	internal enum SPFileVersionEventType : short
	{
		// Token: 0x04008693 RID: 34451
		Share = 1,
		// Token: 0x04008694 RID: 34452
		Rename,
		// Token: 0x04008695 RID: 34453
		Restore,
		// Token: 0x04008696 RID: 34454
		MaxServerType = 28671,
		// Token: 0x04008697 RID: 34455
		FromClient
	}
}
