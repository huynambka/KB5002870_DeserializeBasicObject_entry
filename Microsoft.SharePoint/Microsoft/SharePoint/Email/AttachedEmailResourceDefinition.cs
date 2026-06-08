using System;
using System.IO;
using System.Net.Mime;

namespace Microsoft.SharePoint.Email
{
	// Token: 0x02001195 RID: 4501
	public class AttachedEmailResourceDefinition : EmailResourceDefinition
	{
		// Token: 0x0600B541 RID: 46401 RVA: 0x0048DBFB File Offset: 0x0048BDFB
		public AttachedEmailResourceDefinition(Stream contentStream, ContentType contentType, TransferEncoding contentTransferEncoding)
			: base(contentStream, contentType, contentTransferEncoding)
		{
		}
	}
}
