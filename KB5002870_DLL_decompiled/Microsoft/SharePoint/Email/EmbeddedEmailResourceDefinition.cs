using System.IO;
using System.Net.Mime;

namespace Microsoft.SharePoint.Email;

public class EmbeddedEmailResourceDefinition : EmailResourceDefinition
{
	public string ContentId { get; private set; }

	public EmbeddedEmailResourceDefinition(Stream contentStream, string contentId, ContentType contentType, TransferEncoding contentTransferEncoding)
		: base(contentStream, contentType, contentTransferEncoding)
	{
		ContentId = contentId;
	}
}
