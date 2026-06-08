using System;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class ScopedObject<T> : IDisposable
{
	public delegate void WrappedObjectCloser(T value, ScopedObject<T> wrapper);

	private WrappedObjectCloser closer;

	private T value;

	private bool hasBeenDisposed;

	public T Value => value;

	public ScopedObject(T value, WrappedObjectCloser closer)
	{
		Verify.ArgumentNotNullTag(1717909299u, ULSCat.msoulscat_WSS_General, value, "value");
		this.value = value;
		this.closer = closer;
	}

	~ScopedObject()
	{
		Dispose(isDisposing: false);
	}

	public void Dispose()
	{
		Dispose(isDisposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool isDisposing)
	{
		if (!hasBeenDisposed && isDisposing)
		{
			if (closer != null)
			{
				closer(value, this);
			}
			else
			{
				ULS.SendTraceTag(946353507u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ScopedObject instance being disposed has a null 'closer' value and can't close the object being wrapped before it too is disposed.");
			}
			if (value is IDisposable disposable)
			{
				disposable.Dispose();
			}
			value = default(T);
		}
		hasBeenDisposed = true;
	}
}
