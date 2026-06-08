using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.OData;

internal sealed class ODataBatchOperationWriteStream : ODataBatchOperationStream
{
	private Stream batchStream;

	public override bool CanRead => false;

	public override bool CanSeek => false;

	public override bool CanWrite => true;

	public override long Length
	{
		get
		{
			ValidateNotDisposed();
			return batchStream.Length;
		}
	}

	public override long Position
	{
		get
		{
			ValidateNotDisposed();
			return batchStream.Position;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	internal ODataBatchOperationWriteStream(Stream batchStream, IODataBatchOperationListener listener)
		: base(listener)
	{
		this.batchStream = batchStream;
	}

	public override void SetLength(long value)
	{
		ValidateNotDisposed();
		batchStream.SetLength(value);
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		ValidateNotDisposed();
		batchStream.Write(buffer, offset, count);
	}

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
	{
		ValidateNotDisposed();
		return batchStream.WriteAsync(buffer, offset, count, cancellationToken);
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}

	public override void Flush()
	{
		ValidateNotDisposed();
		batchStream.Flush();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			batchStream = null;
		}
		base.Dispose(disposing);
	}
}
