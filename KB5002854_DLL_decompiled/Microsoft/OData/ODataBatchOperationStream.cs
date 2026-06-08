using System;
using System.IO;

namespace Microsoft.OData;

internal abstract class ODataBatchOperationStream : Stream
{
	private IODataBatchOperationListener listener;

	internal ODataBatchOperationStream(IODataBatchOperationListener listener)
	{
		this.listener = listener;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		throw new NotSupportedException();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && listener != null)
		{
			listener.BatchOperationContentStreamDisposed();
			listener = null;
		}
		base.Dispose(disposing);
	}

	protected void ValidateNotDisposed()
	{
		if (listener == null)
		{
			throw new ObjectDisposedException(null, Strings.ODataBatchOperationStream_Disposed);
		}
	}
}
