using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002D6F RID: 11631
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartField instead")]
	public interface ICellProvider
	{
		// Token: 0x1400008A RID: 138
		// (add) Token: 0x0601C306 RID: 115462
		// (remove) Token: 0x0601C307 RID: 115463
		event CellProviderInitEventHandler CellProviderInit;

		// Token: 0x1400008B RID: 139
		// (add) Token: 0x0601C308 RID: 115464
		// (remove) Token: 0x0601C309 RID: 115465
		event CellReadyEventHandler CellReady;

		// Token: 0x0601C30A RID: 115466
		void CellConsumerInit(object sender, CellConsumerInitEventArgs cellConsumerInitEventArgs);
	}
}
