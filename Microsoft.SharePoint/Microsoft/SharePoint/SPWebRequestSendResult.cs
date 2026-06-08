using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint
{
	// Token: 0x02003556 RID: 13654
	internal class SPWebRequestSendResult
	{
		// Token: 0x1700A346 RID: 41798
		// (get) Token: 0x0601FC7C RID: 130172 RVA: 0x00B01CD5 File Offset: 0x00AFFED5
		// (set) Token: 0x0601FC7D RID: 130173 RVA: 0x00B01CDD File Offset: 0x00AFFEDD
		public bool RequestSucceeded { get; set; }

		// Token: 0x1700A347 RID: 41799
		// (get) Token: 0x0601FC7E RID: 130174 RVA: 0x00B01CE6 File Offset: 0x00AFFEE6
		// (set) Token: 0x0601FC7F RID: 130175 RVA: 0x00B01CEE File Offset: 0x00AFFEEE
		public HttpStatusCode ResponseStatus { get; set; }

		// Token: 0x1700A348 RID: 41800
		// (get) Token: 0x0601FC80 RID: 130176 RVA: 0x00B01CF7 File Offset: 0x00AFFEF7
		// (set) Token: 0x0601FC81 RID: 130177 RVA: 0x00B01CFF File Offset: 0x00AFFEFF
		public NameValueCollection ResponseHeaders { get; set; }

		// Token: 0x1700A349 RID: 41801
		// (get) Token: 0x0601FC82 RID: 130178 RVA: 0x00B01D08 File Offset: 0x00AFFF08
		// (set) Token: 0x0601FC83 RID: 130179 RVA: 0x00B01D10 File Offset: 0x00AFFF10
		public WebException WebException { get; set; }

		// Token: 0x1700A34A RID: 41802
		// (get) Token: 0x0601FC84 RID: 130180 RVA: 0x00B01D19 File Offset: 0x00AFFF19
		// (set) Token: 0x0601FC85 RID: 130181 RVA: 0x00B01D21 File Offset: 0x00AFFF21
		public Exception GenericException { get; set; }

		// Token: 0x1700A34B RID: 41803
		// (get) Token: 0x0601FC86 RID: 130182 RVA: 0x00B01D2A File Offset: 0x00AFFF2A
		// (set) Token: 0x0601FC87 RID: 130183 RVA: 0x00B01D32 File Offset: 0x00AFFF32
		public TimeSpan ServerResponseTime { get; set; }

		// Token: 0x1700A34C RID: 41804
		// (get) Token: 0x0601FC88 RID: 130184 RVA: 0x00B01D3B File Offset: 0x00AFFF3B
		// (set) Token: 0x0601FC89 RID: 130185 RVA: 0x00B01D43 File Offset: 0x00AFFF43
		public TimeSpan LatencySinceEnqueue { get; set; }
	}
}
