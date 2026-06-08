using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002085 RID: 8325
	[ClientCallableType(Name = "NewsType", ServerTypeId = "b2af7318-891b-419e-a5fc-6e60ede38548", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal enum SPNewsItemType
	{
		// Token: 0x0400D608 RID: 54792
		File,
		// Token: 0x0400D609 RID: 54793
		Folder,
		// Token: 0x0400D60A RID: 54794
		Link,
		// Token: 0x0400D60B RID: 54795
		ListItem,
		// Token: 0x0400D60C RID: 54796
		List,
		// Token: 0x0400D60D RID: 54797
		DocumentLibrary
	}
}
