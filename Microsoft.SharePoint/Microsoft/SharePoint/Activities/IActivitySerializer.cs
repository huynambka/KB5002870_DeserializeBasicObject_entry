using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000265 RID: 613
	internal interface IActivitySerializer
	{
		// Token: 0x06001F59 RID: 8025
		string Serialize(ISPActivity activity, ActivityResource resource);
	}
}
