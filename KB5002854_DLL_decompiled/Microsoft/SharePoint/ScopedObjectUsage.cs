using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class ScopedObjectUsage<T> : List<T>, IDisposable
{
	public delegate void UsageCloser(T value, ScopedObjectUsage<T> wrapper);

	private T value;

	private UsageCloser usageCloser;

	private bool hasBeenDisposed;

	public ScopedObjectUsage(T value, UsageCloser usageCloser)
	{
		Verify.ArgumentNotNullTag(1717909300u, ULSCat.msoulscat_WSS_General, value, "instance");
		Verify.ArgumentNotNullTag(1717909301u, ULSCat.msoulscat_WSS_General, usageCloser, "usageCloser");
		this.value = value;
		this.usageCloser = usageCloser;
	}

	~ScopedObjectUsage()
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
			if (usageCloser != null)
			{
				usageCloser(value, this);
			}
			else
			{
				ULS.SendTraceTag(946353761u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "ScopedObjectUsage instance being disposed has a null 'usageCloser' value and can't finish using the object being wrapped.", base.Count);
			}
		}
		hasBeenDisposed = true;
	}
}
