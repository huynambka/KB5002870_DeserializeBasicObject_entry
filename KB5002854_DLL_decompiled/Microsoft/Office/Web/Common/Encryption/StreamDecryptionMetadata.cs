using System.Globalization;

namespace Microsoft.Office.Web.Common.Encryption;

public class StreamDecryptionMetadata
{
	public int EstimatedMaxLengthOfPlaintextStreamResponse { get; }

	public int FirstChunkToRead { get; }

	public int ReadLengthInCiphertextFile { get; }

	public int ReadOffsetInCiphertextFile { get; }

	public int ReadOffsetOfFirstChunkInPlaintext { get; }

	public StreamDecryptionMetadata(int firstChunkToRead, int readOffsetOfFirstChunkInPlaintext, int readOffsetInCiphertextFile, int readLengthInCiphertextFile, int estimatedMaxLengthOfPlaintextStreamResponse)
	{
		FirstChunkToRead = firstChunkToRead;
		ReadOffsetOfFirstChunkInPlaintext = readOffsetOfFirstChunkInPlaintext;
		ReadOffsetInCiphertextFile = readOffsetInCiphertextFile;
		ReadLengthInCiphertextFile = readLengthInCiphertextFile;
		EstimatedMaxLengthOfPlaintextStreamResponse = estimatedMaxLengthOfPlaintextStreamResponse;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "EstimatedMaxLengthOfPlaintextStreamResponse: {0}, FirstChunkToRead: {1}, ReadLengthInCiphertextFile: {2}, ReadOffsetInCiphertextFile: {3}, ReadOffsetOfFirstChunkInPlaintext: {4}", EstimatedMaxLengthOfPlaintextStreamResponse, FirstChunkToRead, ReadLengthInCiphertextFile, ReadOffsetInCiphertextFile, ReadOffsetOfFirstChunkInPlaintext);
	}
}
