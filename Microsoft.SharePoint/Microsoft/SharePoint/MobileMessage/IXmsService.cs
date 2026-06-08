using System;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200157E RID: 5502
	internal interface IXmsService
	{
		// Token: 0x170044C4 RID: 17604
		// (get) Token: 0x0600E0F8 RID: 57592
		// (set) Token: 0x0600E0F9 RID: 57593
		string ServiceUrl { get; set; }

		// Token: 0x170044C5 RID: 17605
		// (get) Token: 0x0600E0FA RID: 57594
		// (set) Token: 0x0600E0FB RID: 57595
		string RawCookies { get; set; }

		// Token: 0x0600E0FC RID: 57596
		string GetServiceInfo();

		// Token: 0x0600E0FD RID: 57597
		string GetUserInfo(string xmsUser);

		// Token: 0x0600E0FE RID: 57598
		string DeliverXms(string xmsData);

		// Token: 0x0600E0FF RID: 57599
		string DeliverXmsBatch(string packageXml);

		// Token: 0x0600E100 RID: 57600
		IAsyncResult BeginDeliverXmsBatch(string xmsData, AsyncCallback callback, object asyncState);

		// Token: 0x0600E101 RID: 57601
		string EndDeliverXmsBatch(IAsyncResult asyncResult);
	}
}
