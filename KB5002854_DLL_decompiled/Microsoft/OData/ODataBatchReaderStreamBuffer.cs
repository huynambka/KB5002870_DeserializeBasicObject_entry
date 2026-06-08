using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.OData;

internal sealed class ODataBatchReaderStreamBuffer
{
	internal const int BufferLength = 8000;

	private const int MaxLineFeedLength = 2;

	private const int TwoDashesLength = 2;

	private readonly byte[] bytes = new byte[8000];

	private int currentReadPosition;

	private int numberOfBytesInBuffer;

	internal byte[] Bytes => bytes;

	internal int CurrentReadPosition => currentReadPosition;

	internal int NumberOfBytesInBuffer => numberOfBytesInBuffer;

	internal byte this[int index] => bytes[index];

	internal void SkipTo(int newPosition)
	{
		int num = newPosition - currentReadPosition;
		currentReadPosition = newPosition;
		numberOfBytesInBuffer -= num;
	}

	internal bool RefillFrom(Stream stream, int preserveFrom)
	{
		ShiftToBeginning(preserveFrom);
		int count = 8000 - numberOfBytesInBuffer;
		int num = stream.Read(bytes, numberOfBytesInBuffer, count);
		numberOfBytesInBuffer += num;
		return num == 0;
	}

	internal ODataBatchReaderStreamScanResult ScanForLineEnd(out int lineEndStartPosition, out int lineEndEndPosition)
	{
		bool endOfBufferReached;
		return ScanForLineEnd(currentReadPosition, 8000, allowLeadingWhitespaceOnly: false, out lineEndStartPosition, out lineEndEndPosition, out endOfBufferReached);
	}

	internal ODataBatchReaderStreamScanResult ScanForBoundary(IEnumerable<string> boundaries, int maxDataBytesToScan, out int boundaryStartPosition, out int boundaryEndPosition, out bool isEndBoundary, out bool isParentBoundary)
	{
		boundaryStartPosition = -1;
		boundaryEndPosition = -1;
		isEndBoundary = false;
		isParentBoundary = false;
		int num = currentReadPosition;
		while (true)
		{
			int lineEndStartPosition;
			int boundaryDelimiterStartPosition;
			int num2;
			switch (ScanForBoundaryStart(num, maxDataBytesToScan, out lineEndStartPosition, out boundaryDelimiterStartPosition))
			{
			case ODataBatchReaderStreamScanResult.NoMatch:
				return ODataBatchReaderStreamScanResult.NoMatch;
			case ODataBatchReaderStreamScanResult.PartialMatch:
				boundaryStartPosition = ((lineEndStartPosition < 0) ? boundaryDelimiterStartPosition : lineEndStartPosition);
				return ODataBatchReaderStreamScanResult.PartialMatch;
			case ODataBatchReaderStreamScanResult.Match:
				isParentBoundary = false;
				foreach (string boundary in boundaries)
				{
					switch (MatchBoundary(lineEndStartPosition, boundaryDelimiterStartPosition, boundary, out boundaryStartPosition, out boundaryEndPosition, out isEndBoundary))
					{
					case ODataBatchReaderStreamScanResult.Match:
						return ODataBatchReaderStreamScanResult.Match;
					case ODataBatchReaderStreamScanResult.PartialMatch:
						boundaryEndPosition = -1;
						isEndBoundary = false;
						return ODataBatchReaderStreamScanResult.PartialMatch;
					case ODataBatchReaderStreamScanResult.NoMatch:
						break;
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ScanForBoundary));
					}
					boundaryStartPosition = -1;
					boundaryEndPosition = -1;
					isEndBoundary = false;
					isParentBoundary = true;
				}
				num2 = ((num == boundaryDelimiterStartPosition) ? (boundaryDelimiterStartPosition + 1) : boundaryDelimiterStartPosition);
				break;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ScanForBoundary));
			}
			num = num2;
		}
	}

	private ODataBatchReaderStreamScanResult ScanForBoundaryStart(int scanStartIx, int maxDataBytesToScan, out int lineEndStartPosition, out int boundaryDelimiterStartPosition)
	{
		int num = currentReadPosition + Math.Min(maxDataBytesToScan, numberOfBytesInBuffer) - 1;
		for (int i = scanStartIx; i <= num; i++)
		{
			char c = (char)bytes[i];
			switch (c)
			{
			case '\n':
			case '\r':
				lineEndStartPosition = i;
				if (c == '\r' && i == num && maxDataBytesToScan >= numberOfBytesInBuffer)
				{
					boundaryDelimiterStartPosition = i;
					return ODataBatchReaderStreamScanResult.PartialMatch;
				}
				boundaryDelimiterStartPosition = ((c == '\r' && bytes[i + 1] == 10) ? (i + 2) : (i + 1));
				return ODataBatchReaderStreamScanResult.Match;
			case '-':
				lineEndStartPosition = -1;
				if (i == num && maxDataBytesToScan >= numberOfBytesInBuffer)
				{
					boundaryDelimiterStartPosition = i;
					return ODataBatchReaderStreamScanResult.PartialMatch;
				}
				if (bytes[i + 1] == 45)
				{
					boundaryDelimiterStartPosition = i;
					return ODataBatchReaderStreamScanResult.Match;
				}
				break;
			}
		}
		lineEndStartPosition = -1;
		boundaryDelimiterStartPosition = -1;
		return ODataBatchReaderStreamScanResult.NoMatch;
	}

	private ODataBatchReaderStreamScanResult ScanForLineEnd(int scanStartIx, int maxDataBytesToScan, bool allowLeadingWhitespaceOnly, out int lineEndStartPosition, out int lineEndEndPosition, out bool endOfBufferReached)
	{
		endOfBufferReached = false;
		int num = currentReadPosition + Math.Min(maxDataBytesToScan, numberOfBytesInBuffer) - 1;
		for (int i = scanStartIx; i <= num; i++)
		{
			char c = (char)bytes[i];
			if (c == '\r' || c == '\n')
			{
				lineEndStartPosition = i;
				if (c == '\r' && i == num && maxDataBytesToScan >= numberOfBytesInBuffer)
				{
					lineEndEndPosition = -1;
					return ODataBatchReaderStreamScanResult.PartialMatch;
				}
				lineEndEndPosition = lineEndStartPosition;
				if (c == '\r' && bytes[i + 1] == 10)
				{
					lineEndEndPosition++;
				}
				return ODataBatchReaderStreamScanResult.Match;
			}
			if (allowLeadingWhitespaceOnly && !char.IsWhiteSpace(c))
			{
				lineEndStartPosition = -1;
				lineEndEndPosition = -1;
				return ODataBatchReaderStreamScanResult.NoMatch;
			}
		}
		endOfBufferReached = true;
		lineEndStartPosition = -1;
		lineEndEndPosition = -1;
		return ODataBatchReaderStreamScanResult.NoMatch;
	}

	private ODataBatchReaderStreamScanResult MatchBoundary(int lineEndStartPosition, int boundaryDelimiterStartPosition, string boundary, out int boundaryStartPosition, out int boundaryEndPosition, out bool isEndBoundary)
	{
		boundaryStartPosition = -1;
		boundaryEndPosition = -1;
		int num = currentReadPosition + numberOfBytesInBuffer - 1;
		int num2 = boundaryDelimiterStartPosition + 2 + boundary.Length + 2 - 1;
		bool flag;
		int matchLength;
		if (num < num2 + 2)
		{
			flag = true;
			matchLength = Math.Min(num, num2) - boundaryDelimiterStartPosition + 1;
		}
		else
		{
			flag = false;
			matchLength = num2 - boundaryDelimiterStartPosition + 1;
		}
		if (MatchBoundary(boundary, boundaryDelimiterStartPosition, matchLength, out isEndBoundary))
		{
			boundaryStartPosition = ((lineEndStartPosition < 0) ? boundaryDelimiterStartPosition : lineEndStartPosition);
			if (flag)
			{
				isEndBoundary = false;
				return ODataBatchReaderStreamScanResult.PartialMatch;
			}
			boundaryEndPosition = boundaryDelimiterStartPosition + 2 + boundary.Length - 1;
			if (isEndBoundary)
			{
				boundaryEndPosition += 2;
			}
			int lineEndStartPosition2;
			int lineEndEndPosition;
			bool endOfBufferReached;
			switch (ScanForLineEnd(boundaryEndPosition + 1, int.MaxValue, allowLeadingWhitespaceOnly: true, out lineEndStartPosition2, out lineEndEndPosition, out endOfBufferReached))
			{
			case ODataBatchReaderStreamScanResult.NoMatch:
				break;
			case ODataBatchReaderStreamScanResult.PartialMatch:
				if (boundaryStartPosition == 0)
				{
					throw new ODataException(Strings.ODataBatchReaderStreamBuffer_BoundaryLineSecurityLimitReached(8000));
				}
				isEndBoundary = false;
				return ODataBatchReaderStreamScanResult.PartialMatch;
			case ODataBatchReaderStreamScanResult.Match:
				boundaryEndPosition = lineEndEndPosition;
				return ODataBatchReaderStreamScanResult.Match;
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataBatchReaderStreamBuffer_ScanForBoundary));
			}
			if (endOfBufferReached)
			{
				if (boundaryStartPosition == 0)
				{
					throw new ODataException(Strings.ODataBatchReaderStreamBuffer_BoundaryLineSecurityLimitReached(8000));
				}
				isEndBoundary = false;
				return ODataBatchReaderStreamScanResult.PartialMatch;
			}
		}
		return ODataBatchReaderStreamScanResult.NoMatch;
	}

	private bool MatchBoundary(string boundary, int startIx, int matchLength, out bool isEndBoundary)
	{
		isEndBoundary = false;
		if (matchLength == 0)
		{
			return true;
		}
		int num = 0;
		int num2 = startIx;
		for (int i = -2; i < matchLength - 2; i++)
		{
			if (i < 0)
			{
				if (bytes[num2] != 45)
				{
					return false;
				}
			}
			else if (i < boundary.Length)
			{
				if (bytes[num2] != boundary[i])
				{
					return false;
				}
			}
			else
			{
				if (bytes[num2] != 45)
				{
					return true;
				}
				num++;
			}
			num2++;
		}
		isEndBoundary = num == 2;
		return true;
	}

	private void ShiftToBeginning(int startIndex)
	{
		int num = currentReadPosition + numberOfBytesInBuffer - startIndex;
		currentReadPosition = 0;
		if (num <= 0)
		{
			numberOfBytesInBuffer = 0;
			return;
		}
		numberOfBytesInBuffer = num;
		Buffer.BlockCopy(bytes, startIndex, bytes, 0, num);
	}
}
