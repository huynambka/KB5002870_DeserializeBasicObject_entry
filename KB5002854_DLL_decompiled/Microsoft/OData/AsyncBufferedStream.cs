using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class AsyncBufferedStream : Stream
{
	private sealed class DataBuffer
	{
		private const int BufferSize = 80896;

		private readonly byte[] buffer;

		private int storedCount;

		public DataBuffer()
		{
			buffer = new byte[80896];
			storedCount = 0;
		}

		public int Write(byte[] data, int index, int count)
		{
			int num = count;
			if (num > buffer.Length - storedCount)
			{
				num = buffer.Length - storedCount;
			}
			if (num > 0)
			{
				Array.Copy(data, index, buffer, storedCount, num);
				storedCount += num;
			}
			return num;
		}

		public void WriteToStream(Stream stream)
		{
			stream.Write(buffer, 0, storedCount);
		}

		public Task WriteToStreamAsync(Stream stream)
		{
			return stream.WriteAsync(buffer, 0, storedCount);
		}
	}

	private readonly Stream innerStream;

	private Queue<DataBuffer> bufferQueue;

	private DataBuffer bufferToAppendTo;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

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

	internal AsyncBufferedStream(Stream stream)
	{
		innerStream = stream;
		bufferQueue = new Queue<DataBuffer>();
	}

	public override void Flush()
	{
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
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
		if (count <= 0)
		{
			return;
		}
		if (bufferToAppendTo == null)
		{
			QueueNewBuffer();
		}
		while (count > 0)
		{
			int num = bufferToAppendTo.Write(buffer, offset, count);
			if (num < count)
			{
				QueueNewBuffer();
			}
			count -= num;
			offset += num;
		}
	}

	internal void Clear()
	{
		bufferQueue.Clear();
		bufferToAppendTo = null;
	}

	internal void FlushSync()
	{
		Queue<DataBuffer> queue = PrepareFlushBuffers();
		if (queue != null)
		{
			while (queue.Count > 0)
			{
				DataBuffer dataBuffer = queue.Dequeue();
				dataBuffer.WriteToStream(innerStream);
			}
		}
	}

	internal new Task FlushAsync()
	{
		return FlushAsyncInternal();
	}

	internal Task FlushAsyncInternal()
	{
		Queue<DataBuffer> queue = PrepareFlushBuffers();
		if (queue == null)
		{
			return TaskUtils.CompletedTask;
		}
		return Task.Factory.Iterate(FlushBuffersAsync(queue));
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && bufferQueue.Count > 0)
		{
			throw new ODataException(Strings.AsyncBufferedStream_WriterDisposedWithoutFlush);
		}
		base.Dispose(disposing);
	}

	private void QueueNewBuffer()
	{
		bufferToAppendTo = new DataBuffer();
		bufferQueue.Enqueue(bufferToAppendTo);
	}

	private Queue<DataBuffer> PrepareFlushBuffers()
	{
		if (bufferQueue.Count == 0)
		{
			return null;
		}
		bufferToAppendTo = null;
		Queue<DataBuffer> result = bufferQueue;
		bufferQueue = new Queue<DataBuffer>();
		return result;
	}

	private IEnumerable<Task> FlushBuffersAsync(Queue<DataBuffer> buffers)
	{
		while (buffers.Count > 0)
		{
			DataBuffer buffer = buffers.Dequeue();
			yield return buffer.WriteToStreamAsync(innerStream);
		}
	}
}
