using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D71 RID: 11633
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
	public interface ICellConsumer
	{
		// Token: 0x1400008E RID: 142
		// (add) Token: 0x0601C31A RID: 115482
		// (remove) Token: 0x0601C31B RID: 115483
		event CellConsumerInitEventHandler CellConsumerInit;

		// Token: 0x0601C31C RID: 115484
		void CellProviderInit(object sender, CellProviderInitEventArgs cellProviderInitArgs);

		// Token: 0x0601C31D RID: 115485
		void CellReady(object sender, CellReadyEventArgs cellReadyArgs);
	}
}
