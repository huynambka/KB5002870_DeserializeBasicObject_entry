using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003416 RID: 13334
	internal class SyncResponseBuilder : SyncResponseBuilderBase<string>
	{
		// Token: 0x1700A080 RID: 41088
		// (get) Token: 0x0601F20D RID: 127501 RVA: 0x00AB585B File Offset: 0x00AB3A5B
		// (set) Token: 0x0601F20E RID: 127502 RVA: 0x00AB5863 File Offset: 0x00AB3A63
		protected HttpStatusCode StatusCode { get; set; }

		// Token: 0x1700A081 RID: 41089
		// (get) Token: 0x0601F20F RID: 127503 RVA: 0x00AB586C File Offset: 0x00AB3A6C
		// (set) Token: 0x0601F210 RID: 127504 RVA: 0x00AB5874 File Offset: 0x00AB3A74
		protected NameValueCollection ResponseHeaders { get; set; }

		// Token: 0x0601F211 RID: 127505 RVA: 0x00AB587D File Offset: 0x00AB3A7D
		internal SyncResponseBuilder()
		{
			this.StatusCode = HttpStatusCode.OK;
			this.ResponseHeaders = null;
		}

		// Token: 0x0601F212 RID: 127506 RVA: 0x00AB5897 File Offset: 0x00AB3A97
		internal SyncResponseBuilder(HttpStatusCode statusCode)
		{
			this.StatusCode = statusCode;
			this.ResponseHeaders = null;
		}

		// Token: 0x0601F213 RID: 127507 RVA: 0x00AB58AD File Offset: 0x00AB3AAD
		internal SyncResponseBuilder(HttpStatusCode statusCode, NameValueCollection responseHeaders)
		{
			this.StatusCode = statusCode;
			this.ResponseHeaders = responseHeaders;
		}

		// Token: 0x0601F214 RID: 127508 RVA: 0x00AB58C3 File Offset: 0x00AB3AC3
		protected override HttpStatusCode GetHttpStatusCode(string responseData)
		{
			return this.StatusCode;
		}

		// Token: 0x0601F215 RID: 127509 RVA: 0x00AB58CB File Offset: 0x00AB3ACB
		protected override NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, string responseData)
		{
			return this.ResponseHeaders;
		}

		// Token: 0x0601F216 RID: 127510 RVA: 0x00AB58D4 File Offset: 0x00AB3AD4
		protected override Stream GetResponseContentStream(string responseData)
		{
			Stream stream = null;
			if (responseData != null)
			{
				stream = SyncUtils.GetMemoryStream(responseData);
			}
			return stream;
		}

		// Token: 0x0601F217 RID: 127511 RVA: 0x00AB58EE File Offset: 0x00AB3AEE
		protected override string GetContentType()
		{
			return "Text/Plain";
		}
	}
}
