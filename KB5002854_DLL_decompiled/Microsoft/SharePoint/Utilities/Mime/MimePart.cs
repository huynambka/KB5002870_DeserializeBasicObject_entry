using System.IO;

namespace Microsoft.SharePoint.Utilities.Mime;

internal class MimePart
{
	public string ContentId { get; set; }

	public string ContentType { get; set; }

	public ContentTransferEncoding ContentTransferEncoding { get; set; }

	public Stream Stream { get; set; }
}
