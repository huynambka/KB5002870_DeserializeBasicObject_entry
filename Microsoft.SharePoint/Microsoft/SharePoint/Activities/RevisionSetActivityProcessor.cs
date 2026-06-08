using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x0200026F RID: 623
	internal class RevisionSetActivityProcessor : SPActivityProcessorBase
	{
		// Token: 0x06001F98 RID: 8088 RVA: 0x001D481E File Offset: 0x001D2A1E
		internal override object GetOutputProperty(SPActivityObject activityObj, string key)
		{
			return null;
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x001D4821 File Offset: 0x001D2A21
		internal override void SetActivityClientProps(SPActivityObject activityObj, SPActivityClient activityClient)
		{
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x001D4823 File Offset: 0x001D2A23
		internal override bool SkipNotification(SPActivityObject activityObj)
		{
			return false;
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x001D4826 File Offset: 0x001D2A26
		internal override void Validate(SPActivityObject activityObj)
		{
		}
	}
}
