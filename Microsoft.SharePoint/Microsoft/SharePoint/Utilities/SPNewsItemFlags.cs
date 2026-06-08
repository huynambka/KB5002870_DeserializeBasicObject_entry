using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002086 RID: 8326
	[ClientCallableType(Name = "NewsItemFlags", ServerTypeId = "{bb51c67d-5374-4806-8aa1-ffd210d580a0}", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	[Flags]
	internal enum SPNewsItemFlags
	{
		// Token: 0x0400D60F RID: 54799
		None = 0,
		// Token: 0x0400D610 RID: 54800
		DefaultItem = 1
	}
}
