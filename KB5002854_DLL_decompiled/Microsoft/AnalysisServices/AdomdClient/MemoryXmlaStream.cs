using System;
using System.IO;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class MemoryXmlaStream : XmlaStream
{
	private MemoryStream baseStream;

	private DataType streamDataType;

	public override long Length => baseStream.Length;

	internal MemoryXmlaStream(DataType streamDataType)
	{
		baseStream = new MemoryStream();
		this.streamDataType = streamDataType;
	}

	~MemoryXmlaStream()
	{
		InternalDispose(disposing: false);
	}

	public override void WriteEndOfMessage()
	{
		throw new NotImplementedException();
	}

	public override void Skip()
	{
		throw new NotImplementedException();
	}

	public override DataType GetResponseDataType()
	{
		return streamDataType;
	}

	public override DataType GetRequestDataType()
	{
		return streamDataType;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return baseStream.Seek(offset, origin);
	}

	public override void Flush()
	{
		baseStream.Flush();
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		return baseStream.Read(buffer, offset, count);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		baseStream.Write(buffer, offset, count);
	}

	public override void Dispose()
	{
		InternalDispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void InternalDispose(bool disposing)
	{
		if (disposed)
		{
			return;
		}
		if (disposing)
		{
			try
			{
				if (baseStream != null)
				{
					baseStream.Dispose();
				}
			}
			catch
			{
			}
		}
		disposed = true;
	}
}
