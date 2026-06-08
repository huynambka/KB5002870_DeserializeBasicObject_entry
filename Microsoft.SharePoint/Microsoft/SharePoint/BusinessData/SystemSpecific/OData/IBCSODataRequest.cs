using System;
using System.Net;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x0200377E RID: 14206
	internal interface IBCSODataRequest : IODataRequestMessage
	{
		// Token: 0x1700A764 RID: 42852
		// (get) Token: 0x06020E8B RID: 134795
		HttpWebRequest OriginalRequest { get; }

		// Token: 0x06020E8C RID: 134796
		IBCSODataResponse GetResponse();

		// Token: 0x1700A765 RID: 42853
		// (get) Token: 0x06020E8D RID: 134797
		// (set) Token: 0x06020E8E RID: 134798
		bool PreAuthenticate { get; set; }

		// Token: 0x1700A766 RID: 42854
		// (get) Token: 0x06020E8F RID: 134799
		// (set) Token: 0x06020E90 RID: 134800
		long ContentLength { get; set; }
	}
}
