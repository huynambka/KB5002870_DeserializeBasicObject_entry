using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BAE RID: 2990
	[ClientCallableType(Name = "EventTypeId", ManagedClientNamespace = "Microsoft.SharePoint.Client.Analytics", ScriptClientNamespace = "SP.Analytics")]
	public enum SPAnalyticsEventTypeId
	{
		// Token: 0x04004790 RID: 18320
		None,
		// Token: 0x04004791 RID: 18321
		First,
		// Token: 0x04004792 RID: 18322
		View = 1,
		// Token: 0x04004793 RID: 18323
		RecommendationView,
		// Token: 0x04004794 RID: 18324
		RecommendationClick,
		// Token: 0x04004795 RID: 18325
		Last = 3
	}
}
