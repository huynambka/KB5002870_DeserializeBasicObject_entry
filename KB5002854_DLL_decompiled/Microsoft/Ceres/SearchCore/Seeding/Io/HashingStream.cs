using System;
using System.Security.Cryptography;
using Microsoft.Ceres.SearchCore.Utils.Thread;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal static class HashingStream
{
	internal interface IHashStream
	{
		byte[] GetHash();
	}

	private sealed class Hasher
	{
		private readonly SHA512Managed hasher = new SHA512Managed();

		internal void AddToHash(DataChunk chunk, int read)
		{
			hasher.TransformBlock(chunk.Buffer, chunk.WantedPosition, Math.Min(read, chunk.WantedLength), chunk.Buffer, chunk.WantedPosition);
		}

		internal byte[] GetHash()
		{
			hasher.TransformFinalBlock(new byte[0], 0, 0);
			return hasher.Hash;
		}
	}

	private sealed class StreamHasher : IStream, IDisposable, IHashStream
	{
		private readonly IStream backingStream;

		private readonly Hasher hasher;

		public int PreferredChunkSize => backingStream.PreferredChunkSize;

		public int RequiredAlignmentSize => backingStream.RequiredAlignmentSize;

		public StreamHasher(IStream backingStream, Hasher hasher)
		{
			this.backingStream = backingStream;
			this.hasher = hasher;
		}

		public byte[] GetHash()
		{
			return hasher.GetHash();
		}

		public void Dispose()
		{
			backingStream.Dispose();
		}

		public int Read(DataChunk chunk)
		{
			int num = backingStream.Read(chunk);
			hasher.AddToHash(chunk, num);
			return num;
		}

		public void Write(DataChunk chunk)
		{
			AsyncUtils.RunInParallel((Action)delegate
			{
				backingStream.Write(chunk);
			}, (Action)delegate
			{
				hasher.AddToHash(chunk, chunk.WantedLength);
			});
		}

		public override string ToString()
		{
			return string.Concat("Hash(", backingStream, ")");
		}
	}

	private sealed class PositionalStreamHasher : IPositionalStream, IStream, IDisposable, IHashStream
	{
		private readonly IPositionalStream backingStream;

		private readonly Hasher hasher;

		public int PreferredChunkSize => backingStream.PreferredChunkSize;

		public int RequiredAlignmentSize => backingStream.RequiredAlignmentSize;

		public long Size
		{
			get
			{
				return backingStream.Size;
			}
			set
			{
				backingStream.Size = value;
			}
		}

		public long Position
		{
			get
			{
				return backingStream.Position;
			}
			set
			{
				backingStream.Position = value;
			}
		}

		public PositionalStreamHasher(IPositionalStream backingStream, Hasher hasher)
		{
			this.backingStream = backingStream;
			this.hasher = hasher;
		}

		public byte[] GetHash()
		{
			return hasher.GetHash();
		}

		public void Dispose()
		{
			backingStream.Dispose();
		}

		public int Read(DataChunk chunk)
		{
			int num = backingStream.Read(chunk);
			hasher.AddToHash(chunk, num);
			return num;
		}

		public void Write(DataChunk chunk)
		{
			AsyncUtils.RunInParallel((Action)delegate
			{
				backingStream.Write(chunk);
			}, (Action)delegate
			{
				hasher.AddToHash(chunk, chunk.WantedLength);
			});
		}

		public int Read(long position, DataChunk chunk)
		{
			int num = backingStream.Read(position, chunk);
			hasher.AddToHash(chunk, num);
			return num;
		}

		public void Write(long position, DataChunk chunk)
		{
			AsyncUtils.RunInParallel((Action)delegate
			{
				backingStream.Write(position, chunk);
			}, (Action)delegate
			{
				hasher.AddToHash(chunk, chunk.WantedLength);
			});
		}

		public override string ToString()
		{
			return string.Concat("Hash(", backingStream, ")");
		}
	}

	internal static IStream Hash(this IStream stream, out IHashStream hashStream, bool enableHash = true)
	{
		if (enableHash)
		{
			if (stream is IPositionalStream backingStream)
			{
				return (IStream)(hashStream = new PositionalStreamHasher(backingStream, new Hasher()));
			}
			return (IStream)(hashStream = new StreamHasher(stream, new Hasher()));
		}
		hashStream = null;
		return stream;
	}
}
