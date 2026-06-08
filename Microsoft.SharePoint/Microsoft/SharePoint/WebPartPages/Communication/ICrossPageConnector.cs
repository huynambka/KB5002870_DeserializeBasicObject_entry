using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D99 RID: 11673
	internal interface ICrossPageConnector : IConnector
	{
		// Token: 0x17009367 RID: 37735
		// (set) Token: 0x0601C4E0 RID: 115936
		ConnectionRunAt RunAt { set; }

		// Token: 0x17009368 RID: 37736
		// (get) Token: 0x0601C4E1 RID: 115937
		string InterfaceName { get; }
	}
}
