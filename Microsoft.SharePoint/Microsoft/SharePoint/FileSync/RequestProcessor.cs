using System;
using System.Collections.Specialized;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033F2 RID: 13298
	internal class RequestProcessor : SyncRequestProcessorBase
	{
		// Token: 0x1700A043 RID: 41027
		// (get) Token: 0x0601F126 RID: 127270 RVA: 0x00AB25A9 File Offset: 0x00AB07A9
		public override RequestType RequestType
		{
			get
			{
				return RequestType.None;
			}
		}

		// Token: 0x1700A044 RID: 41028
		// (get) Token: 0x0601F127 RID: 127271 RVA: 0x00AB25AC File Offset: 0x00AB07AC
		// (set) Token: 0x0601F128 RID: 127272 RVA: 0x00AB25B4 File Offset: 0x00AB07B4
		private HttpStatusCode StatusCode { get; set; }

		// Token: 0x1700A045 RID: 41029
		// (get) Token: 0x0601F129 RID: 127273 RVA: 0x00AB25BD File Offset: 0x00AB07BD
		// (set) Token: 0x0601F12A RID: 127274 RVA: 0x00AB25C5 File Offset: 0x00AB07C5
		private NameValueCollection ResponseHeaders { get; set; }

		// Token: 0x1700A046 RID: 41030
		// (get) Token: 0x0601F12B RID: 127275 RVA: 0x00AB25CE File Offset: 0x00AB07CE
		// (set) Token: 0x0601F12C RID: 127276 RVA: 0x00AB25D6 File Offset: 0x00AB07D6
		private string Message { get; set; }

		// Token: 0x0601F12D RID: 127277 RVA: 0x00AB25DF File Offset: 0x00AB07DF
		internal RequestProcessor(HttpStatusCode statusCode)
		{
			this.StatusCode = statusCode;
			this.ResponseHeaders = null;
			this.Message = null;
		}

		// Token: 0x0601F12E RID: 127278 RVA: 0x00AB25FC File Offset: 0x00AB07FC
		internal RequestProcessor(HttpStatusCode statusCode, string message)
		{
			this.StatusCode = statusCode;
			this.ResponseHeaders = null;
			this.Message = message;
		}

		// Token: 0x0601F12F RID: 127279 RVA: 0x00AB2619 File Offset: 0x00AB0819
		internal RequestProcessor(HttpStatusCode statusCode, NameValueCollection responseHeaders)
		{
			this.StatusCode = statusCode;
			this.ResponseHeaders = responseHeaders;
			this.Message = null;
		}

		// Token: 0x0601F130 RID: 127280 RVA: 0x00AB2636 File Offset: 0x00AB0836
		internal RequestProcessor(HttpStatusCode statusCode, NameValueCollection responseHeaders, string message)
		{
			this.StatusCode = statusCode;
			this.ResponseHeaders = responseHeaders;
			this.Message = message;
		}

		// Token: 0x0601F131 RID: 127281 RVA: 0x00AB2653 File Offset: 0x00AB0853
		protected override SyncContext GetSyncDataRetriever()
		{
			return null;
		}

		// Token: 0x0601F132 RID: 127282 RVA: 0x00AB2658 File Offset: 0x00AB0858
		protected override SyncResponseContext ProcessSyncRequest()
		{
			SyncResponseBuilder syncResponseBuilder = new SyncResponseBuilder(this.StatusCode, this.ResponseHeaders);
			return syncResponseBuilder.BuildResponse(this.Message);
		}
	}
}
