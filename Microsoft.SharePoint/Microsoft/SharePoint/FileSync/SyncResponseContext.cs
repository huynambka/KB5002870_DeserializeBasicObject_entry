using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033EE RID: 13294
	internal class SyncResponseContext
	{
		// Token: 0x1700A037 RID: 41015
		// (get) Token: 0x0601F106 RID: 127238 RVA: 0x00AB1FF1 File Offset: 0x00AB01F1
		// (set) Token: 0x0601F107 RID: 127239 RVA: 0x00AB1FF9 File Offset: 0x00AB01F9
		public SyncApiTelemetry ApiTelemetry { get; set; }

		// Token: 0x1700A038 RID: 41016
		// (get) Token: 0x0601F108 RID: 127240 RVA: 0x00AB2002 File Offset: 0x00AB0202
		// (set) Token: 0x0601F109 RID: 127241 RVA: 0x00AB200A File Offset: 0x00AB020A
		public HttpStatusCode StatusCode { get; private set; }

		// Token: 0x1700A039 RID: 41017
		// (get) Token: 0x0601F10A RID: 127242 RVA: 0x00AB2013 File Offset: 0x00AB0213
		// (set) Token: 0x0601F10B RID: 127243 RVA: 0x00AB201B File Offset: 0x00AB021B
		public NameValueCollection Headers { get; private set; }

		// Token: 0x1700A03A RID: 41018
		// (get) Token: 0x0601F10C RID: 127244 RVA: 0x00AB2024 File Offset: 0x00AB0224
		// (set) Token: 0x0601F10D RID: 127245 RVA: 0x00AB202C File Offset: 0x00AB022C
		public string ContentType { get; private set; }

		// Token: 0x1700A03B RID: 41019
		// (get) Token: 0x0601F10E RID: 127246 RVA: 0x00AB2035 File Offset: 0x00AB0235
		// (set) Token: 0x0601F10F RID: 127247 RVA: 0x00AB203D File Offset: 0x00AB023D
		public Stream ContentStream { get; private set; }

		// Token: 0x0601F110 RID: 127248 RVA: 0x00AB2046 File Offset: 0x00AB0246
		public SyncResponseContext(HttpStatusCode statusCode, NameValueCollection headers = null, string contentType = null, Stream contentStream = null)
		{
			this.StatusCode = statusCode;
			this.Headers = ((headers == null) ? new NameValueCollection() : headers);
			this.ContentType = contentType;
			this.ContentStream = contentStream;
		}
	}
}
