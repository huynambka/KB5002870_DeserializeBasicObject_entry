using System;
using System.IO;
using Microsoft.Ceres.CoreServices.Services.Storage;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal static class StreamAdaptors
{
	private sealed class StreamAdaptor : IStream, IDisposable
	{
		private readonly string source;

		private readonly Stream stream;

		public int PreferredChunkSize => 65536;

		public int RequiredAlignmentSize => 1;

		public StreamAdaptor(string source, Stream stream)
		{
			this.source = source;
			this.stream = stream;
		}

		public void Write(DataChunk chunk)
		{
			stream.Write(chunk.Buffer, chunk.AlignedPosition, chunk.AlignedLength);
		}

		public int Read(DataChunk chunk)
		{
			return stream.Read(chunk.Buffer, chunk.AlignedPosition, chunk.AlignedLength);
		}

		public void Dispose()
		{
			stream.Dispose();
		}

		public override string ToString()
		{
			return "Progress(" + source + ")";
		}
	}

	private sealed class StorageContentWrapper : IPositionalStream, IStream, IDisposable
	{
		private readonly string source;

		private readonly IStorageContent stream;

		public int PreferredChunkSize => stream.SuggestedReadWriteBufferSize;

		public int RequiredAlignmentSize => stream.BlockSize;

		public long Size
		{
			get
			{
				return stream.Length;
			}
			set
			{
				stream.Length = value;
			}
		}

		public long Position
		{
			get
			{
				return stream.Position;
			}
			set
			{
				stream.Position = value;
			}
		}

		internal StorageContentWrapper(string source, IStorageContent stream)
		{
			this.source = source;
			this.stream = stream;
		}

		public void Write(DataChunk chunk)
		{
			stream.Write(chunk.Buffer, chunk.AlignedPosition, chunk.AlignedLength);
		}

		public int Read(DataChunk chunk)
		{
			return stream.Read(chunk.Buffer, chunk.AlignedPosition, chunk.AlignedLength, false);
		}

		public void Write(long position, DataChunk chunk)
		{
			stream.Write(position, chunk.Buffer, chunk.AlignedPosition, chunk.AlignedLength);
		}

		public int Read(long position, DataChunk chunk)
		{
			return stream.Read(position, chunk.Buffer, chunk.AlignedPosition, chunk.AlignedLength, false);
		}

		public void Dispose()
		{
			((IDisposable)stream).Dispose();
		}

		public override string ToString()
		{
			return "Progress(" + source + ")";
		}
	}

	private sealed class VoidStream : IStream, IDisposable
	{
		internal static readonly IStream Instance = new VoidStream();

		public int PreferredChunkSize => 65536;

		public int RequiredAlignmentSize => 1;

		public void Dispose()
		{
		}

		public void Write(DataChunk chunk)
		{
		}

		public int Read(DataChunk chunk)
		{
			return 0;
		}

		public override string ToString()
		{
			return "VoidStream";
		}
	}

	public static IStream Wrap(SeedIoInputStream stream)
	{
		if (stream is SeedIoStreamInputStream seedIoStreamInputStream)
		{
			return new StreamAdaptor(stream.ToString(), seedIoStreamInputStream.stream);
		}
		return new StorageContentWrapper(stream.ToString(), ((SeedIoStorageInputStream)stream).stream);
	}

	public static IStream Wrap(SeedIoOutputStream stream)
	{
		if (stream is SeedIoStreamOutputStream seedIoStreamOutputStream)
		{
			return new StreamAdaptor(stream.ToString(), seedIoStreamOutputStream.stream);
		}
		return new StorageContentWrapper(stream.ToString(), ((SeedIoStorageOutputStream)stream).stream);
	}

	public static IStream Wrap(Stream stream)
	{
		return new StreamAdaptor("unknown", stream);
	}

	public static IPositionalStream Wrap(IStorageContent stream)
	{
		return new StorageContentWrapper("unknown", stream);
	}

	public static IStream GetVoidStream()
	{
		return VoidStream.Instance;
	}
}
