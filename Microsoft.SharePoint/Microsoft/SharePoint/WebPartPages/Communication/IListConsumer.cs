using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E48 RID: 11848
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
	public interface IListConsumer
	{
		// Token: 0x0601CA7F RID: 117375
		void ListProviderInit(object sender, ListProviderInitEventArgs listProviderInitEventArgs);

		// Token: 0x0601CA80 RID: 117376
		void ListReady(object sender, ListReadyEventArgs listReadyEventArgs);

		// Token: 0x0601CA81 RID: 117377
		void PartialListReady(object sender, PartialListReadyEventArgs partialListReadyEventArgs);
	}
}
