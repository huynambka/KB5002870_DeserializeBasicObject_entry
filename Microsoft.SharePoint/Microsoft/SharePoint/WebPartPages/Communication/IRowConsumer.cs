using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E5D RID: 11869
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartRow instead")]
	public interface IRowConsumer
	{
		// Token: 0x0601CAE2 RID: 117474
		void RowProviderInit(object sender, RowProviderInitEventArgs rowProviderInitEventArgs);

		// Token: 0x0601CAE3 RID: 117475
		void RowReady(object sender, RowReadyEventArgs rowReadyEventArgs);
	}
}
