using System;

namespace Microsoft.SharePoint.WebPartPages.Communication
{
	// Token: 0x02002E47 RID: 11847
	[Obsolete("Use System.Web.UI.WebControls.WebParts.IWebPartTable instead")]
	public interface IListProvider
	{
		// Token: 0x140000AB RID: 171
		// (add) Token: 0x0601CA79 RID: 117369
		// (remove) Token: 0x0601CA7A RID: 117370
		event ListProviderInitEventHandler ListProviderInit;

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x0601CA7B RID: 117371
		// (remove) Token: 0x0601CA7C RID: 117372
		event ListReadyEventHandler ListReady;

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x0601CA7D RID: 117373
		// (remove) Token: 0x0601CA7E RID: 117374
		event PartialListReadyEventHandler PartialListReady;
	}
}
