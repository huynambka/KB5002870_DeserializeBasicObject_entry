using System;
using System.Net;
using Microsoft.Data.OData;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.OData
{
	// Token: 0x02003780 RID: 14208
	internal interface IBCSODataResponse : IODataResponseMessage, IDisposable
	{
		// Token: 0x1700A772 RID: 42866
		// (get) Token: 0x06020EAC RID: 134828
		HttpWebResponse OriginalResponse { get; }

		// Token: 0x1700A773 RID: 42867
		// (get) Token: 0x06020EAD RID: 134829
		string StatusDescription { get; }

		// Token: 0x1700A774 RID: 42868
		// (get) Token: 0x06020EAE RID: 134830
		long ContentLength { get; }

		// Token: 0x1700A775 RID: 42869
		// (get) Token: 0x06020EAF RID: 134831
		WebHeaderCollection OriginalHeaders { get; }

		// Token: 0x1700A776 RID: 42870
		// (get) Token: 0x06020EB0 RID: 134832
		// (set) Token: 0x06020EB1 RID: 134833
		int MaxResponseSize { get; set; }
	}
}
