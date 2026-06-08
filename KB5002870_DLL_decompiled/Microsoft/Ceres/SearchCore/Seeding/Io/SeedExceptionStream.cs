using System;
using System.IO;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.CoreServices.Services.Storage;
using Microsoft.Ceres.SearchCore.Services.Seeding.Io;

namespace Microsoft.Ceres.SearchCore.Seeding.Io;

internal static class SeedExceptionStream
{
	private sealed class StreamExceptionWrapper : IStream, IDisposable
	{
		private readonly IStream backingStream;

		private SeedIdentifier thrownBy;

		public int PreferredChunkSize => MarkExceptions(() => backingStream.PreferredChunkSize, thrownBy);

		public int RequiredAlignmentSize => MarkExceptions(() => backingStream.RequiredAlignmentSize, thrownBy);

		public StreamExceptionWrapper(IStream backingStream, SeedIdentifier thrownBy)
		{
			this.backingStream = backingStream;
			this.thrownBy = thrownBy;
		}

		public void Dispose()
		{
			MarkExceptions(delegate
			{
				backingStream.Dispose();
			}, thrownBy);
		}

		public int Read(DataChunk chunk)
		{
			return MarkExceptions(() => backingStream.Read(chunk), thrownBy);
		}

		public void Write(DataChunk chunk)
		{
			MarkExceptions(delegate
			{
				backingStream.Write(chunk);
			}, thrownBy);
		}

		public override string ToString()
		{
			return string.Concat(thrownBy.ToString("F"), "(", backingStream, ")");
		}
	}

	private sealed class PositionalStreamExceptionWrapper : IPositionalStream, IStream, IDisposable
	{
		private readonly IPositionalStream backingStream;

		private SeedIdentifier thrownBy;

		public int PreferredChunkSize => MarkExceptions(() => backingStream.PreferredChunkSize, thrownBy);

		public int RequiredAlignmentSize => MarkExceptions(() => backingStream.RequiredAlignmentSize, thrownBy);

		public long Size
		{
			get
			{
				return MarkExceptions(() => backingStream.Size, thrownBy);
			}
			set
			{
				MarkExceptions(() => backingStream.Size = value, thrownBy);
			}
		}

		public long Position
		{
			get
			{
				return MarkExceptions(() => backingStream.Position, thrownBy);
			}
			set
			{
				MarkExceptions(() => backingStream.Position = value, thrownBy);
			}
		}

		public PositionalStreamExceptionWrapper(IPositionalStream backingStream, SeedIdentifier thrownBy)
		{
			this.backingStream = backingStream;
			this.thrownBy = thrownBy;
		}

		public void Dispose()
		{
			MarkExceptions(delegate
			{
				backingStream.Dispose();
			}, thrownBy);
		}

		public int Read(DataChunk chunk)
		{
			return MarkExceptions(() => backingStream.Read(chunk), thrownBy);
		}

		public void Write(DataChunk chunk)
		{
			MarkExceptions(delegate
			{
				backingStream.Write(chunk);
			}, thrownBy);
		}

		public int Read(long position, DataChunk chunk)
		{
			return MarkExceptions(() => backingStream.Read(position, chunk), thrownBy);
		}

		public void Write(long position, DataChunk chunk)
		{
			MarkExceptions(delegate
			{
				backingStream.Write(position, chunk);
			}, thrownBy);
		}

		public override string ToString()
		{
			return string.Concat(thrownBy.ToString("F"), "(", backingStream, ")");
		}
	}

	internal static IStream MarkExceptions(this IStream stream, SeedIdentifier thrownBy)
	{
		if (!(stream is IPositionalStream backingStream))
		{
			return new StreamExceptionWrapper(stream, thrownBy);
		}
		return new PositionalStreamExceptionWrapper(backingStream, thrownBy);
	}

	private static void MarkExceptions(Action action, SeedIdentifier thrownBy)
	{
		//IL_0009: Expected O, but got Unknown
		//IL_0011: Expected O, but got Unknown
		try
		{
			action();
		}
		catch (SeedIoException ex)
		{
			SeedIoException ex2 = ex;
			throw Extensions.PreserveStackTrace((Exception)(object)ex2);
		}
		catch (DiskCorruptionException ex3)
		{
			DiskCorruptionException ex4 = ex3;
			throw Extensions.PreserveStackTrace((Exception)new CopyStreamException(new IOException(((Exception)(object)ex4).Message, (Exception)(object)ex4), thrownBy, diskCorruption: true));
		}
		catch (IOException innerException)
		{
			throw Extensions.PreserveStackTrace((Exception)new CopyStreamException(innerException, thrownBy));
		}
	}

	private static T MarkExceptions<T>(Func<T> func, SeedIdentifier thrownBy)
	{
		//IL_000a: Expected O, but got Unknown
		//IL_0012: Expected O, but got Unknown
		try
		{
			return func();
		}
		catch (SeedIoException ex)
		{
			SeedIoException ex2 = ex;
			throw Extensions.PreserveStackTrace((Exception)(object)ex2);
		}
		catch (DiskCorruptionException ex3)
		{
			DiskCorruptionException ex4 = ex3;
			throw Extensions.PreserveStackTrace((Exception)new CopyStreamException(new IOException(((Exception)(object)ex4).Message, (Exception)(object)ex4), thrownBy, diskCorruption: true));
		}
		catch (IOException innerException)
		{
			throw Extensions.PreserveStackTrace((Exception)new CopyStreamException(innerException, thrownBy));
		}
	}
}
