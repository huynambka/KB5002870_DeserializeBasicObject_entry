using System;
using System.IO;
using System.Net.Mime;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001194 RID: 4500
	public abstract class EmailResourceDefinition
	{
		// Token: 0x0600B53A RID: 46394 RVA: 0x0048DBAB File Offset: 0x0048BDAB
		public EmailResourceDefinition(Stream contentStream, ContentType contentType, TransferEncoding contentTransferEncoding)
		{
			this.ContentStream = contentStream;
			this.ContentType = contentType;
			this.ContentTransferEncoding = contentTransferEncoding;
		}

		// Token: 0x170036AC RID: 13996
		// (get) Token: 0x0600B53B RID: 46395 RVA: 0x0048DBC8 File Offset: 0x0048BDC8
		// (set) Token: 0x0600B53C RID: 46396 RVA: 0x0048DBD0 File Offset: 0x0048BDD0
		public Stream ContentStream { get; private set; }

		// Token: 0x170036AD RID: 13997
		// (get) Token: 0x0600B53D RID: 46397 RVA: 0x0048DBD9 File Offset: 0x0048BDD9
		// (set) Token: 0x0600B53E RID: 46398 RVA: 0x0048DBE1 File Offset: 0x0048BDE1
		public ContentType ContentType { get; private set; }

		// Token: 0x170036AE RID: 13998
		// (get) Token: 0x0600B53F RID: 46399 RVA: 0x0048DBEA File Offset: 0x0048BDEA
		// (set) Token: 0x0600B540 RID: 46400 RVA: 0x0048DBF2 File Offset: 0x0048BDF2
		public TransferEncoding ContentTransferEncoding { get; private set; }
	}
}
