using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class OutputCacheItem
{
	private static readonly TimeSpan LockTimeout = TimeSpan.FromSeconds(60.0);

	private readonly string key;

	private readonly string etag;

	private string documentETag;

	private string bundleKey;

	public string ETag => etag;

	public string DocumentETag => documentETag;

	public string BundleKey => bundleKey;

	public OutputCacheItem(string key)
	{
		this.key = key;
		etag = ETagHelper.CreateETag();
	}

	private OutputCacheItem(string key, string etag)
	{
		this.key = key;
		this.etag = etag;
	}

	public OutputCacheItem UpdateAndClone(string documentETagToUpdate, string bundleKeyToUpdate)
	{
		ULS.SendTraceTag(1443649u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCacheItem.UpdateAndClone(ETag={0}, DocumentETag={1}, BundleKey={2})", etag, documentETagToUpdate, bundleKeyToUpdate);
		if (documentETagToUpdate == null)
		{
			throw new ArgumentNullException("documentETagToUpdate");
		}
		documentETag = documentETagToUpdate;
		bundleKey = bundleKeyToUpdate;
		return Clone();
	}

	public void EnterLock(out bool lockHeld)
	{
		lockHeld = true;
		if (Monitor.TryEnter(this, LockTimeout))
		{
			ULS.SendTraceTag(1443650u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCacheItem.EnterLock(OutputETag={0})", etag);
			return;
		}
		lockHeld = false;
		try
		{
			ULS.SendTraceTag(1443651u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "OutputCacheItem.EnterLock(OutputETag={0}): Timeout", etag);
		}
		finally
		{
			OutputCache.Remove(key);
		}
		ULSEvent.eventVsrvTimeoutExceeded.Send();
		throw new TimeoutException();
	}

	public void ExitLock(ref bool lockHeld)
	{
		if (lockHeld)
		{
			Monitor.Exit(this);
			lockHeld = false;
			ULS.SendTraceTag(1443652u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "OutputCacheItem.ExitLock(OutputETag={0})", etag);
		}
	}

	private OutputCacheItem Clone()
	{
		OutputCacheItem outputCacheItem = new OutputCacheItem(key, etag);
		outputCacheItem.documentETag = documentETag;
		outputCacheItem.bundleKey = bundleKey;
		return outputCacheItem;
	}
}
