using System;
using System.Threading;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal sealed class Bundle : IDisposable
{
	internal sealed class MemoryBundle
	{
		private readonly BundleData data;

		private readonly EventSyncPair[] events;

		internal BundleData Data => data;

		internal MemoryBundle()
		{
			data = BundleData.FromParts(new byte[5][]);
			events = new EventSyncPair[5];
			for (int i = 0; i < 5; i = checked(i + 1))
			{
				events[i] = new EventSyncPair();
			}
		}

		internal byte[] GetItemData(int index)
		{
			ULS.SendTraceTag(1680480u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "MemoryBundle.GetItemData(index={0})", index);
			WaitForItemReady(index);
			return data.GetPart(index);
		}

		internal void WaitForItemReady(int index)
		{
			ULS.SendTraceTag(1680481u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.WaitForItemReady(index={0})", index);
			EventSyncPair eventSyncPair = events[index];
			if (eventSyncPair == null)
			{
				return;
			}
			lock (eventSyncPair.Sync)
			{
				EventSyncPair eventSyncPair2 = events[index];
				if (eventSyncPair2 != null && !eventSyncPair2.Event.WaitOne(ItemTimeout))
				{
					ULSEvent.eventVsrvTimeoutExceeded.Send();
					throw new TimeoutException("Item ready timeout.");
				}
			}
		}

		internal void OnItemReady(int index, byte[] itemData)
		{
			ULS.SendTraceTag(1680482u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.OnItemReady(index={0})", index);
			EventSyncPair eventSyncPair = events[index];
			if (eventSyncPair != null)
			{
				data.SetPart(index, itemData);
				eventSyncPair.Event.Set();
				lock (eventSyncPair.Sync)
				{
					events[index] = null;
				}
				eventSyncPair.Event.Dispose();
			}
		}

		internal void OnItemsReady()
		{
			for (int i = 0; i < events.Length; i = checked(i + 1))
			{
				try
				{
					OnItemReady(i, null);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(1680483u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.OnItemReady(index={0}): Exception={1}", i, ex.ToString());
					throw;
				}
			}
		}
	}

	private class EventSyncPair
	{
		internal ManualResetEvent Event { get; set; }

		internal object Sync { get; set; }

		internal EventSyncPair()
		{
			Event = new ManualResetEvent(initialState: false);
			Sync = new object();
		}
	}

	internal const int ItemCount = 5;

	private static readonly TimeSpan ItemTimeout = TimeSpan.FromSeconds(60.0);

	private static readonly TimeSpan FileTimeout = TimeSpan.FromSeconds(120.0);

	private readonly string key;

	private readonly string etag;

	private long byteCount;

	private int refCount;

	private Bundle previous;

	private Bundle next;

	private volatile MemoryBundle memoryBundle;

	private volatile EventSyncPair fileEvent;

	private volatile bool disposed;

	internal string Key
	{
		get
		{
			CheckDisposed();
			return key;
		}
	}

	internal string ETag
	{
		get
		{
			CheckDisposed();
			return etag;
		}
	}

	internal long ByteCount
	{
		get
		{
			CheckDisposed();
			return Interlocked.Read(ref byteCount);
		}
		set
		{
			CheckDisposed();
			if (value == 0)
			{
				throw new ArgumentException(null, "value");
			}
			if (0 != Interlocked.CompareExchange(ref byteCount, value, 0L))
			{
				throw new InvalidOperationException();
			}
		}
	}

	internal Bundle Previous
	{
		get
		{
			CheckDisposed();
			return previous;
		}
		set
		{
			CheckDisposed();
			previous = value;
		}
	}

	internal Bundle Next
	{
		get
		{
			CheckDisposed();
			return next;
		}
		set
		{
			CheckDisposed();
			next = value;
		}
	}

	internal MemoryBundle QuickBundle => memoryBundle;

	public Bundle(string key)
	{
		this.key = key;
		etag = ETagHelper.CreateETag();
	}

	~Bundle()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	internal int AddRef()
	{
		CheckDisposed();
		int num = Interlocked.Increment(ref refCount);
		ULS.SendTraceTag(1443491u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.AddRef(ETag={0}): RefCount={1}", etag, num);
		return num;
	}

	internal void Release()
	{
		CheckDisposed();
		int num = Interlocked.Decrement(ref refCount);
		ULS.SendTraceTag(1443520u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.Release(ETag={0}): RefCount={1}", etag, num);
		if (num <= 0)
		{
			Dispose();
		}
	}

	internal byte[] GetItemData(int index)
	{
		CheckDisposed();
		MemoryBundle memoryBundle = this.memoryBundle;
		if (memoryBundle != null)
		{
			return memoryBundle.GetItemData(index);
		}
		return DiskCache.ReadBundlePart(this, index);
	}

	internal bool BeginAggregate()
	{
		CheckDisposed();
		ULS.SendTraceTag(1680474u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.BeginAggregate(ETag={0})", etag);
		if (ByteCount == 0 && fileEvent == null)
		{
			lock (this)
			{
				if (ByteCount == 0 && fileEvent == null)
				{
					fileEvent = new EventSyncPair();
					memoryBundle = new MemoryBundle();
					ULS.SendTraceTag(1680475u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.BeginAggregate(ETag={0}): true", etag);
					return true;
				}
			}
		}
		ULS.SendTraceTag(1680476u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.BeginAggregate(ETag={0}): false", etag);
		return false;
	}

	internal void EndAggregate()
	{
		CheckDisposed();
		ULS.SendTraceTag(1680477u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.EndAggregate(ETag={0}, ByteCount={1})", etag, ByteCount);
		if (ByteCount == 0)
		{
			ByteCount = -1L;
		}
		if (ByteCount < 0)
		{
			DiskCache.Remove(key);
		}
		memoryBundle?.OnItemsReady();
		EventSyncPair eventSyncPair = fileEvent;
		if (eventSyncPair != null)
		{
			eventSyncPair.Event.Set();
			memoryBundle = null;
			lock (eventSyncPair.Sync)
			{
				fileEvent = null;
			}
			eventSyncPair.Event.Dispose();
		}
	}

	internal void WaitForFileReady()
	{
		CheckDisposed();
		ULS.SendTraceTag(1680478u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "Bundle.WaitForFileReady");
		EventSyncPair eventSyncPair = fileEvent;
		if (eventSyncPair == null)
		{
			return;
		}
		lock (eventSyncPair.Sync)
		{
			EventSyncPair eventSyncPair2 = fileEvent;
			if (eventSyncPair2 != null && !eventSyncPair2.Event.WaitOne(FileTimeout))
			{
				ULSEvent.eventVsrvTimeoutExceeded.Send();
				throw new TimeoutException("File ready timeout.");
			}
		}
	}

	private void Dispose(bool disposing)
	{
		ULS.SendTraceTag(1680479u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Medium, "Bundle.Dispose(disposing={0})", disposing);
		if (!disposed)
		{
			CleanupWorker.EnqueueFile(DiskCache.CreateBundlePath(etag), byteCount);
			CleanupWorker.Wake();
			fileEvent?.Event.Dispose();
			disposed = true;
		}
	}

	private void CheckDisposed()
	{
		if (disposed)
		{
			throw new ObjectDisposedException(etag);
		}
	}
}
