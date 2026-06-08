using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x02001428 RID: 5160
	[SubsetCallableType]
	[ClientCallableType(Name = "CheckinType")]
	public enum SPCheckinType
	{
		// Token: 0x04008454 RID: 33876
		MinorCheckIn,
		// Token: 0x04008455 RID: 33877
		MajorCheckIn,
		// Token: 0x04008456 RID: 33878
		OverwriteCheckIn
	}
}
