using System;
using System.Globalization;
using System.IO;

namespace Microsoft.OData;

internal static class ODataBatchUtils
{
	internal static Uri CreateOperationRequestUri(Uri uri, Uri baseUri, IODataPayloadUriConverter payloadUriConverter)
	{
		if (payloadUriConverter != null)
		{
			Uri uri2 = payloadUriConverter.ConvertPayloadUri(baseUri, uri);
			if (uri2 != null)
			{
				return uri2;
			}
		}
		if (uri.IsAbsoluteUri)
		{
			return uri;
		}
		if (baseUri == null)
		{
			string message = (UriUtils.UriToString(uri).StartsWith("$", StringComparison.Ordinal) ? Strings.ODataBatchUtils_RelativeUriStartingWithDollarUsedWithoutBaseUriSpecified(UriUtils.UriToString(uri)) : Strings.ODataBatchUtils_RelativeUriUsedWithoutBaseUriSpecified(UriUtils.UriToString(uri)));
			throw new ODataException(message);
		}
		return UriUtils.UriToAbsoluteUri(baseUri, uri);
	}

	internal static ODataBatchOperationReadStream CreateBatchOperationReadStream(ODataBatchReaderStream batchReaderStream, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener)
	{
		if (headers.TryGetValue("Content-Length", out var value))
		{
			int num = int.Parse(value, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidContentLengthSpecified(value));
			}
			return ODataBatchOperationReadStream.Create(batchReaderStream, operationListener, num);
		}
		return ODataBatchOperationReadStream.Create(batchReaderStream, operationListener);
	}

	internal static ODataBatchOperationWriteStream CreateBatchOperationWriteStream(Stream outputStream, IODataBatchOperationListener operationListener)
	{
		return new ODataBatchOperationWriteStream(outputStream, operationListener);
	}

	internal static void EnsureArraySize(ref byte[] buffer, int numberOfBytesInBuffer, int requiredByteCount)
	{
		int num = buffer.Length - numberOfBytesInBuffer;
		if (requiredByteCount > num)
		{
			int num2 = requiredByteCount - num;
			byte[] src = buffer;
			buffer = new byte[buffer.Length + num2];
			Buffer.BlockCopy(src, 0, buffer, 0, numberOfBytesInBuffer);
		}
	}
}
