using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.SharePoint.Packaging;

internal class LengthReportingReadOnlyCryptoStream : CryptoStream
{
	private Stream wrappedStream;

	public override long Length => wrappedStream.Length;

	internal LengthReportingReadOnlyCryptoStream(Stream stream, ICryptoTransform transform, CryptoStreamMode mode)
		: base(stream, transform, mode)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (transform == null)
		{
			throw new ArgumentNullException("transform");
		}
		wrappedStream = stream;
	}
}
