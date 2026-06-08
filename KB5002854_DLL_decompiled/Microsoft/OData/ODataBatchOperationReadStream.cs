using System;

namespace Microsoft.OData;

internal abstract class ODataBatchOperationReadStream : ODataBatchOperationStream
{
	private sealed class ODataBatchOperationReadStreamWithLength : ODataBatchOperationReadStream
	{
		private int length;

		internal ODataBatchOperationReadStreamWithLength(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener, int length)
			: base(batchReaderStream, listener)
		{
			ExceptionUtils.CheckIntegerNotNegative(length, "length");
			this.length = length;
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			ExceptionUtils.CheckArgumentNotNull(buffer, "buffer");
			ExceptionUtils.CheckIntegerNotNegative(offset, "offset");
			ExceptionUtils.CheckIntegerNotNegative(count, "count");
			ValidateNotDisposed();
			if (length == 0)
			{
				return 0;
			}
			int num = batchReaderStream.ReadWithLength(buffer, offset, Math.Min(count, length));
			length -= num;
			return num;
		}
	}

	private sealed class ODataBatchOperationReadStreamWithDelimiter : ODataBatchOperationReadStream
	{
		private bool exhausted;

		internal ODataBatchOperationReadStreamWithDelimiter(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener)
			: base(batchReaderStream, listener)
		{
		}

		public override int Read(byte[] buffer, int offset, int count)
		{
			ExceptionUtils.CheckArgumentNotNull(buffer, "buffer");
			ExceptionUtils.CheckIntegerNotNegative(offset, "offset");
			ExceptionUtils.CheckIntegerNotNegative(count, "count");
			ValidateNotDisposed();
			if (exhausted)
			{
				return 0;
			}
			int num = batchReaderStream.ReadWithDelimiter(buffer, offset, count);
			if (num < count)
			{
				exhausted = true;
			}
			return num;
		}
	}

	protected ODataBatchReaderStream batchReaderStream;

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

	internal ODataBatchOperationReadStream(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener)
		: base(listener)
	{
		this.batchReaderStream = batchReaderStream;
	}

	public override void Flush()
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

	internal static ODataBatchOperationReadStream Create(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener, int length)
	{
		return new ODataBatchOperationReadStreamWithLength(batchReaderStream, listener, length);
	}

	internal static ODataBatchOperationReadStream Create(ODataBatchReaderStream batchReaderStream, IODataBatchOperationListener listener)
	{
		return new ODataBatchOperationReadStreamWithDelimiter(batchReaderStream, listener);
	}
}
