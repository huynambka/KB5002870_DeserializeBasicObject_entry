using System;
using System.Globalization;
using System.Text;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Diagnostics;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal sealed class StreamCopy : IStreamCopy
{
	public void Copy(IStream input, IStream output, long size)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		IBlockCopy blockCopy = CreateCopier(input, output);
		try
		{
			int num = Math.Max(input.PreferredChunkSize, output.PreferredChunkSize);
			byte[] buffer = new byte[num];
			while (size > 0)
			{
				DataChunk dataChunk = blockCopy.ReadNextChunkToWrite(input, output, buffer, size);
				if (dataChunk == null)
				{
					throw new SeedIoException("Failed to read all bytes needed. Input stream possibly shorter than expected.", new object[0]);
				}
				blockCopy.Write(output, dataChunk);
				size -= dataChunk.WantedLength;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6328915u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_Logs, (ULSTraceLevel)20, string.Format(CultureInfo.InvariantCulture, "Failed to copy {0} bytes between stream {1} and {2} using {3}: {4}", size, GetStreamInfo(input), GetStreamInfo(output), blockCopy.GetType().Name, ex.Message));
			throw Extensions.PreserveStackTrace(ex);
		}
	}

	private static IBlockCopy CreateCopier(IStream input, IStream output)
	{
		VerifyCompliant(input);
		VerifyCompliant(output);
		if (input.RequiredAlignmentSize > 1)
		{
			if (output.RequiredAlignmentSize > 1)
			{
				return new ReadAndWriteAlignedBlockCopy();
			}
			return new ReadAlignedBlockCopy();
		}
		if (output.RequiredAlignmentSize > 1)
		{
			return new WriteAlignedBlockCopy();
		}
		return new CachedBlockCopy();
	}

	private static void VerifyCompliant(IStream stream)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Verify.NotNull<IStream>(stream);
		if (stream.RequiredAlignmentSize != 1 && !(stream is IPositionalStream))
		{
			throw new SeedIoException("Stream {0} does not support seeking but has required alignment size of {1}. This is currently not supported.", new object[2] { stream, stream.RequiredAlignmentSize });
		}
	}

	private static string GetStreamInfo(IStream stream)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(stream);
		if (stream is IPositionalStream positionalStream)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "(positional of size {0} at position {1} with block size {2})", new object[3] { positionalStream.Size, positionalStream.Position, positionalStream.RequiredAlignmentSize });
		}
		return stringBuilder.ToString();
	}
}
