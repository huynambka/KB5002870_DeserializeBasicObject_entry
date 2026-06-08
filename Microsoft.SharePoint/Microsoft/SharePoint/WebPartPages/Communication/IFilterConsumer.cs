using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DA7 RID: 11687
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public interface IFilterConsumer
	{
		// Token: 0x14000093 RID: 147
		// (add) Token: 0x0601C597 RID: 116119
		// (remove) Token: 0x0601C598 RID: 116120
		event FilterConsumerInitEventHandler FilterConsumerInit;

		// Token: 0x0601C599 RID: 116121
		void SetFilter(object sender, SetFilterEventArgs setFilterEventArgs);

		// Token: 0x0601C59A RID: 116122
		void ClearFilter(object sender, EventArgs e);

		// Token: 0x0601C59B RID: 116123
		void NoFilter(object sender, EventArgs e);
	}
}
