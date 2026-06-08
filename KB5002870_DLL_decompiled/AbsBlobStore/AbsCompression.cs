using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Threading;
using System.Threading.Tasks;

namespace AbsBlobStore;

public static class AbsCompression
{
	public static async Task CompressAsync(Stream rawStream, Stream compressedStream, CompressionInfo compressionInfo, CancellationToken cancellationToken)
	{
		ResetStreams(rawStream, compressedStream);
		CompressionInfo.CompressionType? type = compressionInfo.Type;
		CompressionInfo.CompressionType valueOrDefault = type.GetValueOrDefault();
		checked
		{
			if (type.HasValue)
			{
				switch (valueOrDefault)
				{
				case CompressionInfo.CompressionType.ZLib:
					await ZLibCompressAsync(rawStream, compressedStream, (int)compressionInfo.Level.Value, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					compressionInfo.CompressorVersion = Environment.Version.ToString();
					goto IL_016c;
				case CompressionInfo.CompressionType.ZStd:
					{
						compressionInfo.CompressorVersion = ZStdCompress(rawStream, compressedStream, (int)compressionInfo.Level.Value);
						goto IL_016c;
					}
					IL_016c:
					ResetStreams(rawStream, compressedStream);
					return;
				}
			}
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid blob compression mode requested", new object[1] { compressionInfo.Type }));
		}
	}

	public static async Task DecompressAsync(Stream compressedStream, Stream rawStream, CompressionInfo compressionInfo, CancellationToken cancellationToken)
	{
		ResetStreams(rawStream, compressedStream);
		CompressionInfo.CompressionType? type = compressionInfo.Type;
		CompressionInfo.CompressionType valueOrDefault = type.GetValueOrDefault();
		if (type.HasValue)
		{
			switch (valueOrDefault)
			{
			case CompressionInfo.CompressionType.ZLib:
				await ZLibDecompressAsync(compressedStream, rawStream, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				goto IL_0122;
			case CompressionInfo.CompressionType.ZStd:
				{
					ZStdDecompress(compressedStream, rawStream);
					goto IL_0122;
				}
				IL_0122:
				ResetStreams(rawStream, compressedStream);
				return;
			}
		}
		throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Invalid blob decompression mode requested", new object[1] { compressionInfo.Type }));
	}

	public static async Task ZLibCompressAsync(Stream rawStream, Stream compressedStream, int compressionLevel, CancellationToken cancellationToken)
	{
		using DeflateStream zlib = new DeflateStream(compressedStream, (CompressionLevel)compressionLevel, leaveOpen: true);
		await rawStream.CopyToAsync(zlib).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static async Task ZLibDecompressAsync(Stream compressedStream, Stream rawStream, CancellationToken cancellationToken)
	{
		using DeflateStream zlib = new DeflateStream(compressedStream, CompressionMode.Decompress, leaveOpen: true);
		await zlib.CopyToAsync(rawStream).ConfigureAwait(continueOnCapturedContext: false);
	}

	public static string ZStdCompress(Stream rawStream, Stream compressedStream, int compressionLevel)
	{
		bool flag = false;
		string result = "";
		Exception ex = null;
		try
		{
			using DeflateStreamZStd deflateStreamZStd = new DeflateStreamZStd(compressedStream, compressionLevel, leaveOpen: true);
			rawStream.CopyTo(deflateStreamZStd);
			result = deflateStreamZStd.Version;
		}
		catch (Exception ex2)
		{
			flag = true;
			ex = ex2;
		}
		if (flag)
		{
			HostServices.Singleton.RaiseEscalation("CurrentZStdCompressionFailed", "ZStandard compression failed with new DLL", ex.ToString(), null, throwException: false);
			compressedStream.SetLength(0L);
			using DeflateStreamZStd deflateStreamZStd2 = new DeflateStreamZStd(compressedStream, compressionLevel, leaveOpen: true, usePreviousLibrary: true);
			rawStream.CopyTo(deflateStreamZStd2);
			result = deflateStreamZStd2.Version;
		}
		return result;
	}

	public static void ZStdDecompress(Stream compressedStream, Stream rawStream)
	{
		bool flag = false;
		Exception ex = null;
		try
		{
			using DeflateStreamZStd deflateStreamZStd = new DeflateStreamZStd(compressedStream, CompressionMode.Decompress, leaveOpen: true);
			deflateStreamZStd.CopyTo(rawStream);
		}
		catch (Exception ex2)
		{
			flag = true;
			ex = ex2;
		}
		if (flag)
		{
			HostServices.Singleton.RaiseEscalation("CurrentZStdDecompressionFailed", "ZStandard decompression failed with new DLL", ex.ToString(), null, throwException: false);
			rawStream.SetLength(0L);
			using DeflateStreamZStd deflateStreamZStd2 = new DeflateStreamZStd(compressedStream, CompressionMode.Decompress, leaveOpen: true, usePreviousLibrary: true);
			deflateStreamZStd2.CopyTo(rawStream);
		}
	}

	private static void ResetStreams(Stream inputStream, Stream outputStream)
	{
		Utils.ResetStream(inputStream);
		Utils.ResetStream(outputStream);
	}
}
