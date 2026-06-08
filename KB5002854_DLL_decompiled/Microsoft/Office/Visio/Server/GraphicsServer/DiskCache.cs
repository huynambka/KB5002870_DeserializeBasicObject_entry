using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web;
using System.Web.Caching;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;

namespace Microsoft.Office.Visio.Server.GraphicsServer;

internal static class DiskCache
{
	internal const string DefaultRootDirectory = "Microsoft\\SharePoint\\VisioServiceApp";

	private const string DirectoryNamePrefix = "VisioCache";

	private const string DirectorySearchPattern = "VisioCache*";

	private const string FileNamePrefix = "VisioBundle";

	private const string FileExtension = ".cache";

	private const string KeyFormat = "VisioBundleCache?Data={0}&Page={1}&File={2}&Hc={3}";

	private static readonly object syncObject = new object();

	private static string rootDirectory;

	private static long maxByteCount;

	private static long totalByteCount;

	private static Bundle first;

	private static Cache MemoryCache => HttpRuntime.Cache;

	public static void Start(string location, long maxSize)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		ULS.SendTraceTag(1443549u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.Start(Location={0}, MaxSize={1})", location, maxSize);
		if (maxSize < 0)
		{
			throw new ArgumentException(null, "maxSize");
		}
		maxByteCount = maxSize;
		if (rootDirectory != null)
		{
			throw new InvalidOperationException();
		}
		bool isDefaultLocation = false;
		if (string.IsNullOrEmpty(location))
		{
			isDefaultLocation = true;
			location = ResourceUtils.GetRootResourceFolder();
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			if (isDefaultLocation)
			{
				if (!Directory.Exists(location))
				{
					Directory.CreateDirectory(location);
				}
			}
			else if (!Directory.Exists(location))
			{
				throw new DirectoryNotFoundException();
			}
			CleanDebris(location);
			rootDirectory = CreateRootDirectory(location);
		});
		ULS.SendTraceTag(1443550u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.Start: RootDirectory={0}", rootDirectory);
		CleanupWorker.Start();
	}

	public static void Shutdown()
	{
		ULS.SendTraceTag(1443551u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.Shutdown");
		if (rootDirectory != null)
		{
			CleanupWorker.EnqueueDirectory(rootDirectory);
		}
		CleanupWorker.Shutdown();
	}

	public static string CreateKey(string documentETag, long pageId, string dataTag, HighContrastSettings hcSettings)
	{
		string text = "";
		if (documentETag == null)
		{
			throw new ArgumentNullException("documentETag");
		}
		if (pageId < 0)
		{
			throw new ArgumentException(null, "pageId");
		}
		if (dataTag == null)
		{
			throw new ArgumentNullException("dataTag");
		}
		if (hcSettings != null && hcSettings.IsHighContrast)
		{
			text = hcSettings.BackgroundColor + hcSettings.ForegroundColor;
		}
		return string.Format(CultureInfo.InvariantCulture, "VisioBundleCache?Data={0}&Page={1}&File={2}&Hc={3}", dataTag, pageId, documentETag, text);
	}

	public static Bundle Get(string key)
	{
		Bundle bundle;
		lock (syncObject)
		{
			bundle = (Bundle)MemoryCache.Get(key);
			if (bundle != null)
			{
				LinkedListMoveLast(bundle);
				bundle.AddRef();
			}
		}
		if (bundle != null)
		{
			ULS.SendTraceTag(1443552u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.Get(Key={0}): Bundle ETag={1} existing.", key, bundle.ETag);
		}
		return bundle;
	}

	public static Bundle AddOrGetExisting(string key, TimeSpan cacheAge)
	{
		Bundle bundle2;
		if (!cacheAge.Equals(TimeSpan.Zero))
		{
			Bundle bundle = new Bundle(key);
			try
			{
				bundle.AddRef();
				lock (syncObject)
				{
					bundle2 = (Bundle)MemoryCache.Add(key, bundle, null, DateTime.UtcNow.Add(cacheAge), Cache.NoSlidingExpiration, CacheItemPriority.Normal, OnBundleRemoved);
					if (bundle2 == null)
					{
						bundle2 = bundle;
						bundle = null;
					}
					LinkedListMoveLast(bundle2);
					bundle2.AddRef();
					if (bundle != null)
					{
						ULS.SendTraceTag(1443553u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.AddOrGetExisting(Key={0}, CacheAge={1}): Bundle ETag={2} existing.", key, cacheAge, bundle2.ETag);
					}
					else
					{
						ULS.SendTraceTag(1443554u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.AddOrGetExisting(Key={0}, CacheAge={1}): Bundle ETag={2} created and added.", key, cacheAge, bundle2.ETag);
					}
				}
			}
			finally
			{
				bundle?.Dispose();
			}
		}
		else
		{
			Bundle bundle3 = new Bundle(null);
			try
			{
				bundle3.AddRef();
				ULS.SendTraceTag(1443555u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.AddOrGetExisting(Key={0}, CacheAge={1}): Bundle ETag={2} created.", key, cacheAge, bundle3.ETag);
				bundle2 = bundle3;
				bundle3 = null;
			}
			finally
			{
				bundle3?.Dispose();
			}
		}
		return bundle2;
	}

	public static void Remove(string key)
	{
		if (key != null)
		{
			MemoryCache.Remove(key);
		}
	}

	public static string CreateBundlePath(string etag)
	{
		return Path.Combine(rootDirectory, "VisioBundle" + etag + ".cache");
	}

	public static byte[] ReadBundlePart(Bundle bundle, int index)
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		CodeToRunElevated val = null;
		byte[] part = null;
		string path = CreateBundlePath(bundle.ETag);
		string key = bundle.Key;
		ULS.SendTraceTag(1443584u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.ReadBundlePart(ETag={0}, Path={1})", bundle.ETag, path);
		bundle.WaitForFileReady();
		bool flag = false;
		try
		{
			if (bundle.ByteCount <= 0)
			{
				ULSEvent.eventVsrvCacheNotFound.Send();
				throw new FileNotFoundException(path);
			}
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					part = BundleData.ReadPart(path, index);
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
			if (part != null)
			{
				flag = true;
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1443585u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "DiskCache.ReadBundlePart(Path={0}): Exception={1}", path, ex.ToString());
			throw;
		}
		finally
		{
			if (!flag)
			{
				Remove(key);
			}
		}
		return part;
	}

	public static void WriteBundleData(Bundle bundle, BundleData bundleData)
	{
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		CodeToRunElevated val = null;
		if (bundle.ByteCount != 0)
		{
			throw new ArgumentException(null, "bundle");
		}
		string path = CreateBundlePath(bundle.ETag);
		long byteCount = bundleData.ByteCount;
		ULS.SendTraceTag(1443586u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.WriteBundle(ETag={0}, Path={1}, ByteCount={2})", bundle.ETag, path, byteCount);
		bool flag = false;
		bool updated = false;
		try
		{
			long requiredTotalByteCount = UpdateTotalByteCount(byteCount, out updated);
			if (TryEnforceMaxByteCount(requiredTotalByteCount, bundle))
			{
				if (val == null)
				{
					val = (CodeToRunElevated)delegate
					{
						try
						{
							bundleData.WriteFile(path);
						}
						catch (DirectoryNotFoundException ex2)
						{
							ULS.SendTraceTag(7948313u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "DiskCache.WriteBundle DirException={0}", ex2.ToString());
							Directory.CreateDirectory(Path.GetDirectoryName(path));
							bundleData.WriteFile(path);
						}
					};
				}
				SPSecurity.RunWithElevatedPrivileges(val);
				flag = true;
				return;
			}
			throw new IOException("DiskCache limit reached. Unable to create space.");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1443587u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.High, "DiskCache.WriteBundle(Path={0}): Exception={1}", path, ex.ToString());
			throw;
		}
		finally
		{
			if (flag)
			{
				bundle.ByteCount = byteCount;
			}
			else
			{
				if (updated)
				{
					UpdateTotalByteCount(checked(-byteCount));
				}
				bundle.ByteCount = -1L;
			}
		}
	}

	public static long UpdateTotalByteCount(long byteCount)
	{
		return Interlocked.Add(ref totalByteCount, byteCount);
	}

	public static long UpdateTotalByteCount(long byteCount, out bool updated)
	{
		long result;
		try
		{
		}
		finally
		{
			result = Interlocked.Add(ref totalByteCount, byteCount);
			updated = true;
		}
		return result;
	}

	private static void CleanDebris(string location)
	{
		if (Directory.Exists(location))
		{
			string[] directories = Directory.GetDirectories(location, "VisioCache*", SearchOption.TopDirectoryOnly);
			for (int i = 0; i < directories.Length; i = checked(i + 1))
			{
				CleanupWorker.EnqueueDirectory(directories[i]);
			}
		}
	}

	private static string CreateRootDirectory(string location)
	{
		string path = "VisioCache" + Guid.NewGuid().ToString();
		string path2 = Path.Combine(location, path);
		DirectoryInfo directoryInfo = Directory.CreateDirectory(path2);
		return directoryInfo.FullName;
	}

	private static void OnBundleRemoved(string key, object value, CacheItemRemovedReason reason)
	{
		Bundle bundle = (Bundle)value;
		string eTag = bundle.ETag;
		lock (syncObject)
		{
			LinkedListRemove(bundle);
			bundle.Release();
		}
		ULS.SendTraceTag(1443588u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.OnBundleRemoved(Key={0}, ETag={1}, Reason={2})", key, eTag, reason);
	}

	private static void LinkedListMoveLast(Bundle bundle)
	{
		if (bundle.Key == null)
		{
			throw new ArgumentException(null, "bundle");
		}
		try
		{
			ULS.SendTraceTag(1443589u, ULSCat.msoulscat_VSRV_VisioGraphicsService, ULSTraceLevel.Verbose, "DiskCache.LinkedListMoveLast(Key={0}, ETag={0})", bundle.Key, bundle.ETag);
		}
		finally
		{
			LinkedListMoveLastImpl(bundle);
		}
	}

	private static void LinkedListMoveLastImpl(Bundle node)
	{
		if (first == null)
		{
			first = node;
			first.Next = first;
			first.Previous = first;
		}
		else if (node == first)
		{
			first = first.Next;
		}
		else if (node != first.Previous)
		{
			if (node.Previous != null)
			{
				node.Previous.Next = node.Next;
			}
			if (node.Next != null)
			{
				node.Next.Previous = node.Previous;
			}
			node.Previous = first.Previous;
			node.Next = first;
			node.Previous.Next = node;
			node.Next.Previous = node;
		}
	}

	private static void LinkedListRemove(Bundle bundle)
	{
		try
		{
		}
		finally
		{
			LinkedListRemoveImpl(bundle);
		}
	}

	private static void LinkedListRemoveImpl(Bundle node)
	{
		if (node == first)
		{
			if (node == first.Previous)
			{
				first = null;
			}
			else
			{
				first.Next.Previous = first.Previous;
				first.Previous.Next = first.Next;
				first = first.Next;
			}
		}
		else
		{
			if (node.Previous != null)
			{
				node.Previous.Next = node.Next;
			}
			if (node.Next != null)
			{
				node.Next.Previous = node.Previous;
			}
		}
		node.Previous = null;
		node.Next = null;
	}

	private static bool TryEnforceMaxByteCount(long requiredTotalByteCount, Bundle bundle)
	{
		while (first != null && !object.ReferenceEquals(first, bundle) && requiredTotalByteCount > maxByteCount)
		{
			requiredTotalByteCount = checked(requiredTotalByteCount - first.ByteCount);
			Remove(first.Key);
		}
		return requiredTotalByteCount <= maxByteCount;
	}
}
