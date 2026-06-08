using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002DD0 RID: 11728
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
	public interface IRowProvider
	{
		// Token: 0x140000A0 RID: 160
		// (add) Token: 0x0601C6C0 RID: 116416
		// (remove) Token: 0x0601C6C1 RID: 116417
		event RowProviderInitEventHandler RowProviderInit;

		// Token: 0x140000A1 RID: 161
		// (add) Token: 0x0601C6C2 RID: 116418
		// (remove) Token: 0x0601C6C3 RID: 116419
		event RowReadyEventHandler RowReady;
	}
}
