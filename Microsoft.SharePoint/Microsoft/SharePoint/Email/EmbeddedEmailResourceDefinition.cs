using System;
using System.IO;
using System.Net.Mime;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001196 RID: 4502
	public class EmbeddedEmailResourceDefinition : EmailResourceDefinition
	{
		// Token: 0x0600B542 RID: 46402 RVA: 0x0048DC06 File Offset: 0x0048BE06
		public EmbeddedEmailResourceDefinition(Stream contentStream, string contentId, ContentType contentType, TransferEncoding contentTransferEncoding)
			: base(contentStream, contentType, contentTransferEncoding)
		{
			this.ContentId = contentId;
		}

		// Token: 0x170036AF RID: 13999
		// (get) Token: 0x0600B543 RID: 46403 RVA: 0x0048DC19 File Offset: 0x0048BE19
		// (set) Token: 0x0600B544 RID: 46404 RVA: 0x0048DC21 File Offset: 0x0048BE21
		public string ContentId { get; private set; }
	}
}
