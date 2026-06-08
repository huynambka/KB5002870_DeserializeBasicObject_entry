using System;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.FileStore;

internal class DisposableLockBytes : IDisposable
{
	private IClose _closeable;

	public DisposableLockBytes(ILockBytes lockBytes)
	{
		_closeable = lockBytes as IClose;
		if (_closeable == null)
		{
			ULS.SendTraceTag(21116376u, ULSCat.msoulscat_WSS_Cobalt, ULSTraceLevel.High, "input ILockBytes is not closeable.");
		}
	}

	public void Dispose()
	{
		if (_closeable != null)
		{
			_closeable.Close();
		}
		_closeable = null;
	}
}
