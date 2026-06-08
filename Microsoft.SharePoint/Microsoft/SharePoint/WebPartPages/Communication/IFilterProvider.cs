using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DAA RID: 11690
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartParameters instead")]
	public interface IFilterProvider
	{
		// Token: 0x14000098 RID: 152
		// (add) Token: 0x0601C5B7 RID: 116151
		// (remove) Token: 0x0601C5B8 RID: 116152
		event SetFilterEventHandler SetFilter;

		// Token: 0x14000099 RID: 153
		// (add) Token: 0x0601C5B9 RID: 116153
		// (remove) Token: 0x0601C5BA RID: 116154
		event ClearFilterEventHandler ClearFilter;

		// Token: 0x1400009A RID: 154
		// (add) Token: 0x0601C5BB RID: 116155
		// (remove) Token: 0x0601C5BC RID: 116156
		event NoFilterEventHandler NoFilter;

		// Token: 0x0601C5BD RID: 116157
		void FilterConsumerInit(object sender, FilterConsumerInitEventArgs filterConsumerInitEventArgs);
	}
}
