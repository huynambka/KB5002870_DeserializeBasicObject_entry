using System.IO;
using System.Net.Mime;

namespace Microsoft.Office.Server.Email;

internal abstract class EmailResourceDefinition
{
	public Stream ContentStream { get; private set; }

	public ContentType ContentType { get; private set; }

	public TransferEncoding ContentTransferEncoding { get; private set; }

	public EmailResourceDefinition(Stream contentStream, ContentType contentType, TransferEncoding contentTransferEncoding)
	{
		ContentStream = contentStream;
		ContentType = contentType;
		ContentTransferEncoding = contentTransferEncoding;
	}
}
