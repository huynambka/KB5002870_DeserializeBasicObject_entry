using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class BufferedReadStream : Stream
{
	private sealed class DataBuffer
	{
		internal const int MinReadBufferSize = 1024;

		private const int BufferSize = 65536;

		private readonly byte[] buffer;

		public byte[] Buffer => buffer;

		public int OffsetToWriteTo => StoredCount;

		public int StoredCount { get; private set; }

		public int FreeBytes => buffer.Length - StoredCount;

		public DataBuffer()
		{
			buffer = new byte[65536];
			StoredCount = 0;
		}

		public void MarkBytesAsWritten(int count)
		{
			StoredCount += count;
		}
	}

	private readonly List<DataBuffer> buffers;

	private Stream inputStream;

	private int currentBufferIndex;

	private int currentBufferReadCount;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => false;

	public override long Length
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override long Position
	{
		get
		{
			throw new NotSupportedException();
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	private BufferedReadStream(Stream inputStream)
	{
		buffers = new List<DataBuffer>();
		this.inputStream = inputStream;
		currentBufferIndex = -1;
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		ExceptionUtils.CheckArgumentNotNull(buffer, "buffer");
		if (currentBufferIndex == -1)
		{
			return 0;
		}
		DataBuffer dataBuffer = buffers[currentBufferIndex];
		while (currentBufferReadCount >= dataBuffer.StoredCount)
		{
			currentBufferIndex++;
			if (currentBufferIndex >= buffers.Count)
			{
				currentBufferIndex = -1;
				return 0;
			}
			dataBuffer = buffers[currentBufferIndex];
			currentBufferReadCount = 0;
		}
		int num = count;
		if (count > dataBuffer.StoredCount - currentBufferReadCount)
		{
			num = dataBuffer.StoredCount - currentBufferReadCount;
		}
		Array.Copy(dataBuffer.Buffer, currentBufferReadCount, buffer, offset, num);
		currentBufferReadCount += num;
		return num;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	internal static Task<BufferedReadStream> BufferStreamAsync(Stream inputStream)
	{
		BufferedReadStream bufferedReadStream = new BufferedReadStream(inputStream);
		return Task.Factory.Iterate(bufferedReadStream.BufferInputStream()).FollowAlwaysWith(delegate
		{
			inputStream.Dispose();
		}).FollowOnSuccessWith(delegate
		{
			bufferedReadStream.ResetForReading();
			return bufferedReadStream;
		});
	}

	internal void ResetForReading()
	{
		currentBufferIndex = ((buffers.Count == 0) ? (-1) : 0);
		currentBufferReadCount = 0;
	}

	private IEnumerable<Task> BufferInputStream()
	{
		while (inputStream != null)
		{
			DataBuffer currentBuffer = ((currentBufferIndex == -1) ? null : buffers[currentBufferIndex]);
			if (currentBuffer != null && currentBuffer.FreeBytes < 1024)
			{
				currentBuffer = null;
			}
			if (currentBuffer == null)
			{
				currentBuffer = AddNewBuffer();
			}
			yield return inputStream.ReadAsync(currentBuffer.Buffer, currentBuffer.OffsetToWriteTo, currentBuffer.FreeBytes).ContinueWith(delegate(Task<int> t)
			{
				try
				{
					int result = t.Result;
					if (result == 0)
					{
						inputStream = null;
					}
					else
					{
						currentBuffer.MarkBytesAsWritten(result);
					}
				}
				catch (Exception e)
				{
					if (!ExceptionUtils.IsCatchableExceptionType(e))
					{
						throw;
					}
					inputStream = null;
					throw;
				}
			});
		}
	}

	private DataBuffer AddNewBuffer()
	{
		DataBuffer dataBuffer = new DataBuffer();
		buffers.Add(dataBuffer);
		currentBufferIndex = buffers.Count - 1;
		return dataBuffer;
	}
}
