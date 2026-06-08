using System;
using System.Collections.Generic;
using System.IO;

namespace Microsoft.OData;

internal sealed class BufferingReadStream : Stream
{
	private readonly LinkedList<byte[]> buffers;

	private Stream innerStream;

	private int positionInCurrentBuffer;

	private bool bufferingModeDisabled;

	private LinkedListNode<byte[]> currentReadNode;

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

	internal bool IsBuffering => !bufferingModeDisabled;

	internal BufferingReadStream(Stream stream)
	{
		innerStream = stream;
		buffers = new LinkedList<byte[]>();
	}

	public override void Flush()
	{
		throw new NotSupportedException();
	}

	public override int Read(byte[] userBuffer, int offset, int count)
	{
		ExceptionUtils.CheckArgumentNotNull(userBuffer, "userBuffer");
		ExceptionUtils.CheckIntegerNotNegative(offset, "offset");
		ExceptionUtils.CheckIntegerPositive(count, "count");
		int num = 0;
		while (currentReadNode != null && count > 0)
		{
			byte[] value = currentReadNode.Value;
			int num2 = value.Length - positionInCurrentBuffer;
			if (num2 == count)
			{
				Buffer.BlockCopy(value, positionInCurrentBuffer, userBuffer, offset, count);
				num += count;
				MoveToNextBuffer();
				return num;
			}
			if (num2 > count)
			{
				Buffer.BlockCopy(value, positionInCurrentBuffer, userBuffer, offset, count);
				num += count;
				positionInCurrentBuffer += count;
				return num;
			}
			Buffer.BlockCopy(value, positionInCurrentBuffer, userBuffer, offset, num2);
			num += num2;
			offset += num2;
			count -= num2;
			MoveToNextBuffer();
		}
		int num3 = innerStream.Read(userBuffer, offset, count);
		if (!bufferingModeDisabled && num3 > 0)
		{
			byte[] array = new byte[num3];
			Buffer.BlockCopy(userBuffer, offset, array, 0, num3);
			buffers.AddLast(array);
		}
		return num + num3;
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

	internal void ResetStream()
	{
		currentReadNode = buffers.First;
		positionInCurrentBuffer = 0;
	}

	internal void StopBuffering()
	{
		ResetStream();
		bufferingModeDisabled = true;
	}

	protected override void Dispose(bool disposing)
	{
		if (bufferingModeDisabled)
		{
			if (disposing && innerStream != null)
			{
				innerStream.Dispose();
				innerStream = null;
			}
			base.Dispose(disposing);
		}
	}

	private void MoveToNextBuffer()
	{
		if (bufferingModeDisabled)
		{
			buffers.RemoveFirst();
			currentReadNode = buffers.First;
		}
		else
		{
			currentReadNode = currentReadNode.Next;
		}
		positionInCurrentBuffer = 0;
	}
}
