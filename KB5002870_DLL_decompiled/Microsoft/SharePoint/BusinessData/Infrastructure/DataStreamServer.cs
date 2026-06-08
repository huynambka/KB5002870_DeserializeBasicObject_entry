using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Permissions;
using Microsoft.BusinessData.MetadataModel.Collections;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.BusinessData.Infrastructure;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
internal abstract class DataStreamServer : Stream
{
	private LinkedList<byte[]> buffer;

	private int bufferIndex;

	public override bool CanRead => true;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override long Length => -1L;

	public override long Position
	{
		get
		{
			return -1L;
		}
		set
		{
		}
	}

	private bool EOS
	{
		get
		{
			if (buffer.Count == 0)
			{
				CheckBuffer();
			}
			return buffer.Count == 0;
		}
	}

	protected DataStreamServer()
	{
		buffer = new LinkedList<byte[]>();
		bufferIndex = 0;
	}

	public override void Flush()
	{
	}

	public void PushData(byte[] data)
	{
		buffer.AddLast(data);
	}

	protected abstract void CheckBuffer();

	private void MoveToNextSegment()
	{
		if (buffer.Count > 0)
		{
			buffer.RemoveFirst();
			bufferIndex = 0;
			CheckBuffer();
		}
	}

	public override int Read(byte[] inbuffer, int offset, int count)
	{
		if (EOS)
		{
			return 0;
		}
		int num = buffer.First.Value.Length - bufferIndex;
		int num2 = 0;
		while (count != 0 && !EOS)
		{
			if (num >= count)
			{
				Array.Copy(buffer.First.Value, bufferIndex, inbuffer, offset, count);
				num2 += count;
				bufferIndex += count;
				if (num == count)
				{
					CheckBuffer();
					MoveToNextSegment();
				}
				count = 0;
			}
			else
			{
				Array.Copy(buffer.First.Value, bufferIndex, inbuffer, offset, num);
				num2 += num;
				count -= num;
				offset += num;
				MoveToNextSegment();
				if (!EOS)
				{
					num = buffer.First.Value.Length;
				}
			}
		}
		return num2;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] bufferToReadFrom, int offset, int count)
	{
		if (count != 0)
		{
			byte[] array = new byte[count];
			Array.Copy(bufferToReadFrom, offset, array, 0, count);
			PushData(array);
		}
	}

	public abstract void SetStreamData(object[] data, IParameterCollection p);
}
