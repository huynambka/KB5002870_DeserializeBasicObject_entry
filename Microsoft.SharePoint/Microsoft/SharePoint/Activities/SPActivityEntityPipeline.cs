using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000267 RID: 615
	internal class SPActivityEntityPipeline : ActionFacet
	{
		// Token: 0x06001F5D RID: 8029 RVA: 0x001D3828 File Offset: 0x001D1A28
		internal SPActivityEntityPipeline(ISPActivity activity, ActivityResource resource)
		{
			SPActivityEntity.SetAction(this, activity, resource);
			if (activity.ObservedTime != null)
			{
				this.ActivityDateTimeFromDevice = activity.ObservedTime.Value.ToString("o");
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001F5E RID: 8030 RVA: 0x001D3874 File Offset: 0x001D1A74
		// (set) Token: 0x06001F5F RID: 8031 RVA: 0x001D387C File Offset: 0x001D1A7C
		public string ActivityDateTimeFromDevice { get; set; }
	}
}
