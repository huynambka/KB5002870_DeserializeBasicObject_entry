using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal static class MessageStreamWrapper
{
	private sealed class MessageStreamWrappingStream : Stream
	{
		private readonly long maxBytesToBeRead;

		private readonly bool ignoreDispose;

		private Stream innerStream;

		private long totalBytesRead;

		public override bool CanRead => innerStream.CanRead;

		public override bool CanSeek => innerStream.CanSeek;

		public override bool CanWrite => innerStream.CanWrite;

		public override long Length => innerStream.Length;

		public override long Position
		{
			get
			{
				return innerStream.Position;
			}
			set
			{
				innerStream.Position = value;
			}
		}

		internal bool IgnoreDispose => ignoreDispose;

		internal MessageStreamWrappingStream(Stream innerStream, bool ignoreDispose, long maxBytesToBeRead)
		{
			this.innerStream = innerStream;
			this.ignoreDispose = ignoreDispose;
			this.maxBytesToBeRead = maxBytesToBeRead;
		}

		public override void Flush()
		{
			innerStream.Flush();
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = innerStream.Read(buffer, offset, count);
			IncreaseTotalBytesRead(num);
			return num;
		}

		public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			int bytesRead = await innerStream.ReadAsync(buffer, offset, count, cancellationToken);
			IncreaseTotalBytesRead(bytesRead);
			return bytesRead;
		}

		public override long Seek(long offset, SeekOrigin origin)
		{
			return innerStream.Seek(offset, origin);
		}

		public override void SetLength(long value)
		{
			innerStream.SetLength(value);
		}

		public override void Write(byte[] buffer, int offset, int count)
		{
			innerStream.Write(buffer, offset, count);
		}

		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return innerStream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && !ignoreDispose && innerStream != null)
			{
				innerStream.Dispose();
				innerStream = null;
			}
			base.Dispose(disposing);
		}

		private void IncreaseTotalBytesRead(int bytesRead)
		{
			if (maxBytesToBeRead > 0)
			{
				totalBytesRead += ((bytesRead >= 0) ? bytesRead : 0);
				if (totalBytesRead > maxBytesToBeRead)
				{
					throw new ODataException(Strings.MessageStreamWrappingStream_ByteLimitExceeded(totalBytesRead, maxBytesToBeRead));
				}
			}
		}
	}

	internal static Stream CreateNonDisposingStream(Stream innerStream)
	{
		return new MessageStreamWrappingStream(innerStream, ignoreDispose: true, -1L);
	}

	internal static Stream CreateStreamWithMaxSize(Stream innerStream, long maxBytesToBeRead)
	{
		return new MessageStreamWrappingStream(innerStream, ignoreDispose: false, maxBytesToBeRead);
	}

	internal static Stream CreateNonDisposingStreamWithMaxSize(Stream innerStream, long maxBytesToBeRead)
	{
		return new MessageStreamWrappingStream(innerStream, ignoreDispose: true, maxBytesToBeRead);
	}

	internal static bool IsNonDisposingStream(Stream stream)
	{
		if (stream is MessageStreamWrappingStream messageStreamWrappingStream)
		{
			return messageStreamWrappingStream.IgnoreDispose;
		}
		return false;
	}
}
