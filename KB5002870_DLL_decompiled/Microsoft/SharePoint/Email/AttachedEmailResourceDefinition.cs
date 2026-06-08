using System.IO;
using System.Net.Mime;

namespace Microsoft.SharePoint.Email;

public class AttachedEmailResourceDefinition : EmailResourceDefinition
{
	public AttachedEmailResourceDefinition(Stream contentStream, ContentType contentType, TransferEncoding contentTransferEncoding)
		: base(contentStream, contentType, contentTransferEncoding)
	{
	}
}
