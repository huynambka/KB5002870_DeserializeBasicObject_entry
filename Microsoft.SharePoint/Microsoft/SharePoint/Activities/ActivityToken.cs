using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x020001F5 RID: 501
	internal abstract class ActivityToken
	{
		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06001C06 RID: 7174
		public abstract DateTime ActivityTimeStart { get; }

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06001C07 RID: 7175
		public abstract object ActivityIdStart { get; }

		// Token: 0x06001C08 RID: 7176 RVA: 0x001C4198 File Offset: 0x001C2398
		public string ToStringUrlSafe()
		{
			return ActivityUtils.ToUrlSafe(this.ToString());
		}
	}
}
