using System;
using System.Collections.Generic;
using System.Text;

namespace Microsoft.OData;

internal sealed class ODataBatchReaderStream
{
	private const int LineBufferLength = 2000;

	private readonly byte[] lineBuffer;

	private readonly ODataRawInputContext inputContext;

	private readonly string batchBoundary;

	private readonly ODataBatchReaderStreamBuffer batchBuffer;

	private readonly ODataMediaTypeResolver mediaTypeResolver;

	private Encoding batchEncoding;

	private string changesetBoundary;

	private Encoding changesetEncoding;

	private bool underlyingStreamExhausted;

	internal string BatchBoundary => batchBoundary;

	internal string ChangeSetBoundary => changesetBoundary;

	private IEnumerable<string> CurrentBoundaries
	{
		get
		{
			if (changesetBoundary != null)
			{
				yield return changesetBoundary;
			}
			yield return batchBoundary;
		}
	}

	private Encoding CurrentEncoding => changesetEncoding ?? batchEncoding;

	internal ODataBatchReaderStream(ODataRawInputContext inputContext, string batchBoundary, Encoding batchEncoding)
	{
		this.inputContext = inputContext;
		this.batchBoundary = batchBoundary;
		this.batchEncoding = batchEncoding;
		batchBuffer = new ODataBatchReaderStreamBuffer();
		lineBuffer = new byte[2000];
		mediaTypeResolver = ODataMediaTypeResolver.GetMediaTypeResolver(inputContext.Container);
	}

	internal void ResetChangeSetBoundary()
	{
		changesetBoundary = null;
		changesetEncoding = null;
	}

	internal bool SkipToBoundary(out bool isEndBoundary, out bool isParentBoundary)
	{
		EnsureBatchEncoding();
		ODataBatchReaderStreamScanResult oDataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.NoMatch;
		while (oDataBatchReaderStreamScanResult != ODataBatchReaderStreamScanResult.Match)
		{
			oDataBatchReaderStreamScanResult = batchBuffer.ScanForBoundary(CurrentBoundaries, int.MaxValue, out var boundaryStartPosition, out var boundaryEndPosition, out isEndBoundary, out isParentBoundary);
			switch (oDataBatchReaderStreamScanResult)
			{
			case ODataBatchReaderStreamScanResult.NoMatch:
				if (underlyingStreamExhausted)
				{
					batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + batchBuffer.NumberOfBytesInBuffer);
					return false;
				}
				underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, 8000);
				break;
			case ODataBatchReaderStreamScanResult.PartialMatch:
				if (underlyingStreamExhausted)
				{
					batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + batchBuffer.NumberOfBytesInBuffer);
					return false;
				}
				underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, boundaryStartPosition);
				break;
			case ODataBatchReaderStreamScanResult.Match:
				batchBuffer.SkipTo(isParentBoundary ? boundaryStartPosition : (boundaryEndPosition + 1));
				return true;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_SkipToBoundary));
			}
		}
		throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_SkipToBoundary));
	}

	internal int ReadWithDelimiter(byte[] userBuffer, int userBufferOffset, int count)
	{
		if (count == 0)
		{
			return 0;
		}
		int num = count;
		ODataBatchReaderStreamScanResult oDataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.NoMatch;
		while (num > 0 && oDataBatchReaderStreamScanResult != ODataBatchReaderStreamScanResult.Match)
		{
			oDataBatchReaderStreamScanResult = batchBuffer.ScanForBoundary(CurrentBoundaries, num, out var boundaryStartPosition, out var _, out var _, out var _);
			switch (oDataBatchReaderStreamScanResult)
			{
			case ODataBatchReaderStreamScanResult.NoMatch:
			{
				if (batchBuffer.NumberOfBytesInBuffer >= num)
				{
					Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num);
					batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + num);
					return count;
				}
				int numberOfBytesInBuffer = batchBuffer.NumberOfBytesInBuffer;
				Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, numberOfBytesInBuffer);
				num -= numberOfBytesInBuffer;
				userBufferOffset += numberOfBytesInBuffer;
				if (underlyingStreamExhausted)
				{
					batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + numberOfBytesInBuffer);
					return count - num;
				}
				underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, 8000);
				break;
			}
			case ODataBatchReaderStreamScanResult.PartialMatch:
			{
				if (underlyingStreamExhausted)
				{
					int num3 = Math.Min(batchBuffer.NumberOfBytesInBuffer, num);
					Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num3);
					batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + num3);
					num -= num3;
					return count - num;
				}
				int num2 = boundaryStartPosition - batchBuffer.CurrentReadPosition;
				Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num2);
				num -= num2;
				userBufferOffset += num2;
				underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, boundaryStartPosition);
				break;
			}
			case ODataBatchReaderStreamScanResult.Match:
			{
				int num2 = boundaryStartPosition - batchBuffer.CurrentReadPosition;
				Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num2);
				num -= num2;
				userBufferOffset += num2;
				batchBuffer.SkipTo(boundaryStartPosition);
				return count - num;
			}
			}
		}
		throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_ReadWithDelimiter));
	}

	internal int ReadWithLength(byte[] userBuffer, int userBufferOffset, int count)
	{
		int num = count;
		while (num > 0)
		{
			if (batchBuffer.NumberOfBytesInBuffer >= num)
			{
				Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, num);
				batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + num);
				num = 0;
				continue;
			}
			int numberOfBytesInBuffer = batchBuffer.NumberOfBytesInBuffer;
			Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, userBuffer, userBufferOffset, numberOfBytesInBuffer);
			num -= numberOfBytesInBuffer;
			userBufferOffset += numberOfBytesInBuffer;
			if (underlyingStreamExhausted)
			{
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ReadWithLength));
			}
			underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, 8000);
		}
		return count - num;
	}

	internal bool ProcessPartHeader(out string contentId)
	{
		bool isChangeSetPart;
		ODataBatchOperationHeaders oDataBatchOperationHeaders = ReadPartHeaders(out isChangeSetPart);
		contentId = null;
		if (isChangeSetPart)
		{
			DetermineChangesetBoundaryAndEncoding(oDataBatchOperationHeaders["Content-Type"]);
			if (changesetEncoding == null)
			{
				changesetEncoding = DetectEncoding();
			}
			ReaderValidationUtils.ValidateEncodingSupportedInBatch(changesetEncoding);
		}
		else if (ChangeSetBoundary != null)
		{
			oDataBatchOperationHeaders.TryGetValue("Content-ID", out contentId);
		}
		return isChangeSetPart;
	}

	internal ODataBatchOperationHeaders ReadHeaders()
	{
		ODataBatchOperationHeaders oDataBatchOperationHeaders = new ODataBatchOperationHeaders();
		string text = ReadLine();
		while (text != null && text.Length > 0)
		{
			ValidateHeaderLine(text, out var headerName, out var headerValue);
			if (oDataBatchOperationHeaders.ContainsKeyOrdinal(headerName))
			{
				throw new ODataException(Strings.ODataBatchReaderStream_DuplicateHeaderFound(headerName));
			}
			oDataBatchOperationHeaders.Add(headerName, headerValue);
			text = ReadLine();
		}
		return oDataBatchOperationHeaders;
	}

	internal string ReadFirstNonEmptyLine()
	{
		string text;
		do
		{
			text = ReadLine();
			if (text == null)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_UnexpectedEndOfInput);
			}
		}
		while (text.Length == 0);
		return text;
	}

	private static void ValidateHeaderLine(string headerLine, out string headerName, out string headerValue)
	{
		int num = headerLine.IndexOf(':');
		if (num <= 0)
		{
			throw new ODataException(Strings.ODataBatchReaderStream_InvalidHeaderSpecified(headerLine));
		}
		headerName = headerLine.Substring(0, num).Trim();
		headerValue = headerLine.Substring(num + 1).Trim();
	}

	private string ReadLine()
	{
		int num = 0;
		byte[] buffer = lineBuffer;
		ODataBatchReaderStreamScanResult oDataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.NoMatch;
		while (oDataBatchReaderStreamScanResult != ODataBatchReaderStreamScanResult.Match)
		{
			oDataBatchReaderStreamScanResult = batchBuffer.ScanForLineEnd(out var lineEndStartPosition, out var lineEndEndPosition);
			switch (oDataBatchReaderStreamScanResult)
			{
			case ODataBatchReaderStreamScanResult.NoMatch:
			{
				int num2 = batchBuffer.NumberOfBytesInBuffer;
				if (num2 > 0)
				{
					ODataBatchUtils.EnsureArraySize(ref buffer, num, num2);
					Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, buffer, num, num2);
					num += num2;
				}
				if (underlyingStreamExhausted)
				{
					if (num == 0)
					{
						return null;
					}
					oDataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.Match;
					batchBuffer.SkipTo(batchBuffer.CurrentReadPosition + num2);
				}
				else
				{
					underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, 8000);
				}
				break;
			}
			case ODataBatchReaderStreamScanResult.PartialMatch:
			{
				int num2 = lineEndStartPosition - batchBuffer.CurrentReadPosition;
				if (num2 > 0)
				{
					ODataBatchUtils.EnsureArraySize(ref buffer, num, num2);
					Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, buffer, num, num2);
					num += num2;
				}
				if (underlyingStreamExhausted)
				{
					oDataBatchReaderStreamScanResult = ODataBatchReaderStreamScanResult.Match;
					batchBuffer.SkipTo(lineEndStartPosition + 1);
				}
				else
				{
					underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, lineEndStartPosition);
				}
				break;
			}
			case ODataBatchReaderStreamScanResult.Match:
			{
				int num2 = lineEndStartPosition - batchBuffer.CurrentReadPosition;
				if (num2 > 0)
				{
					ODataBatchUtils.EnsureArraySize(ref buffer, num, num2);
					Buffer.BlockCopy(batchBuffer.Bytes, batchBuffer.CurrentReadPosition, buffer, num, num2);
					num += num2;
				}
				batchBuffer.SkipTo(lineEndEndPosition + 1);
				break;
			}
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStream_ReadLine));
			}
		}
		return CurrentEncoding.GetString(buffer, 0, num);
	}

	private void EnsureBatchEncoding()
	{
		if (batchEncoding == null)
		{
			batchEncoding = DetectEncoding();
		}
		ReaderValidationUtils.ValidateEncodingSupportedInBatch(batchEncoding);
	}

	private Encoding DetectEncoding()
	{
		while (!underlyingStreamExhausted && batchBuffer.NumberOfBytesInBuffer < 4)
		{
			underlyingStreamExhausted = batchBuffer.RefillFrom(inputContext.Stream, batchBuffer.CurrentReadPosition);
		}
		int numberOfBytesInBuffer = batchBuffer.NumberOfBytesInBuffer;
		if (numberOfBytesInBuffer < 2)
		{
			return MediaTypeUtils.FallbackEncoding;
		}
		if (batchBuffer[batchBuffer.CurrentReadPosition] == 254 && batchBuffer[batchBuffer.CurrentReadPosition + 1] == byte.MaxValue)
		{
			return new UnicodeEncoding(bigEndian: true, byteOrderMark: true);
		}
		if (batchBuffer[batchBuffer.CurrentReadPosition] == byte.MaxValue && batchBuffer[batchBuffer.CurrentReadPosition + 1] == 254)
		{
			if (numberOfBytesInBuffer >= 4 && batchBuffer[batchBuffer.CurrentReadPosition + 2] == 0 && batchBuffer[batchBuffer.CurrentReadPosition + 3] == 0)
			{
				throw Error.NotSupported();
			}
			return new UnicodeEncoding(bigEndian: false, byteOrderMark: true);
		}
		if (numberOfBytesInBuffer >= 3 && batchBuffer[batchBuffer.CurrentReadPosition] == 239 && batchBuffer[batchBuffer.CurrentReadPosition + 1] == 187 && batchBuffer[batchBuffer.CurrentReadPosition + 2] == 191)
		{
			return Encoding.UTF8;
		}
		if (numberOfBytesInBuffer >= 4 && batchBuffer[batchBuffer.CurrentReadPosition] == 0 && batchBuffer[batchBuffer.CurrentReadPosition + 1] == 0 && batchBuffer[batchBuffer.CurrentReadPosition + 2] == 254 && batchBuffer[batchBuffer.CurrentReadPosition + 3] == byte.MaxValue)
		{
			throw Error.NotSupported();
		}
		return MediaTypeUtils.FallbackEncoding;
	}

	private ODataBatchOperationHeaders ReadPartHeaders(out bool isChangeSetPart)
	{
		ODataBatchOperationHeaders headers = ReadHeaders();
		return ValidatePartHeaders(headers, out isChangeSetPart);
	}

	private ODataBatchOperationHeaders ValidatePartHeaders(ODataBatchOperationHeaders headers, out bool isChangeSetPart)
	{
		if (!headers.TryGetValue("Content-Type", out var value))
		{
			throw new ODataException(Strings.ODataBatchReaderStream_MissingContentTypeHeader);
		}
		if (MediaTypeUtils.MediaTypeAndSubtypeAreEqual(value, "application/http"))
		{
			isChangeSetPart = false;
			if (!headers.TryGetValue("Content-Transfer-Encoding", out var value2) || string.Compare(value2, "binary", StringComparison.OrdinalIgnoreCase) != 0)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_MissingOrInvalidContentEncodingHeader("Content-Transfer-Encoding", "binary"));
			}
		}
		else
		{
			if (!MediaTypeUtils.MediaTypeStartsWithTypeAndSubtype(value, "multipart/mixed"))
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidContentTypeSpecified("Content-Type", value, "multipart/mixed", "application/http"));
			}
			isChangeSetPart = true;
			if (changesetBoundary != null)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_NestedChangesetsAreNotSupported);
			}
		}
		return headers;
	}

	private void DetermineChangesetBoundaryAndEncoding(string contentType)
	{
		MediaTypeUtils.GetFormatFromContentType(contentType, new ODataPayloadKind[1] { ODataPayloadKind.Batch }, mediaTypeResolver, out var _, out changesetEncoding, out var _, out changesetBoundary);
	}
}
