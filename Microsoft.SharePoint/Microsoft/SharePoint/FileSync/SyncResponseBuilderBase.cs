using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x02003415 RID: 13333
	internal abstract class SyncResponseBuilderBase<T> : ISyncResponseBuilder<T>
	{
		// Token: 0x1700A07F RID: 41087
		// (get) Token: 0x0601F205 RID: 127493 RVA: 0x00AB57F9 File Offset: 0x00AB39F9
		// (set) Token: 0x0601F206 RID: 127494 RVA: 0x00AB5801 File Offset: 0x00AB3A01
		private protected T ResponseData { protected get; private set; }

		// Token: 0x0601F207 RID: 127495 RVA: 0x00AB580C File Offset: 0x00AB3A0C
		public SyncResponseContext BuildResponse(T responseData)
		{
			this.ResponseData = responseData;
			HttpStatusCode httpStatusCode = this.GetHttpStatusCode(responseData);
			NameValueCollection responseHeaders = this.GetResponseHeaders(httpStatusCode, responseData);
			Stream responseContentStream = this.GetResponseContentStream(responseData);
			string contentType = this.GetContentType();
			return new SyncResponseContext(httpStatusCode, responseHeaders, contentType, responseContentStream);
		}

		// Token: 0x0601F208 RID: 127496
		protected abstract Stream GetResponseContentStream(T responseData);

		// Token: 0x0601F209 RID: 127497
		protected abstract string GetContentType();

		// Token: 0x0601F20A RID: 127498 RVA: 0x00AB5849 File Offset: 0x00AB3A49
		protected virtual HttpStatusCode GetHttpStatusCode(T responseData)
		{
			return HttpStatusCode.OK;
		}

		// Token: 0x0601F20B RID: 127499 RVA: 0x00AB5850 File Offset: 0x00AB3A50
		protected virtual NameValueCollection GetResponseHeaders(HttpStatusCode statusCode, T responseData)
		{
			return null;
		}
	}
}
