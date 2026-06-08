using System.IO;
using System.Net.Mime;

namespace Microsoft.Office.Server.Email;

internal class AttachedEmailResourceDefinition : EmailResourceDefinition
{
	public AttachedEmailResourceDefinition(Stream contentStream, ContentType contentType, TransferEncoding contentTransferEncoding)
		: base(contentStream, contentType, contentTransferEncoding)
	{
	}
}
