using System;

namespace Microsoft.Office.Visio.Server.IO;

internal class FileSaveNativeIniter : IDisposable
{
	private bool isInited;

	private bool disposed;

	public bool Init()
	{
		if (!isInited)
		{
			isInited = DomSerializer.LibraryInit();
		}
		return isInited;
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposed)
		{
			if (isInited)
			{
				DomSerializer.LibraryUninit();
				isInited = false;
			}
			disposed = true;
		}
	}

	~FileSaveNativeIniter()
	{
		Dispose(disposing: false);
	}
}
