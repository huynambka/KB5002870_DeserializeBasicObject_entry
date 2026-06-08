using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web;
using System.Web.Hosting;
using System.Xml;
using Microsoft.Office.Audit.Schema;
using Microsoft.Office.Audit.Schema.SLAPI;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Security;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.ReliabilityMonitoring;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Publishing;

internal class BlobCache : IRegisteredObject
{
	internal class HttpByteRange
	{
		private long firstByte = -1L;

		private long lastByte = -1L;

		private long fileSize = -1L;

		internal long FirstByte
		{
			get
			{
				if (IsValidRange)
				{
					if (firstByte == -1)
					{
						if (lastByte == -1)
						{
							return 0L;
						}
						return checked(fileSize - lastByte);
					}
					return firstByte;
				}
				return 0L;
			}
		}

		internal long LastByte
		{
			get
			{
				checked
				{
					if (IsValidRange)
					{
						if (lastByte == -1)
						{
							return fileSize - 1;
						}
						if (firstByte != -1)
						{
							return lastByte;
						}
						return fileSize - 1;
					}
					return fileSize - 1;
				}
			}
		}

		internal long ByteCount => checked(LastByte - FirstByte + 1);

		internal bool IsRange
		{
			get
			{
				if (IsValidRange)
				{
					if (firstByte == -1)
					{
						return lastByte != -1;
					}
					return true;
				}
				return false;
			}
		}

		internal bool IsValidRange
		{
			get
			{
				bool result = true;
				if (firstByte < -1 || firstByte >= fileSize || lastByte < -1 || lastByte >= fileSize)
				{
					result = false;
				}
				else if (firstByte != -1 && lastByte != -1 && firstByte > lastByte)
				{
					result = false;
				}
				return result;
			}
		}

		internal long FileSize
		{
			get
			{
				return fileSize;
			}
			set
			{
				fileSize = value;
			}
		}

		private HttpByteRange(long fileSize)
		{
			this.fileSize = fileSize;
		}

		private HttpByteRange(long firstByte, long lastByte, long fileSize)
		{
			this.firstByte = firstByte;
			this.lastByte = lastByte;
			this.fileSize = fileSize;
		}

		internal static HttpByteRange GetByteRange(HttpContext context, long fileSize)
		{
			string text = context.Request.Headers["Range"];
			checked
			{
				if (!string.IsNullOrEmpty(text) && text.StartsWith("bytes=", StringComparison.OrdinalIgnoreCase) && !text.Contains(","))
				{
					ULS.SendTraceTag(946698289u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Looks like a byte range request: {0}", text);
					bool flag = false;
					string text2 = text.Substring(text.IndexOf('=') + 1);
					string[] array = text2.Split("-".ToCharArray());
					if (array.Length == 2)
					{
						long result = -1L;
						long result2 = -1L;
						if (!string.IsNullOrEmpty(array[0]) && (!long.TryParse(array[0], out result) || result < 0 || result >= fileSize))
						{
							ULS.SendTraceTag(946698290u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "ByteRange: first token invalid: {0}", array[0]);
							flag = true;
						}
						if (!flag && string.IsNullOrEmpty(array[1]))
						{
							if (result == -1)
							{
								ULS.SendTraceTag(946698291u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "ByteRange: neither start nor end found.");
								flag = true;
							}
						}
						else if (!long.TryParse(array[1], out result2) || result2 < 0)
						{
							ULS.SendTraceTag(946698292u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "ByteRange: second token invalid: '{0}'.", array[1]);
							flag = true;
						}
						else if (result2 >= fileSize)
						{
							ULS.SendTraceTag(946698293u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Byte range received with second value out of range: {0}.  Falling back to end of file.", result2);
							result2 = fileSize - 1;
						}
						if (!flag && result != -1 && result2 != -1 && result > result2)
						{
							ULS.SendTraceTag(946698294u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "ByteRange: both tokens present but second bigger than first.");
							flag = true;
						}
						if (!flag)
						{
							ULS.SendTraceTag(946698295u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "ByteRange: valid range (start: {0}, end: {1}, fileSize: {2}.", result, result2, fileSize);
							return new HttpByteRange(result, result2, fileSize);
						}
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					ULS.SendTraceTag(946698296u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Invalid byte range or byte-range-set with multiple byte-range-specs: '{0}'.  Falling back to whole file.", text);
				}
				return new HttpByteRange(fileSize);
			}
		}

		internal void SetToFullFile()
		{
			firstByte = -1L;
			lastByte = -1L;
		}

		public override string ToString()
		{
			return "bytes " + FirstByte.ToString(CultureInfo.InvariantCulture) + "-" + LastByte.ToString(CultureInfo.InvariantCulture) + "/" + FileSize.ToString(CultureInfo.InvariantCulture);
		}
	}

	public class WebConfigAttributes
	{
		public const string Enabled = "enabled";

		public const string Location = "location";

		public const string Path = "path";

		public const string MaxSize = "maxSize";

		public const string ChangeCheckInterval = "changeCheckInterval";

		public const string PolicyCheckInterval = "policyCheckInterval";

		public const string WriteIndexInterval = "writeIndexInterval";

		public const string MaxAge = "max-age";

		public const string InstanceId = "INSTANCE_ID";

		public const string DeleteOldCacheFolders = "deleteOldCacheFolders";

		public const string DeleteCheckedInFiles = "deleteCheckedInFiles";

		public const string LargeFileSize = "largeFileSize";

		public const string ReadChunkSize = "readChunkSize";

		public const string MaxConcurrentLargeRequests = "throttleLimit";

		public const string BrowserFileHandling = "browserFileHandling";

		public const string BlobThrottlingEnabled = "blobThrottlingEnabled";

		public const string BlobThrottlingThreshold = "blobThrottlingThreshold";

		public const string BlobThrottleOnlyAnonymous = "blobThrottleAnonymousOnly";

		public const string BlobThrottleOnlyNonPublishing = "blobThrottleNonPublishingOnly";

		public const string DebugMode = "debugMode";

		internal const string ImageRenditionMaxFileSize = "imageRenditionMaxFileSize";

		internal const string ImageRenditionMaxSourcePixels = "imageRenditionMaxSourcePixels";
	}

	internal class SiteEntry
	{
		private int requestCount;

		private bool isPublishingSite;

		private Guid siteId;

		public int RequestCount => requestCount;

		public Guid SiteId => siteId;

		public bool IsPublishingSite => isPublishingSite;

		public SiteEntry(Guid siteId, bool publishingSite)
		{
			isPublishingSite = publishingSite;
			this.siteId = siteId;
		}

		public void IncrementCount()
		{
			Interlocked.Increment(ref requestCount);
		}

		public void DecrementCount()
		{
			Interlocked.Decrement(ref requestCount);
		}
	}

	internal class HostNamedSites
	{
		private Dictionary<Guid, SiteEntry> sites = new Dictionary<Guid, SiteEntry>();

		private SPAlternateUrlCollection alternateUrls = new SPAlternateUrlCollection();

		private bool isInitialized;

		internal Dictionary<Guid, SiteEntry> Sites => sites;

		internal SPAlternateUrlCollection AlternateUrls => alternateUrls;

		internal bool IsInitialized => isInitialized;

		internal HostNamedSites(SPWebApplication webApp)
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			Initialize(webApp);
		}

		internal void Initialize(string url)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			SPSite val = new SPSite(url);
			try
			{
				Initialize(val.WebApplication);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}

		internal void Initialize(SPWebApplication webApp)
		{
			if ((SPPersistedObject)(object)webApp != (SPPersistedObject)null && !isInitialized)
			{
				ULS.SendTraceTag(1698117993u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Initializing HostNamedSites for web application with id : {0}", ((SPPersistedObject)webApp).Id);
				alternateUrls = webApp.AlternateUrls;
				isInitialized = true;
				ULS.SendTraceTag(1698117994u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "HostNamedSites for web application with id : {0} is initialized", ((SPPersistedObject)webApp).Id);
			}
		}

		internal SiteEntry GetHostNamedSiteEntry(Guid siteId)
		{
			SiteEntry result = null;
			if (isInitialized && Sites != null && Sites.ContainsKey(siteId))
			{
				result = Sites[siteId];
			}
			return result;
		}

		internal bool IsKnownAlternateUrl(Uri requestUri)
		{
			bool result = false;
			if (isInitialized && (SPPersistedObject)(object)AlternateUrls != (SPPersistedObject)null && requestUri != null)
			{
				foreach (SPAlternateUrl alternateUrl in AlternateUrls)
				{
					if (string.Compare(alternateUrl.Uri.Host, requestUri.Host, StringComparison.OrdinalIgnoreCase) == 0 && alternateUrl.Uri.Port == requestUri.Port)
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}

		internal void AddSite(SPSite site, bool isPublishingSite)
		{
			Guid iD = site.ID;
			if (!Sites.ContainsKey(iD))
			{
				Sites.Add(iD, new SiteEntry(iD, isPublishingSite));
			}
		}

		internal static string GetNewLocalPath(Guid siteId, string localPath)
		{
			return string.Format(CultureInfo.InvariantCulture, "sites/{0}/{1}", new object[2]
			{
				siteId.ToString("N"),
				localPath
			});
		}
	}

	internal class BlobThrottlingScope : IDisposable
	{
		private SiteEntry siteEntry;

		private bool isBlobThrottled;

		private bool disposed;

		public BlobThrottlingScope(SiteEntry currentSiteEntry, bool isThrottled)
		{
			siteEntry = currentSiteEntry;
			isBlobThrottled = isThrottled;
			if (siteEntry != null && isBlobThrottled)
			{
				ULS.SendTraceTag(394323u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "BlobThrottlingScope Constructor : Incrementing count for '{0}'. Current Count = '{1}'", siteEntry.SiteId, siteEntry.RequestCount);
				siteEntry.IncrementCount();
			}
		}

		private void Dispose(bool disposing)
		{
			if (disposed || !disposing)
			{
				return;
			}
			if (siteEntry != null && isBlobThrottled)
			{
				ULSTraceLevel level = ULSTraceLevel.VerboseEx;
				int requestCount = siteEntry.RequestCount;
				if (requestCount == 0)
				{
					level = ULSTraceLevel.High;
				}
				ULS.SendTraceTag(394324u, ULSCat.msoulscat_CMS_Caching, level, "BlobThrottlingScope Dispose : Decrementing count for '{0}'. Current Count = '{1}'", siteEntry.SiteId, requestCount);
				siteEntry.DecrementCount();
			}
			disposed = true;
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}
	}

	private enum SQMDataPoints
	{
		TotalCacheSize,
		PercentageOfCacheUseBySize,
		TotalItemsInCache,
		PercentageOfCacheUseByNumber,
		CacheHitPercentage,
		PercentageCacheHitByNumber,
		ItemsOverflowedFromCache,
		PercentageOfItemsOverflowedByNumber
	}

	private class SiteWebsInfo
	{
		internal List<Guid> Webs { get; private set; }

		internal ImageRenditionCollection ImageRenditions { get; set; }

		public SiteWebsInfo()
		{
			Webs = new List<Guid>();
		}
	}

	internal class BlobCacheDiskSizeLogger
	{
		internal class CacheSizeResultForAsync
		{
			private double logicalSizeInMB;

			private double diskSizeInMB;

			private int fileCount;

			public double LogicalSizeInMB
			{
				get
				{
					return logicalSizeInMB;
				}
				set
				{
					logicalSizeInMB = value;
				}
			}

			public double DiskSizeInMB
			{
				get
				{
					return diskSizeInMB;
				}
				set
				{
					diskSizeInMB = value;
				}
			}

			public int FileCount
			{
				get
				{
					return fileCount;
				}
				set
				{
					fileCount = value;
				}
			}

			public CacheSizeResultForAsync(double logicalSize, double diskSize, int count)
			{
				LogicalSizeInMB = logicalSize;
				DiskSizeInMB = diskSize;
				FileCount = count;
			}
		}

		public delegate CacheSizeResultForAsync GetCacheSizeDelegate(string path);

		private const string BlobCacheDiskSizeLoggingEnabled = "BlobCacheDiskSizeLoggingEnabled";

		private const int DefaultDiskClusterSize = 4096;

		private const int MaximumLoggingTimeout = 600000;

		private string cacheDirectoryPath;

		private long maxSize;

		private static Mutex loggerToken = new Mutex(initiallyOwned: false);

		public string CacheDirectoryPath
		{
			get
			{
				return cacheDirectoryPath;
			}
			set
			{
				cacheDirectoryPath = value;
			}
		}

		public long MaxSize
		{
			get
			{
				return maxSize;
			}
			set
			{
				maxSize = value;
			}
		}

		public BlobCacheDiskSizeLogger(string path, long maxSize)
		{
			CacheDirectoryPath = path;
			MaxSize = maxSize;
		}

		public static bool IsEnabled(SPWebApplication webApp)
		{
			bool result = false;
			bool flag = false;
			if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
			{
				return result;
			}
			object obj = ((SPPersistedObject)webApp).Properties["BlobCacheDiskSizeLoggingEnabled"];
			if (obj != null)
			{
				switch (Convert.GetTypeCode(obj))
				{
				case TypeCode.String:
				{
					string value = obj.ToString();
					if (!string.IsNullOrEmpty(value))
					{
						flag = bool.TryParse(value, out result);
						result = flag && result;
					}
					break;
				}
				case TypeCode.Boolean:
					result = (bool)obj;
					break;
				}
			}
			return result;
		}

		[DllImport("kernel32.dll", SetLastError = true)]
		public static extern int GetDiskFreeSpaceW([In][MarshalAs(UnmanagedType.LPWStr)] string lpRootPathName, out uint lpSectorsPerCluster, out uint lpBytesPerSector, out uint lpNumberOfFreeClusters, out uint lpTotalNumberOfClusters);

		public IAsyncResult GetCacheSizeAsynchronous()
		{
			new AsyncCallback(GetBlobCacheSizeAsyncCallBack);
			GetCacheSizeDelegate getCacheSizeDelegate = GetCacheSizeAction;
			ULS.SendTraceTag(3547616u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "BlobCache::GetCacheDiskSize () - Starting async operation for path = '{0}'", CacheDirectoryPath);
			return getCacheSizeDelegate.BeginInvoke(CacheDirectoryPath, GetBlobCacheSizeAsyncCallBack, null);
		}

		public CacheSizeResultForAsync GetCacheSizeAction(string path)
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Expected O, but got Unknown
			long num = 0L;
			long num2 = 0L;
			int num3 = 0;
			try
			{
				loggerToken.WaitOne();
			}
			catch (AbandonedMutexException)
			{
				ULS.SendTraceTag(3547617u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "BlobCacheDiskSizeLogger::GetCacheSizeAction () - Mutex LoggerToken was aborted because the worker thread holding it died without releasing the mutex. We are okay to acquire the mutex");
			}
			checked
			{
				try
				{
					ULS.SendTraceTag(3547618u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "BlobCache::BlobCacheDiskSizeLogger::GetCacheSizeAction () - Got Mutex: LoggerToken");
					SPMonitoredScope val = new SPMonitoredScope("BlobCacheDiskSizeLogger Get Blob Cache Size On Disk", 600000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
					try
					{
						int num4 = 4096;
						uint lpSectorsPerCluster;
						uint lpBytesPerSector;
						uint lpNumberOfFreeClusters;
						int diskFreeSpaceW = GetDiskFreeSpaceW(path, out lpSectorsPerCluster, out lpBytesPerSector, out lpNumberOfFreeClusters, out lpNumberOfFreeClusters);
						if (diskFreeSpaceW == 0)
						{
							ULS.SendTraceTag(3547619u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "BlobCacheDiskSizeLogger.GetDiskFreeSpaceW() - Error when getting disk cluster size with error code: '{0}'", diskFreeSpaceW);
						}
						else
						{
							num4 = (int)(lpSectorsPerCluster * lpBytesPerSector);
							ULS.SendTraceTag(3547648u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "BlobCache::BlobCacheDiskSizeLogger::GetCacheSizeAction () - Get disk cluster size: '{0}' bytes", num4);
						}
						IEnumerable<string> enumerable = Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories);
						foreach (string item in enumerable)
						{
							try
							{
								FileInfo fileInfo = new FileInfo(item);
								num += fileInfo.Length;
								num2 += unchecked(checked(fileInfo.Length + num4 - 1) / num4) * num4;
								num3++;
							}
							catch (Exception ex2)
							{
								ULS.SendTraceTag(3547649u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "BlobCache::BlobCacheDiskSizeLogger::GetCacheSizeAction () - Error of accessing file with exception: '{0}'", ex2.ToString());
							}
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
				}
				catch (Exception ex3)
				{
					ULS.SendTraceTag(3547650u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "BlobCache::BlobCacheDiskSizeLogger::GetCacheSizeAction () - Error of getting disk cache size with exception: '{0}'", ex3.ToString());
				}
				finally
				{
					loggerToken.ReleaseMutex();
				}
				return new CacheSizeResultForAsync((double)num / 1024.0 / 1024.0, (double)num2 / 1024.0 / 1024.0, num3);
			}
		}

		private void GetBlobCacheSizeAsyncCallBack(IAsyncResult result)
		{
			if (!(result is AsyncResult { AsyncDelegate: GetCacheSizeDelegate asyncDelegate } asyncResult))
			{
				return;
			}
			try
			{
				CacheSizeResultForAsync cacheSizeResultForAsync = asyncDelegate.EndInvoke(asyncResult);
				ULS.SendTraceTag(3547651u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Physical disk telemetry of current active Blob cache directory with path: '{0}'  ;  # of files on disk: {1} ; Sum of logical file size: {2} MB; Physical disk size : {3} MB", CacheDirectoryPath, cacheSizeResultForAsync.FileCount, cacheSizeResultForAsync.LogicalSizeInMB, cacheSizeResultForAsync.DiskSizeInMB);
				if (cacheSizeResultForAsync.DiskSizeInMB * 1024.0 * 1024.0 > (double)MaxSize * 1.2)
				{
					ULS.SendTraceTag(3547652u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Blob cache with path '{0}' actual size on disk '{1}' MB exceeds the size limit '{2}' MB.", CacheDirectoryPath, cacheSizeResultForAsync.DiskSizeInMB, MaxSize);
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(3547653u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "BlobCache::GetCacheDiskSize () - - Async GetSize failed due to exception: {0}", ex.ToString());
			}
		}
	}

	internal const string DefaultRegularExpression14 = "\\.(gif|jpg|jpeg|jpe|jfif|bmp|dib|tif|tiff|ico|png|wdp|hdp|css|js|asf|avi|flv|m4v|mov|mp3|mp4|mpeg|mpg|rm|rmvb|wma|wmv)$";

	internal const string DefaultRegularExpression = "\\.(gif|jpg|jpeg|jpe|jfif|bmp|dib|tif|tiff|themedbmp|themedcss|themedgif|themedjpg|themedpng|ico|png|wdp|hdp|css|js|asf|avi|flv|m4v|mov|mp3|mp4|mpeg|mpg|rm|rmvb|wma|wmv)$";

	private const long MINIMUMMAXSIZE = 1073741824L;

	private const long DEFAULTMAXSIZE = 10737418240L;

	private const string SKIPREGEX = "(.*/_LAYOUTS/|\\.AS.X$|\\.MASTER$|\\.AXD$|.*/PUBLICCDN.ASHX/.*)";

	private const uint MAXCHECKSITECHANGESMILLISECONDS = 10000u;

	private const uint MAXWRITEINDEXMILLISECONDS = 1000u;

	private const int SPREADERWRITERLOGDURATION = 20000;

	private const int ThrottlingHttpStatus = 403;

	private const int ThrottlingHttpSubStatus = 9;

	private const int MaxChangeTokens = 10000;

	private const string ContentLengthHeader = "Content-Length";

	private const string HitCount = "hit-count";

	private const int MaxWindowsPathLength = 256;

	private const int CompressedGuidLength = 22;

	private static readonly SafeSerialization.ExplicitReferenceSerializationBinder<object> AllowedTypesSerializationBinder = CreateAllowedTypesSerializationBinder();

	private long[] fileSizeBucketsLowerBounds = new long[4] { 0L, 1048576L, 5242880L, 104857600L };

	private ISPReaderWriterLock mutex = SPReaderWriterLock.Create("BlobCache", ULSCat.msoulscat_CMS_Caching, -1, LockRecursionPolicy.SupportsRecursion, 20000, delegate
	{
		ULS.SendTraceTag(3761300u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Blob Cache SPReaderWriterLock waited more than {0} milliseconds to acquire lock.", 20000);
	});

	private Mutex cacheToken;

	private Semaphore concurrentRequestsLimiter;

	private Thread cacheTokenThread;

	private bool ownsCacheToken;

	private int cachingInterlocked;

	private bool cacheEnabled;

	private string rootCacheLocation;

	private string driveLocation;

	private long maxSize;

	private long currentSize;

	private long[] currentSizeBucket = new long[4];

	private int[] currentCountBucket = new int[4];

	private long totalRequests;

	private long totalHitCount;

	private long[] hitCountBucket = new long[4];

	private long totalItemsOverflowed;

	private long[] itemsOverflowedBucket = new long[4];

	private bool isValid;

	private DateTime lastForceFlushTime = DateTime.MinValue;

	private Regex matchingRegEx;

	private Regex skipRegEx;

	private Dictionary<Guid, SPChangeToken> changeTokens = new Dictionary<Guid, SPChangeToken>();

	private static BlobCache blobCache;

	private string instanceId;

	private int perfHandle;

	private int changeCheckInterval = 5;

	private int policyCheckInterval = 60;

	private int writeIndexInterval = 60;

	private int deleteOldCacheFoldersInterval = 600;

	private int reportCacheActualDiskSizeInterval = 1800;

	private int deleteCheckedInFilesInterval = 600;

	private int maxAge = 86400;

	private int maximumMaxAgeValue = 31536000;

	private int largeFileThresholdInBytes = 1048576;

	private int readChunkSizeInBytes = 65536;

	private int blobThrottlingThreshold = 3;

	private bool isDebugMode;

	private long imageRenditionMaxFileSize = 26214400L;

	private long imageRenditionMaxSourcePixels = 40043584L;

	private int cacheFlushCount;

	private bool indexNeedsUpdate;

	private bool blobThrottlingEnabled;

	private bool blobThrotthlingOnlyAnonymous = true;

	private bool blobThrotthlingOnlyNonPublishing = true;

	private int maximumConcurrentFileRequests = 10;

	private Dictionary<Guid, Dictionary<Guid, SPBasePermissions>> authUserRights = new Dictionary<Guid, Dictionary<Guid, SPBasePermissions>>();

	private Dictionary<string, BlobCacheEntry> cache = new Dictionary<string, BlobCacheEntry>();

	private Dictionary<Guid, Dictionary<string, BlobCacheEntry>> webToEmptyCacheEntries = new Dictionary<Guid, Dictionary<string, BlobCacheEntry>>();

	private Dictionary<Guid, List<Guid>> webToLists = new Dictionary<Guid, List<Guid>>();

	private Dictionary<Guid, Dictionary<int, Dictionary<string, BlobCacheEntry>>> listToCacheEntries = new Dictionary<Guid, Dictionary<int, Dictionary<string, BlobCacheEntry>>>();

	private Dictionary<Guid, SiteWebsInfo> siteToWebs = new Dictionary<Guid, SiteWebsInfo>();

	private Dictionary<Guid, ListMetaData> listMetadataMap = new Dictionary<Guid, ListMetaData>();

	private bool cacheChanged;

	private Dictionary<string, string> invalidUrls = new Dictionary<string, string>();

	private List<string> checkedInFilesToDelete = new List<string>();

	private bool checkedInFilesToDeleteIndexNeedsUpdate;

	private Dictionary<string, InTransferInfo> inProgressTempFiles = new Dictionary<string, InTransferInfo>();

	private bool inProgressIndexNeedsUpdate;

	private List<string> oldCacheFoldersToDelete = new List<string>();

	private bool oldCacheFolderIndexNeedsUpdate;

	private SPWebApplication currentWebApplication;

	private static int writeChunkSizeInBytes = 65536;

	private static int keepAlivePulseDuration = 600000;

	private HostNamedSites hostNamedSites;

	private static string constructorLock = "";

	private static string creatorOwner = new SecurityIdentifier(WellKnownSidType.CreatorOwnerSid, null).Translate(typeof(NTAccount)).Value;

	private static string administrators = new SecurityIdentifier(WellKnownSidType.BuiltinAdministratorsSid, null).Translate(typeof(NTAccount)).Value;

	private static string everyone = new SecurityIdentifier(WellKnownSidType.WorldSid, null).Translate(typeof(NTAccount)).Value;

	private static string workerProcessGroupName = new NTAccount("WSS_WPG").ToString();

	private bool Caching => Interlocked.CompareExchange(ref cachingInterlocked, 0, 0) == 1;

	internal static bool SkipRequest
	{
		get
		{
			bool result = false;
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains("BlobCache_SkipRequest"))
			{
				result = (bool)HttpContext.Current.Items["BlobCache_SkipRequest"];
			}
			return result;
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["BlobCache_SkipRequest"] = value;
			}
		}
	}

	internal static int? OverrideMaxAgeInSeconds
	{
		get
		{
			int? result = null;
			if (HttpContext.Current != null && HttpContext.Current.Items.Contains("BlobCache_OverrideMaxAgeInSeconds"))
			{
				return (int?)HttpContext.Current.Items["BlobCache_OverrideMaxAgeInSeconds"];
			}
			return result;
		}
		set
		{
			if (HttpContext.Current != null)
			{
				HttpContext.Current.Items["BlobCache_OverrideMaxAgeInSeconds"] = value;
			}
		}
	}

	private string cacheFileName => driveLocation + "dump.bin";

	private string changeTokenFileName => driveLocation + "change.bin";

	private string flushCountFileName => driveLocation + "flushcount.bin";

	private string inProgressCacheFileName => driveLocation + "inprogressdump.bin";

	private string cacheLocationFileName => rootCacheLocation + "currentcache.bin";

	private string checkedInFilesToDeleteCacheFileName => driveLocation + "filestodelete.bin";

	private string oldCacheFoldersFileName => driveLocation + "oldcachefolders.bin";

	public bool IsValid => isValid;

	internal bool EnabledPerConfig => cacheEnabled;

	internal long ImageRenditionMaxFileSize => imageRenditionMaxFileSize;

	internal long ImageRenditionMaxSourcePixels => imageRenditionMaxSourcePixels;

	private BlobCache(Hashtable settings, HttpContext context)
	{
		try
		{
			BlobCacheImplementation(settings, context);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1667772473u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Blob cache constructor failed with exception {0}. \n Stack Trace {1}", ex.Message, ex.StackTrace);
			ULSEvent.eventCmsBlobCacheError_s.Send(ex.Message);
		}
	}

	private void BlobCacheImplementation(Hashtable settings, HttpContext context)
	{
		if (settings != null)
		{
			rootCacheLocation = settings["location"] as string;
			string text = settings["path"] as string;
			instanceId = settings["INSTANCE_ID"] as string;
			string maxSizeAsString = settings["maxSize"] as string;
			string value = settings["enabled"] as string;
			string s = settings["changeCheckInterval"] as string;
			string s2 = settings["policyCheckInterval"] as string;
			string s3 = settings["writeIndexInterval"] as string;
			string s4 = settings["deleteOldCacheFolders"] as string;
			string s5 = settings["deleteCheckedInFiles"] as string;
			string text2 = settings["max-age"] as string;
			string s6 = settings["largeFileSize"] as string;
			string s7 = settings["readChunkSize"] as string;
			string s8 = settings["throttleLimit"] as string;
			string value2 = settings["blobThrottlingEnabled"] as string;
			string value3 = settings["blobThrottleNonPublishingOnly"] as string;
			string value4 = settings["blobThrottleAnonymousOnly"] as string;
			string s9 = settings["blobThrottlingThreshold"] as string;
			string value5 = settings["debugMode"] as string;
			string s10 = settings["imageRenditionMaxFileSize"] as string;
			string s11 = settings["imageRenditionMaxSourcePixels"] as string;
			if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(instanceId) && !string.IsNullOrEmpty(rootCacheLocation))
			{
				try
				{
					matchingRegEx = new Regex(text.ToUpperInvariant());
				}
				catch (ArgumentException ex)
				{
					ULSEvent.eventCmsBlobCacheInvalidRegEx_ss.Send(text.ToUpperInvariant(), ex.Message);
				}
				if (!bool.TryParse(value, out cacheEnabled))
				{
					cacheEnabled = true;
				}
				if (!cacheEnabled)
				{
					isValid = false;
					return;
				}
				if (rootCacheLocation == null || matchingRegEx == null)
				{
					isValid = false;
					return;
				}
				rootCacheLocation = ValidateCacheLocation(rootCacheLocation);
				rootCacheLocation = rootCacheLocation.Trim('\\') + "\\" + instanceId + "\\";
				isValid = true;
				maxSize = GetMaxSizeFromString(maxSizeAsString);
				if (!string.IsNullOrEmpty(text2))
				{
					try
					{
						int num = int.Parse(text2, CultureInfo.InvariantCulture);
						if (num < 0)
						{
							num = 0;
						}
						if (num > maximumMaxAgeValue)
						{
							num = maximumMaxAgeValue;
						}
						maxAge = num;
					}
					catch (FormatException)
					{
					}
					catch (OverflowException)
					{
						maxAge = maximumMaxAgeValue;
					}
				}
				if (int.TryParse(s, out var result) && result > 0)
				{
					changeCheckInterval = result;
				}
				if (int.TryParse(s2, out var result2) && result2 > 0)
				{
					policyCheckInterval = result2;
				}
				if (int.TryParse(s3, out var result3) && result3 > 0)
				{
					writeIndexInterval = result3;
				}
				if (int.TryParse(s4, out var result4) && result4 > 0)
				{
					deleteOldCacheFoldersInterval = result4;
				}
				if (int.TryParse(s5, out var result5) && result5 > 0)
				{
					deleteCheckedInFilesInterval = result5;
				}
				if (int.TryParse(s6, out var result6) && result6 > 0)
				{
					largeFileThresholdInBytes = result6;
				}
				if (int.TryParse(s7, out var result7) && result7 > 0)
				{
					readChunkSizeInBytes = result7;
				}
				if (int.TryParse(s8, out var result8) && result8 > 0)
				{
					maximumConcurrentFileRequests = result8;
				}
				blobThrottlingEnabled = false;
				bool result9 = false;
				if (bool.TryParse(value2, out result9))
				{
					blobThrottlingEnabled = result9;
				}
				blobThrotthlingOnlyNonPublishing = false;
				bool result10 = false;
				if (bool.TryParse(value3, out result10))
				{
					blobThrotthlingOnlyNonPublishing = result10;
				}
				blobThrotthlingOnlyAnonymous = false;
				bool result11 = false;
				if (bool.TryParse(value4, out result11))
				{
					blobThrotthlingOnlyAnonymous = result11;
				}
				int result12 = 0;
				if (int.TryParse(s9, out result12) && result12 > 0)
				{
					blobThrottlingThreshold = result12;
				}
				isDebugMode = false;
				bool result13 = false;
				if (bool.TryParse(value5, out result13))
				{
					isDebugMode = result13;
				}
				long result14 = 0L;
				if (long.TryParse(s10, out result14) && result14 > 0)
				{
					imageRenditionMaxFileSize = result14;
				}
				long result15 = 0L;
				if (long.TryParse(s11, out result15) && result15 > 0)
				{
					imageRenditionMaxSourcePixels = result15;
				}
				skipRegEx = new Regex("(.*/_LAYOUTS/|\\.AS.X$|\\.MASTER$|\\.AXD$|.*/PUBLICCDN.ASHX/.*)");
				ULSEvent.eventCmsBlobCacheStarted_ssssssssssssss.Send(rootCacheLocation, text, instanceId, maxSize.ToString(CultureInfo.InvariantCulture), cacheEnabled.ToString(CultureInfo.InvariantCulture), changeCheckInterval.ToString(CultureInfo.InvariantCulture), policyCheckInterval.ToString(CultureInfo.InvariantCulture), deleteOldCacheFoldersInterval.ToString(CultureInfo.InvariantCulture), deleteCheckedInFilesInterval.ToString(CultureInfo.InvariantCulture), largeFileThresholdInBytes.ToString(CultureInfo.InvariantCulture), readChunkSizeInBytes.ToString(CultureInfo.InvariantCulture), writeIndexInterval.ToString(CultureInfo.InvariantCulture), maxAge.ToString(CultureInfo.InvariantCulture), maximumConcurrentFileRequests.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				ULSEvent.eventCmsBlobCacheInvalidSettings.Send();
			}
		}
		if (isValid)
		{
			HostingEnvironment.RegisterObject(this);
			ULS.SendTraceTag(1634690169u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Registered hosting environment for ID {0}", "CMSCACHE" + instanceId);
			EnsureCurrentWebApplication();
			GetCacheToken();
			CommonUtilities.SetMemoryPressureLow();
		}
	}

	private BlobCache()
	{
	}

	public static BlobCache GetBlobCache(Hashtable settings, HttpContext context)
	{
		if (blobCache == null)
		{
			lock (constructorLock)
			{
				if (blobCache == null)
				{
					blobCache = new BlobCache(settings, context);
				}
			}
		}
		return blobCache;
	}

	private void EnsureCurrentWebApplication()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		if (!((SPPersistedObject)(object)currentWebApplication == (SPPersistedObject)null))
		{
			return;
		}
		try
		{
			SPSite val = new SPSite(SPAlternateUrl.ContextUri.ToString());
			try
			{
				Guid id = ((SPPersistedObject)val.ContentDatabase).Id;
				currentWebApplication = GetCurrentWebApplication(id);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(8271320u, ULSCat.msoulscat_CMS_Caching, ex, "Failed to initialize the current web application.");
		}
	}

	private Hashtable GetContentDatabaseCollectionFromCurrentWebApplication()
	{
		Hashtable hashtable = null;
		if ((SPPersistedObject)(object)currentWebApplication != (SPPersistedObject)null)
		{
			hashtable = new Hashtable();
			foreach (SPContentDatabase contentDatabase in currentWebApplication.ContentDatabases)
			{
				hashtable.Add(((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Id);
			}
		}
		else
		{
			ULS.SendTraceTag(8271321u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Current web application is null!");
		}
		return hashtable;
	}

	internal void SerializeCache(string filename)
	{
		ULS.SendTraceTag(1701475634u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Serializing Cache to file : {0}. Entry Count = {1}", filename, cache.Count);
		using (Stream output = new FileStream(filename, FileMode.Create, FileAccess.Write, FileShare.None))
		{
			using BinaryWriter bw = new BinaryWriter(output);
			Dictionary<string, BlobCacheEntry>.Enumerator enumerator = cache.GetEnumerator();
			while (enumerator.MoveNext())
			{
				enumerator.Current.Value.Serialize(bw);
			}
		}
		ULS.SendTraceTag(1701475635u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Serialization complete. File : {0}", filename);
	}

	private static Dictionary<string, BlobCacheEntry> DeSerializeCache(string fileName)
	{
		ULS.SendTraceTag(1701475636u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deserializing cache from file : {0}", fileName);
		Dictionary<string, BlobCacheEntry> dictionary = new Dictionary<string, BlobCacheEntry>();
		using (Stream input = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.None))
		{
			using BinaryReader br = new BinaryReader(input);
			BlobCacheEntry blobCacheEntry;
			do
			{
				blobCacheEntry = BlobCacheEntry.Deserialize(br);
				if (blobCacheEntry != null)
				{
					dictionary[blobCacheEntry.LocalPath] = blobCacheEntry;
				}
			}
			while (blobCacheEntry != null);
		}
		ULS.SendTraceTag(1701475637u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Deserialization of cache complete. Entry Count = {0} Filename : {1}. ", dictionary.Count, fileName);
		return dictionary;
	}

	public static BlobCache CurrentBlobCache()
	{
		return blobCache;
	}

	private void GetCacheTokenThreadStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		SPSafeThread.Execute((CodeToRun)delegate
		{
			GetCacheTokenThreadStartImplementation();
		});
	}

	private void GetCacheTokenThreadStartImplementation()
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		cacheToken = new Mutex(initiallyOwned: false, "CMSCACHE" + instanceId);
		ULS.SendTraceTag(1634690170u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Waiting for Mutex for ID {0}", "CMSCACHE" + instanceId);
		try
		{
			cacheToken.WaitOne();
		}
		catch (AbandonedMutexException)
		{
			ULS.SendTraceTag(2208673u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "The Mutex for ID {0}, was aborted because the process holding it died without releasing the mutex. Since the process is dead we are okay to try to acquire the mutex", "CMSCACHE" + instanceId);
		}
		ULS.SendTraceTag(1634690404u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Acquired Mutex for ID {0}", "CMSCACHE" + instanceId);
		ownsCacheToken = true;
		SPTaskUsageMonitoredScope val = new SPTaskUsageMonitoredScope((SPDiagnosticsState)null, "BlobCache Initialization Scope");
		try
		{
			concurrentRequestsLimiter = new Semaphore(maximumConcurrentFileRequests, maximumConcurrentFileRequests);
			ULS.SendTraceTag(1651323954u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Created the request limiting semaphore (concurrentRequestsLimiter). Intialized to {0}", maximumConcurrentFileRequests);
			string text = cacheLocationFileName;
			if (File.Exists(text))
			{
				TextReader textReader = new StreamReader(text, Encoding.Unicode);
				try
				{
					driveLocation = textReader.ReadLine();
				}
				catch (SerializationException ex2)
				{
					ULSEvent.eventCmsBlobCacheCantDeserializeCacheLocation_ss.Send(text, ex2.Message);
					GenerateNewTopLevelCacheFolder();
				}
				finally
				{
					textReader.Close();
				}
			}
			else
			{
				GenerateNewTopLevelCacheFolder();
			}
			if (File.Exists(cacheFileName))
			{
				try
				{
					cache = DeSerializeCache(cacheFileName);
				}
				catch (SerializationException ex3)
				{
					ULSEvent.eventCmsBlobCacheCantDeserializeMetadata_s.Send(ex3.Message);
					FlushCache(writeIndex: false);
				}
				string path = changeTokenFileName;
				if (File.Exists(path))
				{
					BinaryFormatter binaryFormatter = new BinaryFormatter();
					Stream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
					try
					{
						binaryFormatter.Binder = AllowedTypesSerializationBinder;
						Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
						changeTokens = new Dictionary<Guid, SPChangeToken>();
						dictionary = (Dictionary<Guid, string>)binaryFormatter.Deserialize(stream);
						Hashtable contentDatabaseCollectionFromCurrentWebApplication = GetContentDatabaseCollectionFromCurrentWebApplication();
						foreach (KeyValuePair<Guid, string> item in dictionary)
						{
							if (contentDatabaseCollectionFromCurrentWebApplication == null || contentDatabaseCollectionFromCurrentWebApplication.Contains(item.Key))
							{
								changeTokens[item.Key] = new SPChangeToken(item.Value);
								continue;
							}
							ULS.SendTraceTag(8271322u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Found content database with id '{0}' that does not belong to the current web application '{1}'.", item.Key, ((SPPersistedObject)currentWebApplication).Id);
						}
					}
					catch (SerializationException ex4)
					{
						ULSEvent.eventCmsBlobCacheCantDeserializeChangeToken_s.Send(ex4.Message);
						FlushCache(writeIndex: false);
					}
					stream.Close();
				}
				else
				{
					ULSEvent.eventCmsBlobCacheCantDeserializeChangeToken.Send();
					FlushCache(writeIndex: false);
				}
				string path2 = flushCountFileName;
				if (File.Exists(path2))
				{
					BinaryFormatter binaryFormatter2 = new BinaryFormatter();
					Stream stream2 = new FileStream(path2, FileMode.Open, FileAccess.Read, FileShare.Read);
					try
					{
						binaryFormatter2.Binder = AllowedTypesSerializationBinder;
						string s = (string)binaryFormatter2.Deserialize(stream2);
						if (!int.TryParse(s, out cacheFlushCount))
						{
							cacheFlushCount = 0;
						}
					}
					catch (SerializationException)
					{
					}
					stream2.Close();
				}
			}
			string path3 = inProgressCacheFileName;
			if (File.Exists(path3))
			{
				BinaryFormatter binaryFormatter3 = new BinaryFormatter();
				Stream stream3 = new FileStream(path3, FileMode.Open, FileAccess.Read, FileShare.Read);
				try
				{
					binaryFormatter3.Binder = AllowedTypesSerializationBinder;
					inProgressTempFiles = (Dictionary<string, InTransferInfo>)binaryFormatter3.Deserialize(stream3);
					TryDeleteTempFiles();
				}
				catch (SerializationException ex6)
				{
					ULSEvent.eventCmsBlobCacheCantDeserializeMetadata_s.Send(ex6.Message);
					FlushCache(writeIndex: false);
				}
				stream3.Close();
			}
			string path4 = checkedInFilesToDeleteCacheFileName;
			if (File.Exists(path4))
			{
				BinaryFormatter binaryFormatter4 = new BinaryFormatter();
				Stream stream4 = new FileStream(path4, FileMode.Open, FileAccess.Read, FileShare.Read);
				try
				{
					binaryFormatter4.Binder = AllowedTypesSerializationBinder;
					checkedInFilesToDelete = (List<string>)binaryFormatter4.Deserialize(stream4);
					TryDeleteCheckedInFiles();
				}
				catch (SerializationException ex7)
				{
					ULSEvent.eventCmsBlobCacheCantDeserializeMetadata_s.Send(ex7.Message);
					FlushCache(writeIndex: false);
				}
				stream4.Close();
			}
			string path5 = oldCacheFoldersFileName;
			if (File.Exists(path5))
			{
				BinaryFormatter binaryFormatter5 = new BinaryFormatter();
				Stream stream5 = new FileStream(path5, FileMode.Open, FileAccess.Read, FileShare.Read);
				try
				{
					binaryFormatter5.Binder = AllowedTypesSerializationBinder;
					oldCacheFoldersToDelete = (List<string>)binaryFormatter5.Deserialize(stream5);
				}
				catch (SerializationException ex8)
				{
					ULSEvent.eventCmsBlobCacheCantDeserializeMetadata_s.Send(ex8.Message);
					FlushCache(writeIndex: false);
				}
				stream5.Close();
			}
			CreateCacheIndexes();
			InitializeHostNamedSites();
			if (cacheEnabled)
			{
				try
				{
					EnsureCacheCreated();
					WriteIndex();
				}
				catch (Exception ex9)
				{
					DisableCaching();
					isValid = false;
					ULS.SendExceptionTag(964327782u, ULSCat.msoulscat_CMS_Caching, ex9, "EnsureCacheCreated Or WriteIndex failed with exception.");
					return;
				}
				Interlocked.Exchange(ref cachingInterlocked, 1);
				perfHandle = ULS.PerfmonInstanceCreate(POID.CMSBlobCache_Obj, "BlobCache instance " + instanceId);
				ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheTotalAdds_Count, cache.Count);
				ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceInProgressBlobCache_Count, 0L);
				ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheOldCacheFolders_Count, oldCacheFoldersToDelete.Count);
				WriteCacheSizePerfCounters();
				TryDeleteOldCacheFolders();
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		LoopForChanges();
	}

	private void EnsureAuthenticatedRights(Guid siteID, Guid scopeID)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		bool fetchAcl = scopeID != Guid.Empty;
		if (authUserRights.ContainsKey(siteID) && (!fetchAcl || authUserRights[siteID].ContainsKey(scopeID)))
		{
			return;
		}
		IDictionary<Guid, SPReusableAcl> acls = null;
		SPUserToken authenticatedUserToken = null;
		SPReusableAcl aclToFetch = null;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val2 = new SPSite(siteID);
			try
			{
				authenticatedUserToken = CommonUtilities.GetAllAuthenticatedUsersUserToken(val2);
				if (!authUserRights.ContainsKey(siteID))
				{
					acls = val2.GetAllReusableAcls();
				}
				else
				{
					aclToFetch = val2.GetReusableAclForScope(scopeID);
				}
			}
			catch (SPException)
			{
				if (fetchAcl)
				{
					aclToFetch = val2.GetReusableAclForScope(scopeID);
				}
				using (mutex.AcquireWriterLock())
				{
					if (!authUserRights.ContainsKey(siteID))
					{
						authUserRights[siteID] = new Dictionary<Guid, SPBasePermissions>();
					}
				}
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		});
		if (aclToFetch == null && acls == null)
		{
			return;
		}
		SPSite val = new SPSite(siteID, authenticatedUserToken);
		try
		{
			if (aclToFetch == null)
			{
				Dictionary<Guid, SPBasePermissions> dictionary = new Dictionary<Guid, SPBasePermissions>();
				foreach (KeyValuePair<Guid, SPReusableAcl> item in acls)
				{
					dictionary[item.Key] = GetEffectiveRightsForAcl(val, item.Value);
				}
				using (mutex.AcquireWriterLock())
				{
					authUserRights[siteID] = dictionary;
					return;
				}
			}
			SPBasePermissions effectiveRightsForAcl = GetEffectiveRightsForAcl(val, aclToFetch);
			using (mutex.AcquireWriterLock())
			{
				authUserRights[siteID][scopeID] = effectiveRightsForAcl;
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static SPBasePermissions GetEffectiveRightsForAcl(SPSite site, SPReusableAcl acl, SPWeb web = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions result = (SPBasePermissions)0;
		try
		{
			result = ((web != null) ? site.GetEffectiveRightsForAcl(acl, web) : site.GetEffectiveRightsForAcl(acl));
		}
		catch (COMException ex)
		{
			ULS.SendTraceTag(2208674u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "GetEffectiveRightsForAcl failed hence setting the effectivePermission = EmptyMask. Exception : {0}", ex.ToString());
		}
		return result;
	}

	private void EnsureCacheIndexes(BlobCacheEntry entry, SPSite site)
	{
		if (entry.ListId != Guid.Empty && entry.ItemId > -1)
		{
			if (!listToCacheEntries.TryGetValue(entry.ListId, out var value))
			{
				value = new Dictionary<int, Dictionary<string, BlobCacheEntry>>();
				listToCacheEntries.Add(entry.ListId, value);
			}
			if (!value.TryGetValue(entry.ItemId, out var value2))
			{
				value2 = new Dictionary<string, BlobCacheEntry>();
				value[entry.ItemId] = value2;
			}
			value2[entry.LocalPath] = entry;
			if (!webToLists.TryGetValue(entry.WebId, out var value3))
			{
				value3 = new List<Guid>();
				webToLists.Add(entry.WebId, value3);
			}
			if (!value3.Contains(entry.ListId))
			{
				value3.Add(entry.ListId);
			}
		}
		else if (entry.WebId != Guid.Empty)
		{
			if (!webToEmptyCacheEntries.TryGetValue(entry.WebId, out var value4))
			{
				value4 = new Dictionary<string, BlobCacheEntry>();
				webToEmptyCacheEntries.Add(entry.WebId, value4);
			}
			value4[entry.LocalPath] = entry;
		}
		if (!(entry.SiteId != Guid.Empty) || !(entry.WebId != Guid.Empty))
		{
			return;
		}
		if (!siteToWebs.TryGetValue(entry.SiteId, out var value5))
		{
			value5 = new SiteWebsInfo();
			siteToWebs.Add(entry.SiteId, value5);
			if (site != null)
			{
				Hashtable contentDatabaseCollectionFromCurrentWebApplication = GetContentDatabaseCollectionFromCurrentWebApplication();
				SPChangeToken currentChangeToken = site.ContentDatabase.CurrentChangeToken;
				Guid id = ((SPPersistedObject)site.ContentDatabase).Id;
				if (contentDatabaseCollectionFromCurrentWebApplication == null || contentDatabaseCollectionFromCurrentWebApplication.Contains(id))
				{
					changeTokens[id] = currentChangeToken;
				}
				else
				{
					ULS.SendTraceTag(8271323u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Found content database with id '{0}' that does not belong to the current web application '{1}'.", id, ((SPPersistedObject)currentWebApplication).Id);
				}
			}
		}
		if (!value5.Webs.Contains(entry.WebId))
		{
			value5.Webs.Add(entry.WebId);
		}
	}

	internal ImageRenditionCollection GetCachedImageRenditions(Guid siteId)
	{
		ImageRenditionCollection imageRenditionCollection = null;
		SiteWebsInfo value;
		using (mutex.AcquireReaderLock())
		{
			siteToWebs.TryGetValue(siteId, out value);
		}
		if (value == null)
		{
			return SiteImageRenditions.GetRenditions(siteId);
		}
		imageRenditionCollection = value.ImageRenditions;
		if (imageRenditionCollection != null)
		{
			return imageRenditionCollection;
		}
		ULS.SendTraceTag(1341138u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Image renditions cache is not loaded... Loading it now");
		lock (value)
		{
			ImageRenditionCollection obj = value.ImageRenditions ?? SiteImageRenditions.GetRenditions(siteId);
			return value.ImageRenditions = obj;
		}
	}

	private void InitializeHostNamedSites()
	{
		hostNamedSites = new HostNamedSites(null);
		ULS.SendTraceTag(1698117992u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Initializing HostNamedSites on the background thread");
		foreach (KeyValuePair<Guid, SPChangeToken> changeToken in changeTokens)
		{
			if ((SPPersistedObject)(object)currentWebApplication == (SPPersistedObject)null)
			{
				currentWebApplication = GetCurrentWebApplication(changeToken.Key);
				continue;
			}
			break;
		}
		if ((SPPersistedObject)(object)currentWebApplication != (SPPersistedObject)null)
		{
			hostNamedSites.Initialize(currentWebApplication);
		}
	}

	private void CreateCacheIndexes()
	{
		currentSize = 0L;
		checked
		{
			for (int i = 0; i < currentSizeBucket.Length; i++)
			{
				currentSizeBucket[i] = 0L;
			}
			foreach (KeyValuePair<string, BlobCacheEntry> item in cache)
			{
				EnsureCacheIndexes(item.Value, null);
				if (item.Value.Status == BlobCacheEntry.TransferStatus.FileTransferInProgress)
				{
					bool flag = false;
					InTransferInfo inTransferInfo = item.Value.InTransferInfo;
					if (inTransferInfo != null && !string.IsNullOrEmpty(item.Value.CheckedInPath) && File.Exists(item.Value.CheckedInPath) && !string.IsNullOrEmpty(inTransferInfo.TempFilePath) && !File.Exists(inTransferInfo.TempFilePath))
					{
						flag = true;
					}
					item.Value.InTransferInfo = null;
					if (flag)
					{
						item.Value.Status = BlobCacheEntry.TransferStatus.FilePresent;
					}
					else
					{
						item.Value.Status = BlobCacheEntry.TransferStatus.FileNotYetTransferred;
						if (!string.IsNullOrEmpty(item.Value.CheckedInPath))
						{
							try
							{
								File.Delete(item.Value.CheckedInPath);
							}
							catch (IOException ex)
							{
								ULS.SendExceptionTag(946698340u, ULSCat.msoulscat_CMS_Caching, ex, "Failed to delete checked in file on cache startup.  Will retry periodically but this should never fail here.  File: {0}", item.Value.CheckedInPath);
								checkedInFilesToDelete.Add(item.Value.CheckedInPath);
								item.Value.CheckedInPath = GenerateNewCheckedInPath(item.Value.CheckedInPath);
							}
						}
						if (inTransferInfo != null)
						{
							if (!string.IsNullOrEmpty(inTransferInfo.TempFilePath) && File.Exists(inTransferInfo.TempFilePath))
							{
								try
								{
									File.Delete(inTransferInfo.TempFilePath);
								}
								catch (IOException ex2)
								{
									ULS.SendTraceTag(1701475638u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Failed to delete temp file on cache startup.  Delete file manually.  File: {0}. Exception Message: {1}", inTransferInfo.TempFilePath, ex2.Message);
								}
							}
							inProgressTempFiles.Remove(inTransferInfo.TempFilePath);
						}
					}
					inProgressIndexNeedsUpdate = true;
					indexNeedsUpdate = true;
				}
				if (item.Value.Status != BlobCacheEntry.TransferStatus.FilePresent)
				{
					continue;
				}
				currentSize += item.Value.Size;
				for (int num = fileSizeBucketsLowerBounds.Length - 1; num >= 0; num--)
				{
					if (item.Value.Size > fileSizeBucketsLowerBounds[num])
					{
						currentSizeBucket[num] += item.Value.Size;
						currentCountBucket[num]++;
						break;
					}
				}
			}
		}
	}

	private void LoopForChanges()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		CodeToRunElevated val = null;
		int checkPolicyChangeCount = 0;
		int checkSiteChangeCount = 0;
		int writeIndexCount = 0;
		int deleteOldCacheFoldersCount = 0;
		int deleteCheckedInFilesCount = 0;
		int reportCacheActualDiskSizeCount = 0;
		bool tokensChanged = false;
		ULS.CorrelationStart();
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0015: Unknown result type (might be due to invalid IL or missing references)
					//IL_001b: Expected O, but got Unknown
					while (Caching)
					{
						Thread.Sleep(1000);
						SPTaskUsageMonitoredScope val2 = new SPTaskUsageMonitoredScope((SPDiagnosticsState)null, "BlobCache LoopForChanges Scope");
						try
						{
							checked
							{
								checkPolicyChangeCount++;
								checkSiteChangeCount++;
								writeIndexCount++;
								deleteOldCacheFoldersCount++;
								deleteCheckedInFilesCount++;
								reportCacheActualDiskSizeCount++;
							}
							checkPolicyChangeCount %= policyCheckInterval;
							checkSiteChangeCount %= changeCheckInterval;
							writeIndexCount %= writeIndexInterval;
							deleteOldCacheFoldersCount %= deleteOldCacheFoldersInterval;
							deleteCheckedInFilesCount %= deleteCheckedInFilesInterval;
							reportCacheActualDiskSizeCount %= reportCacheActualDiskSizeInterval;
							try
							{
								if (checkSiteChangeCount == 0 || checkPolicyChangeCount == 0)
								{
									CheckSiteChanges();
								}
								if (writeIndexCount == 0)
								{
									if (indexNeedsUpdate || inProgressIndexNeedsUpdate || oldCacheFolderIndexNeedsUpdate || checkedInFilesToDeleteIndexNeedsUpdate || cacheChanged)
									{
										WriteIndex();
										tokensChanged = false;
										cacheChanged = false;
									}
									else if (tokensChanged)
									{
										WriteIndex(tokensOnly: true);
										tokensChanged = false;
									}
								}
								if (deleteOldCacheFoldersCount == 0)
								{
									TryDeleteOldCacheFolders();
								}
								if (deleteCheckedInFilesCount == 0)
								{
									TryDeleteCheckedInFiles();
								}
								if (reportCacheActualDiskSizeCount == 0)
								{
									ReportCacheAcutalDiskSize();
								}
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(1701853234u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "LoopForChanges: Following exception occurred in the check for changes loop '{0}'", ex.ToString());
							}
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			if (Caching && ownsCacheToken)
			{
				using (mutex.AcquireWriterLock())
				{
					if (ownsCacheToken)
					{
						cacheToken.ReleaseMutex();
						ownsCacheToken = false;
						ULS.SendTraceTag(926509669u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Released Mutex for for ID {0}", "CMSCACHE" + instanceId);
					}
				}
			}
			ULS.CorrelationEnd();
		}
	}

	public void GetCacheToken()
	{
		ThreadStart start = GetCacheTokenThreadStart;
		cacheTokenThread = new Thread(start);
		cacheTokenThread.CurrentCulture = Thread.CurrentThread.CurrentCulture;
		cacheTokenThread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		cacheTokenThread.Start();
	}

	public void FlushCache()
	{
		FlushCache(writeIndex: true);
	}

	public void FlushCache(bool writeIndex)
	{
		if (!ownsCacheToken)
		{
			return;
		}
		ULSEvent.eventCmsBlobCacheFlushingCache_s.Send(driveLocation);
		if (!Directory.Exists(driveLocation))
		{
			ULS.SendTraceTag(896229740u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to flush blob cache, as the directory {0} doesn't exist.", driveLocation);
			return;
		}
		IDisposable disposable = mutex.AcquireWriterLock();
		try
		{
			GenerateNewTopLevelCacheFolder();
			authUserRights.Clear();
			cache.Clear();
			inProgressTempFiles.Clear();
			checkedInFilesToDelete.Clear();
			changeTokens.Clear();
			siteToWebs.Clear();
			webToEmptyCacheEntries.Clear();
			webToLists.Clear();
			listToCacheEntries.Clear();
			currentSize = 0L;
			for (int i = 0; i < currentSizeBucket.Length; i = checked(i + 1))
			{
				currentSizeBucket[i] = 0L;
				currentCountBucket[i] = 0;
			}
			cacheChanged = true;
			if (writeIndex)
			{
				WriteIndex();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(1650616630u, ULSCat.msoulscat_CMS_Caching, ex, "Exception occurred performing flushing blob cache from {0}.", driveLocation);
			throw;
		}
		finally
		{
			disposable.Dispose();
		}
		ULS.SendTraceTag(964327783u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Entire blob cache flushed");
		ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheTotalFlushes_Count, 1L);
		ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheFlush_Rate, 1L);
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceInProgressBlobCache_Count, 0L);
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheCurrentRequests_RawCount, 0L);
		WriteCacheSizePerfCounters();
	}

	public void Stop(bool immediate)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		CodeToRunElevated val = null;
		try
		{
			using (mutex.AcquireWriterLock())
			{
				if (Caching)
				{
					DisableCaching();
					if (!immediate)
					{
						ULS.SendTraceTag(946698342u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Stop() called with immediate==false, cleaning up files and folders");
						if (val == null)
						{
							val = (CodeToRunElevated)delegate
							{
								TryDeleteCheckedInFiles();
								TryDeleteTempFiles();
								TryDeleteOldCacheFolders();
								WriteIndex();
							};
						}
						SPSecurity.RunWithElevatedPrivileges(val);
						uint[] sqmData = new uint[8];
						GetSQMDataPoints(ref sqmData);
						SQM.AddToStream(SQMDP.DATAID_CMSBLOBCACHE, ref sqmData);
					}
				}
				if (perfHandle > 0)
				{
					ULS.PerfmonInstanceClose(perfHandle);
					perfHandle = 0;
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1634690416u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Exception in stop method for ID {0}.  Exception was {1}", "CMSCACHE" + instanceId, ex.Message);
			throw;
		}
		finally
		{
			HostingEnvironment.UnregisterObject(this);
			ULS.SendTraceTag(1634690417u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Unregistered hosting environment for ID {0}", "CMSCACHE" + instanceId);
		}
	}

	private void GetSQMDataPoints(ref uint[] sqmData)
	{
		long num = SumOfArray(currentCountBucket);
		checked
		{
			sqmData[2] = (uint)unchecked(num / 1024);
			sqmData[0] = (uint)unchecked(currentSize / 1048576);
			sqmData[1] = CalculatePercentageAndPack(currentSizeBucket, currentSize);
			sqmData[5] = CalculatePercentageAndPack(hitCountBucket, totalHitCount);
			sqmData[4] = (uint)GetPercentage(totalHitCount, totalRequests);
			sqmData[6] = (uint)unchecked(totalItemsOverflowed / 1024);
			sqmData[7] = CalculatePercentageAndPack(itemsOverflowedBucket, totalItemsOverflowed);
			sqmData[3] = CalculatePercentageAndPack(currentCountBucket, num);
		}
	}

	private static uint CalculatePercentageAndPack(long[] values, long totalValue)
	{
		uint num = 0u;
		checked
		{
			for (int i = 0; i < 4; i++)
			{
				num += (uint)GetPercentage(values[i], totalValue);
				if (i != 3)
				{
					num <<= 8;
				}
			}
			return num;
		}
	}

	private static uint CalculatePercentageAndPack(int[] values, long totalValue)
	{
		uint num = 0u;
		checked
		{
			for (int i = 0; i < 4; i++)
			{
				num += (uint)GetPercentage(values[i], totalValue);
				if (i != 3)
				{
					num <<= 8;
				}
			}
			return num;
		}
	}

	private static long SumOfArray(int[] array)
	{
		long num = 0L;
		checked
		{
			for (int i = 0; i < array.Length; i++)
			{
				num += array[i];
			}
			return num;
		}
	}

	private static int GetPercentage(long numerator, long denominator)
	{
		int result = 0;
		if (denominator != 0)
		{
			result = checked((int)((float)numerator / (float)denominator * 100f));
		}
		return result;
	}

	private void WriteIndex()
	{
		WriteIndex(tokensOnly: false);
	}

	private void WriteIndex(bool tokensOnly)
	{
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Expected O, but got Unknown
		ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheTotalIndexWrites_Count, 1L);
		IFormatter formatter = new BinaryFormatter();
		string text = driveLocation + "tempIndexUpdate_" + Guid.NewGuid().ToString("N") + ".bin";
		string text2 = cacheFileName;
		string text3 = driveLocation + "tempInProgress_" + Guid.NewGuid().ToString("N") + ".bin";
		string text4 = inProgressCacheFileName;
		string text5 = driveLocation + "tempCheckinFiles_" + Guid.NewGuid().ToString("N") + ".bin";
		string text6 = checkedInFilesToDeleteCacheFileName;
		string text7 = driveLocation + "tempChangeFile_" + Guid.NewGuid().ToString("N") + ".bin";
		string text8 = changeTokenFileName;
		string text9 = flushCountFileName;
		string text10 = rootCacheLocation + "tempOldCacheFolders_" + Guid.NewGuid().ToString("N") + ".bin";
		string text11 = oldCacheFoldersFileName;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		using (mutex.AcquireReaderLock())
		{
			EnsureCacheCreated();
			if (!tokensOnly)
			{
				if (cacheChanged || indexNeedsUpdate)
				{
					ULS.SendTraceTag(1667772513u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "this.indexNeedsUpdate = {0}. Creating file {1}", indexNeedsUpdate, text);
					SerializeCache(text);
					indexNeedsUpdate = false;
					flag = true;
				}
				if (cacheChanged || oldCacheFolderIndexNeedsUpdate)
				{
					ULS.SendTraceTag(1667772514u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "this.oldCacheFolderIndexNeedsUpdate = {0}. Creating file {1}", oldCacheFolderIndexNeedsUpdate, text10);
					Stream stream = new FileStream(text10, FileMode.Create, FileAccess.Write, FileShare.None);
					formatter.Serialize(stream, oldCacheFoldersToDelete);
					stream.Close();
					oldCacheFolderIndexNeedsUpdate = false;
					flag4 = true;
				}
				if (cacheChanged || checkedInFilesToDeleteIndexNeedsUpdate)
				{
					ULS.SendTraceTag(1667772515u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "this.checkedInFilesToDeleteIndexNeedsUpdate = {0}. Creating file {1}", checkedInFilesToDeleteIndexNeedsUpdate, text5);
					Stream stream2 = new FileStream(text5, FileMode.Create, FileAccess.Write, FileShare.None);
					formatter.Serialize(stream2, checkedInFilesToDelete);
					stream2.Close();
					checkedInFilesToDeleteIndexNeedsUpdate = false;
					flag3 = true;
				}
				if (cacheChanged || inProgressIndexNeedsUpdate)
				{
					ULS.SendTraceTag(1667772516u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "this.inProgressIndexNeedsUpdate = {0}. Creating file {1}", inProgressIndexNeedsUpdate, text3);
					Stream stream3 = new FileStream(text3, FileMode.Create, FileAccess.Write, FileShare.None);
					formatter.Serialize(stream3, inProgressTempFiles);
					stream3.Close();
					inProgressIndexNeedsUpdate = false;
					flag2 = true;
				}
			}
			Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
			Hashtable contentDatabaseCollectionFromCurrentWebApplication = GetContentDatabaseCollectionFromCurrentWebApplication();
			foreach (KeyValuePair<Guid, SPChangeToken> changeToken in changeTokens)
			{
				if (contentDatabaseCollectionFromCurrentWebApplication == null || contentDatabaseCollectionFromCurrentWebApplication.Contains(changeToken.Key))
				{
					dictionary.Add(changeToken.Key, ((object)changeToken.Value).ToString());
					continue;
				}
				ULS.SendTraceTag(8271324u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Found content database with id '{0}' that does not belong to the current web application '{1}'.", changeToken.Key, ((SPPersistedObject)currentWebApplication).Id);
			}
			ULS.SendTraceTag(1667772517u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Creating file {0} and {1}", text7, text9);
			Stream stream4 = new FileStream(text7, FileMode.Create, FileAccess.Write, FileShare.None);
			formatter.Serialize(stream4, dictionary);
			stream4.Close();
		}
		using (mutex.AcquireWriterLock())
		{
			SPMonitoredScope val = new SPMonitoredScope("BlobCache writing indexes: CMSCACHE" + instanceId, 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
			try
			{
				Stream stream5 = new FileStream(text9, FileMode.Create, FileAccess.Write, FileShare.None);
				formatter.Serialize(stream5, cacheFlushCount.ToString(CultureInfo.InvariantCulture));
				stream5.Close();
				if (!tokensOnly)
				{
					if (flag)
					{
						if (File.Exists(text2))
						{
							File.Delete(text2);
						}
						ULS.SendTraceTag(1667772518u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Moving file {0} to {1}", text, text2);
						File.Move(text, text2);
					}
					if (flag2)
					{
						if (File.Exists(text4))
						{
							File.Delete(text4);
						}
						ULS.SendTraceTag(1667772519u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Moving file {0} to {1}", text3, text4);
						File.Move(text3, text4);
					}
					if (flag3)
					{
						if (File.Exists(text6))
						{
							File.Delete(text6);
						}
						ULS.SendTraceTag(1667772520u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Moving file {0} to {1}", text5, text6);
						File.Move(text5, text6);
					}
					if (flag4)
					{
						if (File.Exists(text11))
						{
							File.Delete(text11);
						}
						ULS.SendTraceTag(1667772521u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Moving file {0} to {1}", text10, text11);
						File.Move(text10, text11);
					}
				}
				if (File.Exists(text8))
				{
					File.Delete(text8);
				}
				ULS.SendTraceTag(1667772522u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Moving file {0} to {1}", text7, text8);
				File.Move(text7, text8);
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	private void UpdateCacheSize(BlobCacheEntry entry, bool remove, bool writePerfCounters)
	{
		if (entry.Status != BlobCacheEntry.TransferStatus.FilePresent)
		{
			return;
		}
		long num = entry.Size;
		int value = 1;
		checked
		{
			if (remove)
			{
				num *= -1;
				value = -1;
			}
			if (entry.Status != BlobCacheEntry.TransferStatus.FilePresent)
			{
				return;
			}
			currentSize += num;
			for (int num2 = fileSizeBucketsLowerBounds.Length - 1; num2 >= 0; num2--)
			{
				if (entry.Size > fileSizeBucketsLowerBounds[num2])
				{
					Interlocked.Add(ref currentSizeBucket[num2], num);
					Interlocked.Add(ref currentCountBucket[num2], value);
					break;
				}
			}
			if (writePerfCounters)
			{
				WriteCacheSizePerfCounters();
			}
		}
	}

	private void WriteCacheSizePerfCounters()
	{
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCache_Count, cache.Count);
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheTotalDiskSize_Count, currentSize);
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheFillRatio, currentSize);
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheFillRatio_RawBase, maxSize);
	}

	private void TryDeleteCheckedInFiles()
	{
		if (checkedInFilesToDelete.Count == 0)
		{
			return;
		}
		ULS.SendTraceTag(946698343u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting checked in files");
		List<string> list = new List<string>();
		using (mutex.AcquireReaderLock())
		{
			foreach (string item in checkedInFilesToDelete)
			{
				ULS.SendTraceTag(946698344u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting checked in file '{0}'", item);
				if (File.Exists(item))
				{
					try
					{
						File.Delete(item);
						list.Add(item);
					}
					catch (IOException ex)
					{
						ULS.SendTraceTag(946698345u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to delete file for cache entry that was removed from cache.  File was: '{0}'.  Will try again in '{1}' minutes.  Error was: '{3}'.", item, deleteCheckedInFilesInterval, ex.Message);
					}
				}
				else
				{
					ULS.SendTraceTag(946698346u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting checked in file '{0}' but it did not exist.", item);
					list.Add(item);
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		using (mutex.AcquireWriterLock())
		{
			checkedInFilesToDeleteIndexNeedsUpdate = true;
			foreach (string item2 in list)
			{
				checkedInFilesToDelete.Remove(item2);
			}
		}
	}

	private void TryDeleteTempFiles()
	{
		if (inProgressTempFiles.Count <= 0)
		{
			return;
		}
		ULS.SendTraceTag(946698347u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting temp files.");
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, InTransferInfo> inProgressTempFile in inProgressTempFiles)
		{
			ULS.SendTraceTag(946698348u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting temp file '{0}'.", inProgressTempFile.Value.TempFilePath);
			if (File.Exists(inProgressTempFile.Value.TempFilePath))
			{
				try
				{
					File.Delete(inProgressTempFile.Value.TempFilePath);
					list.Add(inProgressTempFile.Value.TempFilePath);
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(946698349u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to delete temporary file '{0}'.  Will attempt again on each cache startup and shutdown.  Error was: '{0}'.", inProgressTempFile.Value.TempFilePath, ex.Message);
				}
			}
			else
			{
				ULS.SendTraceTag(946698350u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting temp file '{0}' but it does not exist.", inProgressTempFile.Value.TempFilePath);
				list.Add(inProgressTempFile.Value.TempFilePath);
			}
			BlobCacheEntry value = null;
			if (!cache.TryGetValue(inProgressTempFile.Value.LocalPath, out value) || value == null || value.Status != BlobCacheEntry.TransferStatus.FileTransferInProgress)
			{
				continue;
			}
			ULS.SendTraceTag(946698351u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting temp file '{0}' for cache entry '{1}' and it is marked as in progress.  Cleaning up.", inProgressTempFile.Value.TempFilePath, inProgressTempFile.Value.LocalPath);
			value.Status = BlobCacheEntry.TransferStatus.FileNotYetTransferred;
			if (File.Exists(value.CheckedInPath))
			{
				ULS.SendTraceTag(946698352u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "CheckedInPath file '{0}' for cache entry '{1}' exists.  This should never happen.  Attempting to delete file.", value.CheckedInPath, value.LocalPath);
				try
				{
					File.Delete(value.CheckedInPath);
				}
				catch (IOException ex2)
				{
					string checkedInPath = value.CheckedInPath;
					value.CheckedInPath = GenerateNewCheckedInPath(value.CheckedInPath);
					ULS.SendTraceTag(946698353u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to delete file for cache entry that was removed from cache.  File was: '{0}'.  Generated new CheckedInPath '{1}'.  Will try again in '{2}' minutes.  Error was: '{3}'.", checkedInPath, value.CheckedInPath, deleteCheckedInFilesInterval, ex2.Message);
				}
			}
			indexNeedsUpdate = true;
		}
		if (list.Count <= 0)
		{
			return;
		}
		inProgressIndexNeedsUpdate = true;
		foreach (string item in list)
		{
			inProgressTempFiles.Remove(item);
		}
	}

	private void TryDeleteOldCacheFolders()
	{
		if (oldCacheFoldersToDelete.Count == 0)
		{
			return;
		}
		ULS.SendTraceTag(946698354u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting old cache folders");
		List<string> list = new List<string>();
		using (mutex.AcquireReaderLock())
		{
			foreach (string item in oldCacheFoldersToDelete)
			{
				ULS.SendTraceTag(946698355u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting old cache folder '{0}'.", item);
				if (Directory.Exists(item))
				{
					using Microsoft.Office.Server.Utilities.SPReliabilityMonitor sPReliabilityMonitor = new Microsoft.Office.Server.Utilities.SPReliabilityMonitor("BlobCache_DeleteOldCacheFolder", TaggingUtilities.ReserveTag(8201811u), TaggingUtilities.ReserveTag(8201812u), TaggingUtilities.ReserveTag(8201813u), (SPLogType)0);
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("Folder", item);
					Dictionary<string, object> properties = dictionary;
					try
					{
						Directory.Delete(item, recursive: true);
						list.Add(item);
						sPReliabilityMonitor.Success(properties);
					}
					catch (UnauthorizedAccessException ex)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(17425947u), "BlobCache DeleteOldCacheFolder catches an UnauthorizedAccessException.", properties);
						ULS.SendTraceTag(17425948u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Unable to delete the old blob cache folder '{0}'.  Will try again in {1} seconds. The error message is: '{2}'.", item, deleteOldCacheFoldersInterval, ex.Message);
					}
					catch (IOException ex2)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8201814u), "BlobCache DeleteOldCacheFolder catches an IOException.", properties);
						ULS.SendTraceTag(946698356u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Unable to delete the old blob cache folder '{0}'.  Will try again in {1} seconds. The error message is: '{2}'.", item, deleteOldCacheFoldersInterval, ex2.Message);
					}
					catch (Exception ex3)
					{
						sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(8201815u), "BlobCache DeleteOldCacheFolder catches an Exception.", properties);
						ULS.SendExceptionTag(8201816u, ULSCat.msoulscat_CMS_Caching, ex3, "Try to delete the old blob cache folder '{0}' catches an exception. The exception is: '{1}'.", item, ex3.ToString());
					}
				}
				else
				{
					ULS.SendTraceTag(946698357u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Deleting old cache folder '{0}' but it did not exist.", item);
					list.Add(item);
				}
			}
		}
		ULS.SendTraceTag(8201817u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "The count of the old cache folders is '{0}'; the count of the folders that are successfully deleted is '{1}'.", oldCacheFoldersToDelete.Count, list.Count);
		if (list.Count <= 0)
		{
			return;
		}
		using (mutex.AcquireWriterLock())
		{
			foreach (string item2 in list)
			{
				oldCacheFoldersToDelete.Remove(item2);
			}
		}
		oldCacheFolderIndexNeedsUpdate = true;
		ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheOldCacheFolders_Count, oldCacheFoldersToDelete.Count);
	}

	private bool CheckForCacheFlush(SPWebApplication webApp)
	{
		int intProperty = CommonUtilities.GetIntProperty(((SPPersistedObject)webApp).Properties, "blobcacheflushcount", 0);
		if (intProperty > cacheFlushCount)
		{
			cacheFlushCount = intProperty;
			return true;
		}
		return false;
	}

	private void ReportCacheAcutalDiskSize()
	{
		try
		{
			currentWebApplication = GetRefreshedWebApplication(((SPPersistedObject)currentWebApplication).Id);
			if (BlobCacheDiskSizeLogger.IsEnabled(currentWebApplication))
			{
				BlobCacheDiskSizeLogger blobCacheDiskSizeLogger = new BlobCacheDiskSizeLogger(rootCacheLocation, maxSize);
				blobCacheDiskSizeLogger.GetCacheSizeAsynchronous();
			}
			else
			{
				ULS.SendTraceTag(3547614u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Blob cache disk size logging is not enabled, do no action for BlobCache::ReportCacheAcutalDiskSize()");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3547615u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "BlobCache::ReportCacheAcutalDiskSize() failed with exception '{0}'", ex.ToString());
		}
	}

	private static SPWebApplication GetCurrentWebApplication(Guid databaseId)
	{
		SPWebApplication result = null;
		object obj = SPFarm.Local.GetObject(databaseId);
		SPContentDatabase val = (SPContentDatabase)((obj is SPContentDatabase) ? obj : null);
		if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
		{
			result = val.WebApplication;
		}
		return result;
	}

	private static SPWebApplication GetRefreshedWebApplication(Guid oldwebappId)
	{
		SPWebApplication val = null;
		object obj = SPFarm.Local.GetObject(oldwebappId);
		return (SPWebApplication)((obj is SPWebApplication) ? obj : null);
	}

	private static bool GetAllChanges(SPContentDatabase contentDb, List<SPChangeCollection> changeCollections, SPChangeToken fromChangeToken, SPChangeToken toChangeToken, out SPChangeToken lastDbTokenSeen)
	{
		lastDbTokenSeen = null;
		SPChangeToken val = fromChangeToken;
		SPChangeCollection val2 = null;
		bool result = false;
		int num = 0;
		while (val != toChangeToken)
		{
			result = true;
			val2 = contentDb.GetChanges(val, toChangeToken);
			if (((SPBaseCollection)val2).Count <= 0)
			{
				break;
			}
			num = checked(num + ((SPBaseCollection)val2).Count);
			changeCollections.Add(val2);
			val = val2.LastChangeToken;
			if (num > 10000)
			{
				lastDbTokenSeen = val;
				break;
			}
		}
		return result;
	}

	private static void InvalidateSites(IEnumerable<Guid> sitesToInvalidate)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		HashSet<Guid> hashSet = new HashSet<Guid>();
		foreach (Guid item in sitesToInvalidate)
		{
			try
			{
				if (hashSet.Contains(item))
				{
					continue;
				}
				SPSite val = new SPSite(item);
				try
				{
					if (SPSite.InvalidateCacheEntry(new Uri(val.Url), val.ID))
					{
						ULS.SendTraceTag(316559u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Function InvalidateSites : Successfully flushed the WSS Cache for the renamed site with Site Id = {0}.", item);
					}
					else
					{
						ULS.SendTraceTag(316560u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Function InvalidateSites : Could not flush the WSS Cache for the renamed site with Site Id = {0}. The WSS Cache entry for it does not exist.", item);
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
				hashSet.Add(item);
			}
			catch (FileNotFoundException)
			{
				ULS.SendTraceTag(4290183u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "FileNotFoundException while creating SPSite. Site may have been deleted.");
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(4290184u, ULSCat.msoulscat_CMS_Caching, ex2, "Exception in InvalidateSites for site ID: {0}.", item);
			}
		}
	}

	private bool CheckSiteChanges()
	{
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		//IL_0333: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_037f: Expected I4, but got Unknown
		bool flag = false;
		List<Guid> sitesToInvalidate = new List<Guid>();
		try
		{
			bool flag2 = true;
			bool flag3 = false;
			Dictionary<Guid, SPChangeToken> dictionary = new Dictionary<Guid, SPChangeToken>();
			List<SPChangeCollection> list = new List<SPChangeCollection>();
			bool flag4 = false;
			bool flag5 = false;
			List<KeyValuePair<Guid, SPChangeToken>> list2;
			using (mutex.AcquireReaderLock())
			{
				list2 = changeTokens.ToList();
			}
			try
			{
				bool flag6 = false;
				foreach (KeyValuePair<Guid, SPChangeToken> item in list2)
				{
					if ((SPPersistedObject)(object)currentWebApplication == (SPPersistedObject)null)
					{
						currentWebApplication = GetCurrentWebApplication(item.Key);
						if ((SPPersistedObject)(object)currentWebApplication == (SPPersistedObject)null)
						{
							ULS.SendTraceTag(1634022449u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "this.currentWebApplication could not populated. Hence we cannot invalidate changes. Stop caching.");
							DisableCaching();
							return false;
						}
					}
					else
					{
						currentWebApplication = (SPWebApplication)((SPPersistedObject)currentWebApplication).Farm.GetObject(((SPPersistedObject)currentWebApplication).Id);
					}
					SPContentDatabase val = currentWebApplication.ContentDatabases[item.Key];
					SPChangeToken currentChangeToken = val.CurrentChangeToken;
					SPChangeToken lastDbTokenSeen = null;
					Guid key = item.Key;
					SPChangeToken value = item.Value;
					if (!flag6)
					{
						if (CheckForCacheFlush(currentWebApplication))
						{
							flag5 = true;
							break;
						}
						flag6 = true;
					}
					dictionary[key] = currentChangeToken;
					if (!(currentChangeToken != value))
					{
						continue;
					}
					try
					{
						flag = GetAllChanges(val, list, value, currentChangeToken, out lastDbTokenSeen);
						if (lastDbTokenSeen != (SPChangeToken)null)
						{
							dictionary[key] = lastDbTokenSeen;
						}
					}
					catch (SPException)
					{
						flag4 = true;
					}
				}
				flag2 = false;
			}
			catch (Exception ex2)
			{
				if (ex2 is ThreadAbortException)
				{
					return flag;
				}
				SPException ex4 = (SPException)(object)((ex2 is SPException) ? ex2 : null);
				if (ex4 != null && ex4.ErrorCode == -2130575324)
				{
					ULS.SendTraceTag(947288629u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Could not connect to database to check for BLOB Cache changes.");
					flag3 = false;
				}
				if (flag3)
				{
					throw;
				}
			}
			if (flag2)
			{
				return flag;
			}
			if (flag4 || flag5 || list.Count > 0 || flag)
			{
				SPMonitoredScope val2 = new SPMonitoredScope("BlobCache handling site changes: CMSCACHE" + instanceId, 10000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					IDisposable disposable = mutex.AcquireWriterLock();
					try
					{
						if (!hostNamedSites.IsInitialized && (SPPersistedObject)(object)currentWebApplication != (SPPersistedObject)null)
						{
							hostNamedSites.Initialize(currentWebApplication);
						}
						if (flag4)
						{
							ULS.SendTraceTag(929460087u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Invalid change token was found.  Flushing the cache.");
							FlushCache();
							return flag;
						}
						if (flag5)
						{
							ULS.SendTraceTag(930046561u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Farm Cache flush request detected, flushing cache.");
							FlushCache();
							return flag;
						}
						foreach (SPChangeCollection item2 in list)
						{
							foreach (SPChange item3 in (SPBaseCollection)item2)
							{
								SPChange val3 = item3;
								if (val3 is SPChangeSecurityPolicy)
								{
									ULS.SendTraceTag(1647931186u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Policy change detected, flushing cache.");
									FlushCache();
									return flag;
								}
								SPChangeItem change = (SPChangeItem)(object)((val3 is SPChangeItem) ? val3 : null);
								SPChangeList change2 = (SPChangeList)(object)((val3 is SPChangeList) ? val3 : null);
								SPChangeWeb change3 = (SPChangeWeb)(object)((val3 is SPChangeWeb) ? val3 : null);
								SPChangeSite change4 = (SPChangeSite)(object)((val3 is SPChangeSite) ? val3 : null);
								SPChangeType changeType = val3.ChangeType;
								switch (changeType - 1)
								{
								case 0:
								case 5:
								case 6:
									HandleItemAdd(change);
									break;
								case 2:
								case 3:
								case 4:
									HandleSiteDelete(change4, sitesToInvalidate);
									HandleWebRenameDelete(change3);
									HandleItemUpdateDelete(change);
									HandleListRenameDelete(change2);
									break;
								case 1:
								case 14:
									HandleItemUpdateDelete(change);
									HandleListRenameDelete(change2);
									break;
								case 7:
								case 8:
								case 9:
								case 10:
								case 11:
									HandleSiteDelete(change4, sitesToInvalidate);
									HandleWebRenameDelete(change3);
									HandleItemUpdateDelete(change);
									HandleListRenameDelete(change2);
									authUserRights.Remove(val3.SiteId);
									break;
								case 12:
								case 13:
									authUserRights.Remove(val3.SiteId);
									break;
								}
							}
						}
					}
					finally
					{
						if (cacheChanged || flag)
						{
							changeTokens = dictionary;
						}
						disposable.Dispose();
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
		}
		catch (ThreadAbortException ex5)
		{
			ULS.SendTraceTag(946698358u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Thread abort exception occurred.  This is expected when the app pool is coming down immediately.  Generally we would expect a Stop(true) call to have occurred already.  Message: {0}", ex5.Message);
		}
		catch (Exception ex6)
		{
			ULSEvent.eventCmsBlobCacheError_s.Send(ex6.Message);
		}
		finally
		{
			InvalidateSites(sitesToInvalidate);
		}
		return flag;
	}

	private void HandleSiteDelete(SPChangeSite change, ICollection<Guid> sitesToInvalidate)
	{
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Invalid comparison between Unknown and I4
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Invalid comparison between Unknown and I4
		if (change == null)
		{
			return;
		}
		ULS.SendTraceTag(1634022450u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Function HandleSiteDelete : Flushing site from the cache. Site Id = {0} ", ((SPChange)change).SiteId);
		if (siteToWebs.ContainsKey(((SPChange)change).SiteId))
		{
			foreach (Guid web in siteToWebs[((SPChange)change).SiteId].Webs)
			{
				if (webToEmptyCacheEntries.ContainsKey(web))
				{
					foreach (BlobCacheEntry value in webToEmptyCacheEntries[web].Values)
					{
						RemoveEntry(value, writePerfCounters: false);
						cacheChanged = true;
					}
					webToEmptyCacheEntries[web].Clear();
				}
				if (!webToLists.ContainsKey(web))
				{
					continue;
				}
				foreach (Guid item in webToLists[web])
				{
					if (!listToCacheEntries.ContainsKey(item))
					{
						continue;
					}
					List<BlobCacheEntry> list = new List<BlobCacheEntry>();
					foreach (Dictionary<string, BlobCacheEntry> value2 in listToCacheEntries[item].Values)
					{
						foreach (BlobCacheEntry value3 in value2.Values)
						{
							list.Add(value3);
						}
					}
					foreach (BlobCacheEntry item2 in list)
					{
						RemoveEntry(item2, writePerfCounters: false);
						cacheChanged = true;
					}
				}
			}
			if (cacheChanged)
			{
				WriteCacheSizePerfCounters();
			}
		}
		if ((int)((SPChange)change).ChangeType == 6)
		{
			invalidUrls.Clear();
		}
		else if ((int)((SPChange)change).ChangeType == 4)
		{
			invalidUrls.Clear();
			sitesToInvalidate.Add(((SPChange)change).SiteId);
		}
	}

	private void HandleWebRenameDelete(SPChangeWeb change)
	{
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Invalid comparison between Unknown and I4
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Invalid comparison between Unknown and I4
		if (change == null)
		{
			return;
		}
		ULS.SendTraceTag(964327784u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Function HandleWebRenameDelete : Flushing web from the cache. Web Id = {0} Site Id = {1} ", change.Id, ((SPChange)change).SiteId);
		Guid id = change.Id;
		if (siteToWebs.ContainsKey(((SPChange)change).SiteId) && webToLists.ContainsKey(id))
		{
			if (webToEmptyCacheEntries.ContainsKey(id))
			{
				foreach (BlobCacheEntry value in webToEmptyCacheEntries[id].Values)
				{
					RemoveEntry(value, writePerfCounters: false);
					cacheChanged = true;
				}
				webToEmptyCacheEntries[id].Clear();
			}
			if (webToLists.ContainsKey(id))
			{
				foreach (Guid item in webToLists[id])
				{
					if (!listToCacheEntries.ContainsKey(item))
					{
						continue;
					}
					List<BlobCacheEntry> list = new List<BlobCacheEntry>();
					foreach (Dictionary<string, BlobCacheEntry> value2 in listToCacheEntries[item].Values)
					{
						foreach (BlobCacheEntry value3 in value2.Values)
						{
							list.Add(value3);
						}
					}
					foreach (BlobCacheEntry item2 in list)
					{
						RemoveEntry(item2, writePerfCounters: false);
						cacheChanged = true;
					}
				}
			}
			if (cacheChanged)
			{
				WriteCacheSizePerfCounters();
			}
		}
		if ((int)((SPChange)change).ChangeType == 4 || (int)((SPChange)change).ChangeType == 6)
		{
			invalidUrls.Clear();
		}
	}

	private void HandleListRenameDelete(SPChangeList change)
	{
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Invalid comparison between Unknown and I4
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Invalid comparison between Unknown and I4
		if (change == null)
		{
			return;
		}
		Guid id = change.Id;
		ULS.SendTraceTag(964327785u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Function HandleListRenameDelete : Flushing list from the cache. List Id = {0} Web Id = {1} Site Id = {2} ", id, change.WebId, ((SPChange)change).SiteId);
		if (listToCacheEntries.ContainsKey(id))
		{
			List<BlobCacheEntry> list = new List<BlobCacheEntry>();
			foreach (Dictionary<string, BlobCacheEntry> value in listToCacheEntries[id].Values)
			{
				foreach (BlobCacheEntry value2 in value.Values)
				{
					list.Add(value2);
				}
			}
			foreach (BlobCacheEntry item in list)
			{
				RemoveEntry(item, writePerfCounters: false);
			}
			WriteCacheSizePerfCounters();
		}
		if ((int)((SPChange)change).ChangeType == 4 || (int)((SPChange)change).ChangeType == 6)
		{
			invalidUrls.Clear();
		}
	}

	private void RemoveEntry(BlobCacheEntry entry, bool writePerfCounters)
	{
		indexNeedsUpdate = cache.Remove(entry.LocalPath);
		if (entry.ListId != Guid.Empty && entry.ItemId > -1)
		{
			Dictionary<int, Dictionary<string, BlobCacheEntry>> dictionary = listToCacheEntries[entry.ListId];
			Dictionary<string, BlobCacheEntry> dictionary2 = dictionary[entry.ItemId];
			dictionary2.Remove(entry.LocalPath);
			if (dictionary2.Count == 0)
			{
				dictionary.Remove(entry.ItemId);
			}
		}
		if (entry.Status == BlobCacheEntry.TransferStatus.FilePresent)
		{
			UpdateCacheSize(entry, remove: true, writePerfCounters);
		}
		DeleteEntry(entry);
		cacheChanged = true;
	}

	private void DeleteEntry(BlobCacheEntry entry)
	{
		entry.Delete();
		if (!string.IsNullOrEmpty(entry.CheckedInPath) && File.Exists(entry.CheckedInPath))
		{
			checkedInFilesToDelete.Add(entry.CheckedInPath);
			checkedInFilesToDeleteIndexNeedsUpdate = true;
		}
	}

	private void HandleItemUpdateDelete(SPChangeItem change)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Invalid comparison between Unknown and I4
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Invalid comparison between Unknown and I4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Invalid comparison between Unknown and I4
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Invalid comparison between Unknown and I4
		if (change == null)
		{
			return;
		}
		Guid guid = change.ListId;
		int key = change.Id;
		if ((int)((SPChange)change).ChangeType == 5)
		{
			guid = change.BeforeListId;
			key = change.BeforeId;
		}
		if (listToCacheEntries.ContainsKey(guid))
		{
			if (listToCacheEntries[guid].TryGetValue(key, out var value))
			{
				BlobCacheEntry[] array = value.Values.ToArray();
				BlobCacheEntry[] array2 = array;
				foreach (BlobCacheEntry entry in array2)
				{
					RemoveEntry(entry, writePerfCounters: true);
				}
				cacheChanged = true;
			}
			else if ((int)((SPChange)change).ChangeType != 2 && (int)((SPChange)change).ChangeType != 15)
			{
				ULS.SendTraceTag(964327786u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Function HandleItemUpdateDelete : Flushing list from the cache. List Id = {0} Web Id = {1} Site Id = {2} ", guid, change.WebId, ((SPChange)change).SiteId);
				List<BlobCacheEntry> list = new List<BlobCacheEntry>();
				foreach (Dictionary<string, BlobCacheEntry> value3 in listToCacheEntries[guid].Values)
				{
					foreach (BlobCacheEntry value4 in value3.Values)
					{
						list.Add(value4);
					}
				}
				foreach (BlobCacheEntry item in list)
				{
					RemoveEntry(item, writePerfCounters: false);
					cacheChanged = true;
				}
				WriteCacheSizePerfCounters();
			}
		}
		if ((int)((SPChange)change).ChangeType == 4 || (int)((SPChange)change).ChangeType == 6)
		{
			invalidUrls.Clear();
		}
		if (siteToWebs.TryGetValue(((SPChange)change).SiteId, out var value2))
		{
			ImageRenditionCollection imageRenditions = value2.ImageRenditions;
			if (imageRenditions != null && imageRenditions.ShouldInvalidate(change))
			{
				value2.ImageRenditions = null;
			}
		}
	}

	private void HandleItemAdd(SPChangeItem change)
	{
		if (change == null)
		{
			return;
		}
		if (webToEmptyCacheEntries.ContainsKey(change.WebId))
		{
			foreach (BlobCacheEntry value2 in webToEmptyCacheEntries[change.WebId].Values)
			{
				RemoveEntry(value2, writePerfCounters: false);
				cacheChanged = true;
			}
			webToEmptyCacheEntries.Remove(change.WebId);
		}
		if (siteToWebs.TryGetValue(((SPChange)change).SiteId, out var value))
		{
			ImageRenditionCollection imageRenditions = value.ImageRenditions;
			if (imageRenditions != null && imageRenditions.ShouldInvalidate(change))
			{
				value.ImageRenditions = null;
			}
		}
		invalidUrls.Clear();
		WriteCacheSizePerfCounters();
	}

	private static void CreateDirectory(string directoryName, bool inheritFromParent)
	{
		if (!Directory.Exists(directoryName))
		{
			if (!inheritFromParent)
			{
				DirectorySecurity directorySecurity = new DirectorySecurity();
				directorySecurity.AddAccessRule(GetAccessRule(creatorOwner, allowWrite: true, allowPropagate: false));
				directorySecurity.AddAccessRule(GetAccessRule(creatorOwner, allowWrite: true, allowPropagate: true));
				directorySecurity.AddAccessRule(GetAccessRule(workerProcessGroupName, allowWrite: true, allowPropagate: false));
				directorySecurity.AddAccessRule(GetAccessRule(workerProcessGroupName, allowWrite: true, allowPropagate: true));
				directorySecurity.AddAccessRule(GetAccessRule(administrators, allowWrite: true, allowPropagate: false));
				directorySecurity.AddAccessRule(GetAccessRule(administrators, allowWrite: true, allowPropagate: true));
				directorySecurity.AddAccessRule(GetAccessRule(everyone, allowWrite: false, allowPropagate: false));
				directorySecurity.AddAccessRule(GetAccessRule(everyone, allowWrite: false, allowPropagate: true));
				Directory.CreateDirectory(directoryName, directorySecurity);
			}
			else
			{
				Directory.CreateDirectory(directoryName);
			}
		}
	}

	private static FileSystemAccessRule GetAccessRule(string identity, bool allowWrite, bool allowPropagate)
	{
		FileSystemAccessRule fileSystemAccessRule = null;
		InheritanceFlags inheritanceFlags = InheritanceFlags.ContainerInherit | InheritanceFlags.ObjectInherit;
		FileSystemRights fileSystemRights = ((!allowWrite) ? FileSystemRights.ReadAndExecute : FileSystemRights.FullControl);
		if (allowPropagate)
		{
			return new FileSystemAccessRule(identity, fileSystemRights, inheritanceFlags, PropagationFlags.InheritOnly, AccessControlType.Allow);
		}
		return new FileSystemAccessRule(identity, fileSystemRights, inheritanceFlags, PropagationFlags.None, AccessControlType.Allow);
	}

	internal static void CreateBlankFile(string path, long size)
	{
		ULS.SendTraceTag(1651323955u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Creating the empty large file at {0} of size {1}.", path, size);
		byte[] buffer = new byte[writeChunkSizeInBytes];
		checked
		{
			using (FileStream fileStream = new FileStream(path, FileMode.Create, FileAccess.Write))
			{
				while (size > 0)
				{
					if (size > writeChunkSizeInBytes)
					{
						fileStream.Write(buffer, 0, writeChunkSizeInBytes);
					}
					else
					{
						fileStream.Write(buffer, 0, (int)size);
					}
					size -= writeChunkSizeInBytes;
				}
				fileStream.Flush();
			}
			ULS.SendTraceTag(1651323956u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "File at {0} created successfully.", path);
		}
	}

	private static void CreateFile(string tempFileName, SPFile file, BlobCacheEntry target, int chunkSize, BlobGeneratedInfo generatedInfo)
	{
		ULS.SendTraceTag(946698360u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Fetching small file for target '{0}' to temp file '{1}'.", target.LocalPath, tempFileName);
		Stream stream;
		if (generatedInfo != null && generatedInfo.IsValidFile(file))
		{
			stream = generatedInfo.GenerateFile(file);
			target.TimeLastModified = DateTime.Now;
			target.Etag = generatedInfo.GenerateEtag(file.ETag);
		}
		else
		{
			stream = file.OpenBinaryStream();
			target.TimeLastModified = file.TimeLastModified;
		}
		FileStream fileStream = null;
		checked
		{
			try
			{
				fileStream = new FileStream(tempFileName, FileMode.Create);
				long num = (target.Size = stream.Length);
				byte[] buffer = new byte[chunkSize];
				try
				{
					while (num > 0)
					{
						int num2 = chunkSize;
						if (num < num2)
						{
							num2 = (int)num;
						}
						stream.Read(buffer, 0, num2);
						fileStream.Write(buffer, 0, num2);
						num -= num2;
					}
				}
				finally
				{
					buffer = null;
				}
			}
			finally
			{
				fileStream?.Close();
				stream?.Close();
			}
		}
	}

	private InTransferInfo StartStreamingFile(string tempFileName, BlobCacheEntry target, SPUserToken currentUserToken)
	{
		InTransferInfo inTransferInfo = InTransferInfo.CreateInstance(tempFileName, target, currentUserToken, keepAlivePulseDuration);
		ParameterizedThreadStart start = StreamLargeFileFromWss;
		Thread thread = new Thread(start);
		thread.CurrentCulture = Thread.CurrentThread.CurrentCulture;
		thread.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
		IDisposable disposable = mutex.AcquireWriterLock();
		try
		{
			inProgressTempFiles[tempFileName] = inTransferInfo;
			inProgressIndexNeedsUpdate = true;
			if (target.Status != BlobCacheEntry.TransferStatus.FileNotYetTransferred)
			{
				ULS.SendTraceTag(946698361u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Another thread beat us to start the transfer of '{0}'.  Will delete our temp file '{1}'.", target.CheckedInPath, tempFileName);
				if (inTransferInfo.CloseWriteStreamAndDeleteFile())
				{
					inProgressTempFiles.Remove(tempFileName);
				}
				else
				{
					ULS.SendTraceTag(946698362u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to delete temp file '{0}'.  It will get deleted on cache shutdown.", tempFileName);
				}
				return target.InTransferInfo;
			}
			ULS.SendTraceTag(946698544u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Starting up background thread to transfer '{0}' to temp file '{1}'.", target.LocalPath, tempFileName);
			thread.Start(inTransferInfo);
			target.InTransferInfo = inTransferInfo;
			target.Status = BlobCacheEntry.TransferStatus.FileTransferInProgress;
		}
		catch (Exception ex)
		{
			target.Status = BlobCacheEntry.TransferStatus.FileNotYetTransferred;
			target.InTransferInfo = null;
			ULS.SendExceptionTag(946698545u, ULSCat.msoulscat_CMS_Caching, ex, "Exception occurred starting background thread to transfer '{0}' to temp file '{1}'.", target.LocalPath, tempFileName);
			throw;
		}
		finally
		{
			disposable.Dispose();
		}
		ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceInProgressBlobCache_Count, 1L);
		return inTransferInfo;
	}

	private void StreamLargeFileFromWss(object arg)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		SPSafeThread.Execute((CodeToRun)delegate
		{
			StreamLargeFileFromWssImpl(arg);
		});
	}

	private void StreamLargeFileFromWssImpl(object arg)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		CodeToRunElevated val = null;
		ULS.CorrelationStart();
		InTransferInfo transferInfo = (InTransferInfo)arg;
		ULS.SendTraceTag(1651323957u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Trying to acquired the concurrentRequestsLimiter semaphore");
		concurrentRequestsLimiter.WaitOne();
		ULS.SendTraceTag(946698546u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Acquired the concurrentRequestsLimiter now Streaming large file '{0}' from WSS to temp file '{1}'", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath);
		try
		{
			if (val == null)
			{
				val = (CodeToRunElevated)delegate
				{
					//IL_0026: Unknown result type (might be due to invalid IL or missing references)
					//IL_002c: Expected O, but got Unknown
					//IL_0075: Unknown result type (might be due to invalid IL or missing references)
					//IL_007b: Invalid comparison between Unknown and I4
					bool flag = false;
					SPSite val2 = null;
					SPWeb val3 = null;
					SPListItem item = null;
					SPFile file = null;
					try
					{
						val2 = new SPSite(transferInfo.CacheEntry.SiteId, transferInfo.UserToken);
						val3 = val2.OpenWeb(transferInfo.CacheEntry.WebId);
						CommonUtilities.GetPublishedFile(val3, ULSCat.msoulscat_CMS_Caching, transferInfo.CacheEntry.ServerRelativePath, out file, out item);
						if (file != null)
						{
							ULS.ShipAssertTag(946698551u, ULSCat.msoulscat_CMS_Caching, (int)file.Level == 1);
							transferInfo.CacheEntry.Size = file.Length;
							transferInfo.CacheEntry.TimeLastModified = file.TimeLastModified;
							Stream stream = file.OpenBinaryStream();
							try
							{
								long size = transferInfo.CacheEntry.Size;
								byte[] array = new byte[readChunkSizeInBytes];
								FileFillerState fileFillerState = new FileFillerState(size, readChunkSizeInBytes);
								try
								{
									while (!fileFillerState.IsAllDataFetched() && !flag)
									{
										if (!fileFillerState.GetNextRange(out var bytesFrom, out var length))
										{
											flag = true;
											break;
										}
										if (length <= 0)
										{
											ULS.SendTraceTag(1651323958u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "The length {0} for next data range is invalid.", stream.Position, bytesFrom);
											flag = true;
											break;
										}
										long num = checked(bytesFrom + (length - 1));
										int num2 = 0;
										try
										{
											ULS.SendTraceTag(946698552u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Reading {0} bytes for item '{1}' from WSS.", length, transferInfo.CacheEntry.ServerRelativePath);
											if (stream.Position != bytesFrom)
											{
												ULS.SendTraceTag(1651323959u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "The pointer to read is not in the required position so seeking from {0} to {1}", stream.Position, bytesFrom);
												stream.Seek(bytesFrom, SeekOrigin.Begin);
												ULS.SendTraceTag(1651323960u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Seek complete");
											}
											num2 = stream.Read(array, 0, length);
										}
										catch (InvalidOperationException ex)
										{
											ULS.SendTraceTag(946698553u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failure streaming large file {0} from WSS to temp file {1}.  WSS modified the file while we were reading.  Exception: {2}", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath, ex.Message);
											flag = true;
										}
										if (!flag && num2 > 0)
										{
											ULS.SendTraceTag(946698593u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Writing {0} bytes for item '{1}' to temp file", length, transferInfo.CacheEntry.ServerRelativePath);
											transferInfo.Write(array, bytesFrom, num);
											fileFillerState.AddRange(bytesFrom, num);
										}
										else
										{
											ULS.SendTraceTag(946698594u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Failed reading {0} bytes for item '{1}' from WSS", length, transferInfo.CacheEntry.ServerRelativePath);
											flag = true;
										}
									}
								}
								finally
								{
									array = null;
								}
							}
							finally
							{
								stream?.Close();
							}
							if (!flag)
							{
								ULS.SendTraceTag(946698595u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Finishing transfer of item '{0}' from WSS.", transferInfo.CacheEntry.ServerRelativePath);
								FinishTransfer(transferInfo);
							}
							else
							{
								ULS.SendTraceTag(946698596u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Failure streaming large file {0} from WSS to temp file {1}.  item.File is null.", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath);
								flag = true;
							}
						}
						else
						{
							ULS.SendTraceTag(946698597u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Failure streaming large file {0} from WSS to temp file {1}.  Object does not exist.", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath);
							flag = true;
						}
					}
					catch (Exception ex2)
					{
						if (ex2 is ThreadAbortException)
						{
							ULS.SendTraceTag(946698598u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Thread abort exception occurred.  This is expected when the app pool is coming down immediately.  Generally we would expect a Stop(true) call to have occurred already.  Message: {0}", ex2.Message);
						}
						else
						{
							ULSEvent.eventCmsBlobCacheError_s.Send(ex2.Message);
							ULS.SendExceptionTag(946698600u, ULSCat.msoulscat_CMS_Caching, ex2, "Failure streaming large file {0} from WSS to temp file {0}.", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath);
						}
						flag = true;
					}
					finally
					{
						if (flag)
						{
							ULS.SendTraceTag(946698601u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Failed transferring item '{0}' from WSS.", transferInfo.CacheEntry.ServerRelativePath);
							using (mutex.AcquireWriterLock())
							{
								transferInfo.CacheEntry.Status = BlobCacheEntry.TransferStatus.FileNotYetTransferred;
								transferInfo.CacheEntry.InTransferInfo = null;
								if (transferInfo.CloseWriteStreamAndDeleteFile())
								{
									inProgressTempFiles.Remove(transferInfo.TempFilePath);
								}
							}
						}
						ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceInProgressBlobCache_Count, -1L);
						if (val3 != null)
						{
							val3.Close();
						}
						if (val2 != null)
						{
							val2.Close();
						}
					}
				};
			}
			SPSecurity.RunWithElevatedPrivileges(val);
		}
		finally
		{
			ULS.SendTraceTag(1651323961u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Releasing the concurrentRequestsLimiter semaphore");
			concurrentRequestsLimiter.Release();
			ULS.CorrelationEnd();
		}
	}

	private void FinishTransfer(InTransferInfo transferInfo)
	{
		using (mutex.AcquireWriterLock())
		{
			bool flag = false;
			if (transferInfo.Deleted)
			{
				flag = transferInfo.CloseWriteStreamAndDeleteFile();
				ULS.SendTraceTag(946698602u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "In progress item {0} being streamed to temp file {1} needed to be deleted while it was in progress.", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath);
			}
			else
			{
				ULS.SendTraceTag(946698603u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Moving in progress item {0} which was streamed to temp file {1} to the final location.", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath);
				transferInfo.CloseWriteStream();
				try
				{
					ULS.SendTraceTag(946698604u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Finsihed transferring item '{0}' from WSS.  Renaming temp file '{1}' to '{2}'.", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath, transferInfo.CacheEntry.CheckedInPath);
					File.Move(transferInfo.TempFilePath, transferInfo.CacheEntry.CheckedInPath);
					flag = true;
					transferInfo.CacheEntry.Status = BlobCacheEntry.TransferStatus.FilePresent;
					transferInfo.CacheEntry.InTransferInfo = null;
					UpdateCacheSize(transferInfo.CacheEntry, remove: false, writePerfCounters: true);
				}
				catch (IOException ex)
				{
					ULS.SendTraceTag(1701475639u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Failed moving in progress item '{0}' which was streamed to temp file '{1}' into the full cache. Exception Message: {2}", transferInfo.CacheEntry.ServerRelativePath, transferInfo.TempFilePath, ex.Message);
					try
					{
						File.Delete(transferInfo.TempFilePath);
						flag = true;
					}
					catch (IOException ex2)
					{
						ULS.SendTraceTag(1701475640u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Failed to delete temp file '{0}'. Exception Message: {1}", transferInfo.TempFilePath, ex2.Message);
					}
					RemoveEntry(transferInfo.CacheEntry, writePerfCounters: true);
				}
			}
			if (flag)
			{
				inProgressTempFiles.Remove(transferInfo.TempFilePath);
				inProgressIndexNeedsUpdate = true;
			}
		}
	}

	private void EnsureCacheCreated()
	{
		if (Directory.Exists(driveLocation))
		{
			return;
		}
		TextWriter textWriter = null;
		try
		{
			CreateDirectory(driveLocation, inheritFromParent: true);
			string path = cacheLocationFileName;
			textWriter = new StreamWriter(path, append: false, Encoding.Unicode);
			textWriter.WriteLine(driveLocation);
		}
		catch (Exception ex)
		{
			if (cacheEnabled && Caching)
			{
				DisableCaching();
				isValid = false;
			}
			ULSEvent.eventCmsBlobCacheCantSerializeCacheLocation_ss.Send(driveLocation, ex.Message);
			ULS.SendExceptionTag(946698609u, ULSCat.msoulscat_CMS_Caching, ex, "Failed to create new cache folder '{0}'.  Caching is disabled.", driveLocation);
			throw;
		}
		finally
		{
			textWriter?.Close();
		}
	}

	private void DisableCaching()
	{
		if (Interlocked.Exchange(ref cachingInterlocked, 0) == 1)
		{
			ULS.SendTraceTag(3541079u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Blob cache set Caching = false");
		}
	}

	private static string GetCompressedGuid()
	{
		string text = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
		StringBuilder stringBuilder = new StringBuilder(text.TrimEnd('='));
		stringBuilder.Replace('/', '_');
		return stringBuilder.ToString();
	}

	private void GenerateNewTopLevelCacheFolder()
	{
		string path = cacheLocationFileName;
		string text = driveLocation;
		string @string = rootCacheLocation + GetCompressedGuid() + "\\";
		try
		{
			ULSEvent.eventCmsBlobCacheCreatingNewCache_s.Send(@string);
			if (File.Exists(path))
			{
				File.Delete(path);
			}
			if (!string.IsNullOrEmpty(text))
			{
				oldCacheFoldersToDelete.Add(text);
				oldCacheFolderIndexNeedsUpdate = true;
				ULS.PerfmonInstanceSet(perfHandle, PCID.CmsInstanceBlobCacheOldCacheFolders_Count, oldCacheFoldersToDelete.Count);
			}
			driveLocation = @string;
			cacheChanged = true;
		}
		catch (Exception ex)
		{
			@string = null;
			if (cacheEnabled && Caching)
			{
				DisableCaching();
			}
			ULSEvent.eventCmsBlobCacheFailedGeneratingNewCacheLocation_sss.Send(@string, text, ex.Message);
			ULS.SendExceptionTag(946698613u, ULSCat.msoulscat_CMS_Caching, ex, "Failed to generate new cache folder.  Caching is disabled.");
		}
	}

	private static string GetTempFileNameForTransfer(BlobCacheEntry target)
	{
		string text = target.CheckedInPath.Substring(0, target.CheckedInPath.LastIndexOf('\\'));
		string text2 = text + "\\" + GetCompressedGuid();
		CreateDirectory(text, inheritFromParent: true);
		if (File.Exists(text2))
		{
			File.Delete(text2);
		}
		return text2;
	}

	private bool TryFetchItemFromWss(BlobCacheEntry target, SPUserToken transferUserToken, BlobGeneratedInfo generatedInfo)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		bool largeFile = false;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected O, but got Unknown
			SPWeb val = null;
			SPSite val2 = null;
			SPListItem item = null;
			SPFile file = null;
			try
			{
				ULS.SendTraceTag(946698615u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, (generatedInfo == null) ? "Trying to fetch small file '{0}' from WSS" : "Trying to fetch generated source file {0} from WSS", target.LocalPath);
				val2 = new SPSite(target.SiteId, transferUserToken);
				val = val2.OpenWeb();
				string empty = string.Empty;
				empty = target.ServerRelativePath;
				CommonUtilities.GetPublishedFile(val, ULSCat.msoulscat_CMS_Caching, empty, out file, out item);
				if (file != null)
				{
					if (generatedInfo == null || !generatedInfo.IsValidFile(file))
					{
						target.Size = file.Length;
						if (file.Length > checked(largeFileThresholdInBytes * 5))
						{
							ULS.SendTraceTag(946698617u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Item '{0}' appears to have a requested version that is larger than the cached size.  Deferring fetching.", target.LocalPath);
							largeFile = true;
							return;
						}
					}
					string tempFileNameForTransfer = GetTempFileNameForTransfer(target);
					try
					{
						ULS.SendTraceTag(946698618u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Fetching item '{0}' to temp file '{1}'.", target.LocalPath, tempFileNameForTransfer);
						CreateFile(tempFileNameForTransfer, file, target, readChunkSizeInBytes, generatedInfo);
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(946698800u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to cache file {0}.  The item was found, but the file was not found", target.LocalPath);
						throw;
					}
					ULS.SendTraceTag(946698801u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Moving temp file '{1}' for item '{0}' to final location '{2}'.", target.LocalPath, tempFileNameForTransfer, target.CheckedInPath);
					IDisposable disposable = mutex.AcquireWriterLock();
					try
					{
						File.Move(tempFileNameForTransfer, target.CheckedInPath);
						target.Status = BlobCacheEntry.TransferStatus.FilePresent;
						EnsureCacheIndexes(target, val2);
						return;
					}
					catch (IOException)
					{
						ULS.SendTraceTag(946698802u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Moving temp file '{1}' for item '{0}' to final location '{2}' failed.  We should never get collissions here.", target.LocalPath, tempFileNameForTransfer, target.CheckedInPath);
						File.Delete(tempFileNameForTransfer);
						target.Status = BlobCacheEntry.TransferStatus.FilePresent;
						return;
					}
					finally
					{
						disposable.Dispose();
					}
				}
				ULS.SendTraceTag(946698803u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Failed to get item '{0}'", target.LocalPath);
			}
			catch (ThreadAbortException ex3)
			{
				ULS.SendTraceTag(946698804u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Thread abort exception occurred.  This is expected when the app pool is coming down immediately.  Generally we would expect a Stop(true) call to have occurred already.  Message: {0}", ex3.Message);
			}
			catch (Exception ex4)
			{
				ULSEvent.eventCmsBlobCacheError_s.Send(ex4.Message);
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
		});
		if (largeFile)
		{
			return false;
		}
		return true;
	}

	private BlobCacheEntry FetchItemFromWss(Uri path, bool isHostNamedSite, BlobGeneratedInfo generatedInfo, HttpContext context)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		BlobCacheEntry target = null;
		bool etagMatches = false;
		string localPath = path.LocalPath.ToUpperInvariant();
		Guid siteId = Guid.Empty;
		if (generatedInfo != null)
		{
			localPath = generatedInfo.GenerateLocalPath(localPath);
		}
		ULS.SendTraceTag(946698805u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Fetching item with URL '{0}' from WSS", localPath);
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Expected O, but got Unknown
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0203: Invalid comparison between Unknown and I4
			SPWeb val = null;
			SPSite val2 = null;
			SPListItem item = null;
			SPFile file = null;
			try
			{
				val2 = new SPSite(path.AbsoluteUri);
				siteId = val2.ID;
				val = val2.OpenWeb();
				string fileUrl = ((generatedInfo != null) ? generatedInfo.GetObjectUrl(path) : path.LocalPath);
				CommonUtilities.GetPublishedFile(val, ULSCat.msoulscat_CMS_Caching, fileUrl, out file, out item);
				if (item != null && !item.Web.IsAppWeb)
				{
					if (file == null)
					{
						ULS.SendTraceTag(946698809u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "item with URL '{0}' has no published version.  Creating empty cache record.", localPath);
						target = BlobCacheEntry.CreateCacheEntry(localPath, item, null, this, isHostNamedSite, generatedInfo);
					}
					else
					{
						bool flag = false;
						ULS.SendTraceTag(946698849u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "item with URL '{0}' has a published version.  Creating cache record.", localPath);
						target = BlobCacheEntry.CreateCacheEntry(localPath, item, file, this, isHostNamedSite, generatedInfo);
						target.Size = file.Length;
						string path2 = (driveLocation + target.LocalPath).ToUpperInvariant();
						string directoryName = Path.GetDirectoryName(path2);
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path2);
						string text = Path.GetExtension(path2);
						if (string.IsNullOrEmpty(text))
						{
							text = ".cache";
						}
						target.CheckedInPath = Path.Combine(directoryName, fileNameWithoutExtension + "-" + GetCompressedGuid() + text);
						string tempFileNameForTransfer = GetTempFileNameForTransfer(target);
						try
						{
							if (file.Length > largeFileThresholdInBytes)
							{
								ULS.SendTraceTag(946698850u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "item with URL '{0}' is a large file.  Defer fetching from WSS.", localPath);
							}
							else if ((int)item.File.Level == 1 && !etagMatches)
							{
								ULS.SendTraceTag(946698851u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "item with URL '{0}' is a small file and the current version is published.  Fetching from WSS now.", localPath);
								CreateFile(tempFileNameForTransfer, file, target, readChunkSizeInBytes, generatedInfo);
								flag = true;
							}
							else
							{
								ULS.SendTraceTag(946698852u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "item with URL '{0}' is a small file but the current version is not the published version.  Defer fetching from WSS until we know the request will get the published version.", localPath);
							}
						}
						catch (FileNotFoundException)
						{
							ULS.SendTraceTag(959985269u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to cache URL {0}.  The item was found, but the file was not found", path.AbsoluteUri);
							target = null;
						}
						if (target != null && flag)
						{
							ULS.SendTraceTag(946698853u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "item with URL '{0}' was successfully fetched.  Moving temp file '{1}' to final location '{2}'.", localPath, tempFileNameForTransfer, target.CheckedInPath);
							try
							{
								File.Move(tempFileNameForTransfer, target.CheckedInPath);
							}
							catch (IOException)
							{
								ULS.SendTraceTag(946698854u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Moving temp file '{0}' to final location '{1}'.  We should never get collissions here.  Deleting temp file.", tempFileNameForTransfer, target.CheckedInPath);
								File.Delete(tempFileNameForTransfer);
							}
							target.Status = BlobCacheEntry.TransferStatus.FilePresent;
						}
					}
				}
				else
				{
					target = null;
				}
				string text2 = localPath;
				if (isHostNamedSite && siteId != Guid.Empty)
				{
					text2 = HostNamedSites.GetNewLocalPath(siteId, localPath);
				}
				if (target == null)
				{
					ULS.SendTraceTag(946698855u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Failed to get entry for URL '{0}', creating invalid cache entry.", localPath);
					target = BlobCacheEntry.CreateInvalidCacheEntry(text2);
					if (etagMatches)
					{
						SPUserEngagement.WriteLog("BlobCacheFileSavings", new Dictionary<string, object> { { "BlobCacheUncachedFileLength", file.Length } });
					}
				}
				if (target != null)
				{
					ULS.SendTraceTag(946698856u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Moving cache record for item with URL '{0}' into the cache.", localPath);
					using (mutex.AcquireWriterLock())
					{
						EnsureCacheIndexes(target, val2);
						if (target.ItemId > -1)
						{
							BlobCacheEntry value = null;
							if (cache.TryGetValue(target.LocalPath, out value))
							{
								ULS.SendTraceTag(946698857u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Another thread beat us to getting a cache record into the cache for item with URL '{0}'.  Using existing record.", localPath);
								DeleteEntry(target);
								target = value;
							}
							else
							{
								cache[target.LocalPath] = target;
								indexNeedsUpdate = true;
								if (target.Status == BlobCacheEntry.TransferStatus.FilePresent)
								{
									UpdateCacheSize(target, remove: false, writePerfCounters: true);
								}
								ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheTotalAdds_Count, 1L);
								if (currentSize > maxSize)
								{
									OverFlow();
								}
							}
						}
						else
						{
							ULS.SendTraceTag(946698858u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "URL '{0}' is an invalid URL.  Caching the URL.", localPath);
							invalidUrls[text2] = " ";
						}
						return;
					}
				}
			}
			catch (Exception ex3)
			{
				if (ex3 is ThreadAbortException)
				{
					ULS.SendTraceTag(946698859u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Thread abort exception occurred.  This is expected when the app pool is coming down immediately.  Generally we would expect a Stop(true) call to have occurred already.  Message: {0}", ex3.Message);
				}
				else
				{
					ULS.SendTraceTag(3978714u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Blob cache FetchItemFromWss() failed with exception {0}. \n Stack Trace {1}", ex3.Message, ex3.StackTrace);
				}
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
		});
		return target;
	}

	private void OverFlow()
	{
		int count = cache.Count;
		KeyValuePair<string, BlobCacheEntry>[] array = new KeyValuePair<string, BlobCacheEntry>[cache.Count];
		int num = 0;
		foreach (KeyValuePair<string, BlobCacheEntry> item in cache)
		{
			array[checked(num++)] = item;
		}
		Array.Sort(array, new BlobCacheEntry.SortByUsageCount());
		KeyValuePair<string, BlobCacheEntry>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			KeyValuePair<string, BlobCacheEntry> keyValuePair = array2[i];
			if (keyValuePair.Value != null)
			{
				keyValuePair.Value.DecrementHitCount();
			}
		}
		num = 0;
		checked
		{
			while (currentSize > (long)((double)maxSize * 0.8) && num < cache.Count)
			{
				KeyValuePair<string, BlobCacheEntry> keyValuePair2 = array[num++];
				if (keyValuePair2.Value == null)
				{
					continue;
				}
				BlobCacheEntry value = keyValuePair2.Value;
				if (value.Size <= 0 || (value.Status != BlobCacheEntry.TransferStatus.FilePresent && value.Status != BlobCacheEntry.TransferStatus.FileTransferInProgress))
				{
					continue;
				}
				RemoveEntry(value, writePerfCounters: false);
				totalItemsOverflowed++;
				for (int num2 = fileSizeBucketsLowerBounds.Length - 1; num2 >= 0; num2--)
				{
					if (value.Size > fileSizeBucketsLowerBounds[num2])
					{
						itemsOverflowedBucket[num2]++;
						break;
					}
				}
			}
			WriteCacheSizePerfCounters();
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheTotalCompacts_Count, 1L);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheTotalDiscards_Count, count - cache.Count);
			ULSEvent.eventCmsBlobCacheTrimmingCache_s.Send(driveLocation);
		}
	}

	public void RewriteUrl(object sender, EventArgs e, bool preAuthenticate)
	{
		try
		{
			RewriteUrlCore(sender, e, preAuthenticate);
		}
		catch (Exception ex)
		{
			if (!(ex is ThreadAbortException))
			{
				if (HttpContext.Current.Response.IsClientConnected)
				{
					ULS.SendTraceTag(1646862u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Blob cache : RewriteUrl unable to serve file from cache hence falling back top WSS to handle the request. Exception {0}. \n Stack Trace {1}. .", ex.Message, ex.StackTrace);
				}
				else
				{
					ULS.SendTraceTag(2430602u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Blob cache : RewriteUrl unable to serve file from cache since the client is disconnected.");
				}
			}
		}
	}

	private void RewriteUrlCore(object sender, EventArgs e, bool preAuthenticate)
	{
		if (!ownsCacheToken || !Caching)
		{
			ULS.SendTraceTag(18104344u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, $"RewriteUrlCore returning early due to (ownsCacheToken=[{ownsCacheToken}]) (Caching=[{Caching}])");
			return;
		}
		HttpApplication httpApplication = (HttpApplication)sender;
		HttpContext context = httpApplication.Context;
		if (!preAuthenticate && SPAppRequestContext.Current != null)
		{
			ULS.SendTraceTag(18104345u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "RewriteUrlCore returning early because we're in an authenticated app web request");
			return;
		}
		if (!context.Request.HttpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase) && !context.Request.HttpMethod.Equals("HEAD", StringComparison.OrdinalIgnoreCase))
		{
			ULS.SendTraceTag(18104346u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, $"RewriteUrlCore returning early because this isn't a GET or HEAD request (context.Request.HttpMethod=[{context.Request.HttpMethod}])");
			return;
		}
		string text = CommonUtilities.CurrentUri.LocalPath.ToUpperInvariant();
		if (skipRegEx.IsMatch(text))
		{
			ULS.SendTraceTag(18104347u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, $"RewriteUrlCore returning early because the local path matches the skip regex (localPath=[{text}])");
			return;
		}
		if (IsWebDAVRequest(context.Request))
		{
			ULS.SendTraceTag(18104348u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, string.Format("RewriteUrlCore returning early because this is a WebDAV request (translateHeader=[{0}])", context.Request.Headers["translate"]));
			return;
		}
		if (SkipRequest)
		{
			ULS.SendTraceTag(2757409u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "SkipRequest = true; bypassing blob cache for this request");
			return;
		}
		if (matchingRegEx.IsMatch(text))
		{
			ULS.SendTraceTag(946698861u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl: Found item that could be served out of cache: {0}", text);
			using Microsoft.SharePoint.Publishing.ReliabilityMonitoring.SPReliabilityMonitor sPReliabilityMonitor = new Microsoft.SharePoint.Publishing.ReliabilityMonitoring.SPReliabilityMonitor("Blob Cache Handle Request", TaggingUtilities.ReserveTag(5562511u), TaggingUtilities.ReserveTag(5562512u), TaggingUtilities.ReserveTag(5562513u), (SPLogType)0);
			try
			{
				HandleCacheableFile(preAuthenticate, text, context, sPReliabilityMonitor);
				return;
			}
			catch (Exception ex)
			{
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5562514u), ex);
				throw;
			}
		}
		ULS.SendTraceTag(18104349u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, $"RewriteUrlCore returning early because the local path doesn't match the cache regex (localPath=[{text}])");
	}

	private void HandleCacheableFile(bool preAuthenticate, string localPath, HttpContext context, Microsoft.SharePoint.Publishing.ReliabilityMonitoring.SPReliabilityMonitor reliabilityMonitor)
	{
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Expected O, but got Unknown
		//IL_0699: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Expected O, but got Unknown
		//IL_04db: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e1: Expected O, but got Unknown
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		using (new BlobCacheRequestMonitor(perfHandle, localPath))
		{
			Interlocked.Increment(ref totalRequests);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheHitRatio_RawBase, 1L);
			bool flag = !context.Request.IsAuthenticated;
			bool flag2 = false;
			bool isHostNamedSite = false;
			SiteEntry siteEntry = null;
			Guid guid = Guid.Empty;
			try
			{
				if (!hostNamedSites.IsInitialized)
				{
					ULS.SendTraceTag(1698117995u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl : Initializing hostNamedSites");
					using (mutex.AcquireWriterLock())
					{
						if (!hostNamedSites.IsInitialized)
						{
							hostNamedSites.Initialize(CommonUtilities.CurrentUri.ToString());
						}
					}
				}
				string text = CommonUtilities.CurrentUri.ToString();
				if (!hostNamedSites.IsKnownAlternateUrl(CommonUtilities.CurrentUri))
				{
					int num = 0;
					SPMonitoredScope val = new SPMonitoredScope("BlobCache.RewriteUrl : Get site ID for a site" + instanceId, 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num) });
					try
					{
						SPSite val2 = new SPSite(text);
						try
						{
							guid = val2.ID;
						}
						finally
						{
							((IDisposable)val2)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val)?.Dispose();
					}
					ULS.SendTraceTag(1698117996u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl : This url {0} looks like it is a host named site since it is not a known alternate url. ", CommonUtilities.CurrentUri);
					using (mutex.AcquireReaderLock())
					{
						ULS.SendTraceTag(1698117997u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "RewriteUrl : Check if we have already seen this site");
						siteEntry = hostNamedSites.GetHostNamedSiteEntry(guid);
					}
					if (siteEntry == null)
					{
						if (preAuthenticate)
						{
							reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562515u), "preAuthenticate");
							return;
						}
						SPSite site = SPContext.Current.Site;
						if (site.HostHeaderIsSiteName)
						{
							bool isPublishingSite = PublishingSite.IsPublishingSite(site);
							using (mutex.AcquireWriterLock())
							{
								ULS.SendTraceTag(1698117998u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "RewriteUrl : Acquired WriterLock. Now adding the site to the list of known host named sites. Url : {0} SiteID : {1}", CommonUtilities.CurrentUri, site.ID);
								hostNamedSites.AddSite(site, isPublishingSite);
								siteEntry = hostNamedSites.GetHostNamedSiteEntry(guid);
								if (siteEntry == null)
								{
									ULS.SendTraceTag(1646861u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "RewriteUrl : Unable to add site to the HostMap table. Url : {0} SiteID : {1}", CommonUtilities.CurrentUri, site.ID);
								}
							}
						}
						else
						{
							ULS.SendTraceTag(1698117999u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl : This site id not a host named site. Url : {0} SiteID : {1}", CommonUtilities.CurrentUri, site.ID);
						}
					}
					else
					{
						ULS.SendTraceTag(1698118000u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "RewriteUrl : This is a known url of a host named site with ID : {0}", guid);
					}
					if (siteEntry != null)
					{
						ULS.SendTraceTag(1698118001u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl : Mapping the local path to a new local path since this is a host named site. Current local path is : {0}", localPath);
						localPath = HostNamedSites.GetNewLocalPath(guid, localPath);
						isHostNamedSite = true;
						ULS.SendTraceTag(1698118002u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl : Mapping to new local path done. New local path is : {0}", localPath);
					}
				}
			}
			catch (Exception ex)
			{
				reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562516u), "Failed to map to host named site collection. WSS to handle request.");
				ULS.SendTraceTag(2208675u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Blob cache : RewriteUrl failed hence we will let WSS handle the request. Exception {0}. \n Stack Trace {1}. .", ex.Message, ex.StackTrace);
				return;
			}
			BlobGeneratedInfo generatedRequestInfo = BlobGeneratedInfo.GetGeneratedRequestInfo(this, context, guid);
			if (generatedRequestInfo != null)
			{
				localPath = generatedRequestInfo.GenerateLocalPath(localPath);
				ULS.SendTraceTag(1341139u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "RewriteUrl : Request is made to a blob cache generated file. New local path : {0}", localPath);
			}
			if (!ValidateStoragePath(localPath))
			{
				ULS.SendTraceTag(1731421495u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Item '{0}' cannot be stored on disk because path is too long. Falling back to WSS.", localPath);
				if (!preAuthenticate)
				{
					HandleOneOffIfGenerated(context, generatedRequestInfo);
				}
				reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562517u), "Path too long");
				return;
			}
			IDisposable disposable = mutex.AcquireReaderLock();
			BlobCacheEntry value = null;
			try
			{
				if (!cache.TryGetValue(localPath, out value) && !invalidUrls.ContainsKey(localPath))
				{
					if (preAuthenticate)
					{
						reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562518u), "We won't get involved if it hasn't been cached on a pre-authenticate.");
						return;
					}
					disposable.Dispose();
					flag2 = true;
					ULS.SendTraceTag(946698862u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' not found in cache.  Fetching it now.", localPath);
					try
					{
						int num2 = 8;
						SPMonitoredScope val3 = new SPMonitoredScope("BlobCache.RewriteUrl : Fetch File from WSS" + instanceId, 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num2) });
						try
						{
							value = FetchItemFromWss(CommonUtilities.CurrentUri, isHostNamedSite, generatedRequestInfo, context);
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(896229744u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to cache URL {0}.  File was not found", localPath);
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(896229745u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to cache value for URL {0}, error was {1}.", localPath, ex3.ToString());
					}
				}
				else if (value != null && value.Status == BlobCacheEntry.TransferStatus.FileTransferInProgress)
				{
					ULS.SendTraceTag(946698863u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is in progress already.  Sharing the temp file '{1}'.", localPath, value.InTransferInfo.TempFilePath);
				}
			}
			finally
			{
				if (!flag2)
				{
					try
					{
						disposable.Dispose();
					}
					catch (ObjectDisposedException)
					{
						ULS.SendTraceTag(2373578u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Disposing the readLockScope object again. This would happen in the case where the first call to readLockScope failed with an exception.");
					}
				}
			}
			bool flag3 = false;
			if (value != null)
			{
				if (preAuthenticate && !value.AnonymousVisible)
				{
					reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562519u), "preAuthenticate == true && target.AnonymousVisible == false");
					return;
				}
				if (preAuthenticate && !flag && (value.CheckedOutUserId != 0 || value.DraftOwnerId != 0))
				{
					reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562520u), "validate the file information in the post authenticate path");
					return;
				}
				if (value.Status != BlobCacheEntry.TransferStatus.NoPublishedVersionExists)
				{
					ULS.SendTraceTag(946698864u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' was found in cache.  Now need to figure out if this request has rights to see the published version.", localPath);
					try
					{
						int num3 = 2;
						SPMonitoredScope val4 = new SPMonitoredScope("BlobCache.RewriteUrl : Serve Cached File" + instanceId, 1000u, (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[1] { (ISPScopedPerformanceMonitor)new SPSqlQueryCounter(num3) });
						try
						{
							flag3 = HandleCachedFile(context, value, flag, siteEntry, generatedRequestInfo, preAuthenticate);
							if (flag3)
							{
								reliabilityMonitor.Success();
							}
							else
							{
								reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(8739018u), "Cache miss.");
							}
						}
						finally
						{
							((IDisposable)val4)?.Dispose();
						}
					}
					catch (FileNotFoundException)
					{
						reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562521u), "Cached file not found on disk. WSS to handle.");
						ULS.SendTraceTag(946698866u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to cache file {0}.  The item was found, but the file was not found", value.LocalPath);
					}
				}
				else
				{
					reliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5562522u), "Found in cache but no published version exists. WSS to handle.");
					ULS.SendTraceTag(946698867u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' was found in cache but no published version exists.  Letting WSS serve it.", localPath);
				}
			}
			if (!preAuthenticate && !flag3 && context.Response.IsClientConnected)
			{
				HandleOneOffIfGenerated(context, generatedRequestInfo);
			}
		}
	}

	private bool HandleCachedFile(HttpContext context, BlobCacheEntry target, bool anonymousUser, SiteEntry currentSiteEntry, BlobGeneratedInfo generatedInfo, bool preAuthenticate)
	{
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Invalid comparison between Unknown and I8
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected O, but got Unknown
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Invalid comparison between Unknown and I8
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Invalid comparison between Unknown and I4
		//IL_0500: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Invalid comparison between Unknown and I8
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Invalid comparison between Unknown and I4
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Invalid comparison between Unknown and I8
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Invalid comparison between Unknown and I8
		checked
		{
			target.HitCount++;
		}
		if (target.Cacheable)
		{
			if (preAuthenticate)
			{
				if (target.AnonymousVisible && target.CheckedOutUserId == 0 && target.DraftOwnerId == 0)
				{
					ULS.SendTraceTag(946698869u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' has no draft nor checked out version and is accessible to anonymous users.  Sending cached file in preauth.", target.LocalPath);
					return SendCachedFile(context, target, currentSiteEntry, generatedInfo);
				}
				return true;
			}
			if (target.AnonymousVisible)
			{
				if (anonymousUser || (target.CheckedOutUserId == 0 && target.DraftOwnerId == 0))
				{
					ULS.SendTraceTag(2434825u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' has no draft nor checked out version and is accessible to anonymous users.  Sending cached file.", target.LocalPath);
					return SendCachedFile(context, target, currentSiteEntry, generatedInfo);
				}
			}
			else if (anonymousUser)
			{
				CacheMiss();
				ULS.SendTraceTag(946698868u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is not accessible by anonymous user.  Let WSS handle this request.", target.LocalPath);
				return true;
			}
			EnsureAuthenticatedRights(target.SiteId, Guid.Empty);
			if (target.CheckedOutUserId == 0 && target.DraftOwnerId == 0 && target.IsPublished)
			{
				EnsureAuthenticatedRights(target.SiteId, target.Acl);
				ULS.SendTraceTag(946698870u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' has only a published version.  Find out if requesting user has rights to view it.", target.LocalPath);
				SPBasePermissions val = authUserRights[target.SiteId][target.Acl];
				if ((long)(val = (SPBasePermissions)(val & 1)) == 1)
				{
					ULS.SendTraceTag(946698871u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is viewable by all authenticated users.  Send the file.", target.LocalPath);
					return SendCachedFile(context, target, currentSiteEntry, generatedInfo);
				}
			}
			SPSite currentSite = null;
			SPWeb val2 = null;
			bool flag = false;
			if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Web != null)
			{
				currentSite = SPContext.Current.Site;
				val2 = SPContext.Current.Web;
				flag = true;
			}
			else
			{
				ULS.SendTraceTag(394326u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "HandleCachedFile: Opening SPSite & SPWeb since SPContext Site & Web are not available.");
				currentSite = new SPSite(CommonUtilities.CurrentUri.AbsoluteUri);
				val2 = currentSite.OpenWeb();
			}
			try
			{
				CodeToRunElevated val3 = null;
				if (val2.CurrentUser != null && (((SPMember)val2.CurrentUser).ID == target.CheckedOutUserId || ((SPMember)val2.CurrentUser).ID == target.DraftOwnerId))
				{
					ULS.SendTraceTag(946698872u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' has either a checked out or draft version that is owned by the requesting user.  Let WSS handle this request. (RequestingUserID: {1}, CheckedOutUserId: {2}, DraftOwnerId: {3}", target.LocalPath, ((SPMember)val2.CurrentUser).ID, target.CheckedOutUserId, target.DraftOwnerId);
					CacheMiss();
					return false;
				}
				ICacheManager manager = CacheManagerFactory.GetManager(currentSite);
				SPReusableAcl acl = manager.AclCache.GetAclForScope(target.Acl, disposeOfSite: true);
				if (acl == null)
				{
					if (val3 == null)
					{
						val3 = (CodeToRunElevated)delegate
						{
							//IL_0010: Unknown result type (might be due to invalid IL or missing references)
							//IL_0016: Expected O, but got Unknown
							SPSite val4 = new SPSite(currentSite.ID);
							try
							{
								acl = val4.GetReusableAclForScope(target.Acl);
							}
							finally
							{
								((IDisposable)val4)?.Dispose();
							}
						};
					}
					SPSecurity.RunWithElevatedPrivileges(val3);
					if (acl != null)
					{
						manager.AclCache[target.Acl] = acl;
					}
					else
					{
						ULS.SendTraceTag(946698873u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Failed to get ACL for item '{0}'.", target.LocalPath);
					}
				}
				if (acl != null)
				{
					SPBasePermissions effectiveRightsForAcl = GetEffectiveRightsForAcl(currentSite, acl, val2);
					if (target.DraftOwnerId != 0)
					{
						if ((int)target.DraftVisibility == 2 && (long)(effectiveRightsForAcl & 0x10) == 16)
						{
							ULS.SendTraceTag(946698874u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Requesting user has approver rights for item '{0}' and the item allows approvers to see drafts.  Let WSS handle this request.", target.LocalPath);
							CacheMiss();
							return false;
						}
						if ((int)target.DraftVisibility == 0 && (long)(effectiveRightsForAcl & 1) == 1)
						{
							ULS.SendTraceTag(946745392u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Requesting user has view item rights for item '{0}' and the item allows readers to see drafts.  Let WSS handle this request.", target.LocalPath);
							CacheMiss();
							return false;
						}
						if ((int)target.DraftVisibility == 1 && (long)(effectiveRightsForAcl & 4) == 4)
						{
							ULS.SendTraceTag(2434826u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Requesting user has edit item rights for item '{0}' and the item allows readers to see drafts.  Let WSS handle this request.", target.LocalPath);
							CacheMiss();
							return false;
						}
					}
					if ((long)(effectiveRightsForAcl & 1) == 0)
					{
						ULS.SendTraceTag(946745393u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Requesting user does not have view item rights for item '{0}'.  Let WSS handle this request.", target.LocalPath);
						CacheMiss();
						return true;
					}
					if (val2.CurrentUser != null)
					{
						ULS.SendTraceTag(946745394u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "User can see item '{0}'.  Send it.", target.LocalPath);
						return SendCachedFile(context, target, val2.CurrentUser.UserToken, currentSiteEntry, generatedInfo);
					}
					ULS.SendTraceTag(946745395u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Anonymous user can see item '{0}'.  Send it.", target.LocalPath);
					return SendCachedFile(context, target, currentSiteEntry, generatedInfo);
				}
			}
			finally
			{
				if (!flag)
				{
					val2.Close();
					currentSite.Close();
				}
			}
		}
		else
		{
			ULS.SendTraceTag(946745396u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is not cacheable.  Let this fall through to WSS.", target.LocalPath);
		}
		CacheMiss();
		return false;
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "71818ac8-7627-49ab-acc1-2bc7b0e02f0f" })]
	private void HandleOneOffIfGenerated(HttpContext context, BlobGeneratedInfo generatedInfo)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		if (generatedInfo == null)
		{
			return;
		}
		string rawUrl = context.Request.RawUrl;
		string localPath = CommonUtilities.CurrentUri.LocalPath;
		ULS.SendTraceTag(1341140u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Generating one off file from the cache for {0}", rawUrl);
		SPWeb val = null;
		SPSite val2 = null;
		object obj = null;
		checked
		{
			try
			{
				try
				{
					val2 = new SPSite(CommonUtilities.CurrentUri.ToString());
					val = val2.OpenWeb();
					obj = val.GetObject(SPResourcePath.FromDecodedUrl(localPath));
				}
				catch (SPException)
				{
				}
				catch (ArgumentException)
				{
				}
				catch (FileNotFoundException)
				{
				}
				if (val.IsAppWeb)
				{
					return;
				}
				if (obj != null)
				{
					SPListItem val3 = (SPListItem)((obj is SPListItem) ? obj : null);
					SPFile val4 = null;
					if (val3 != null)
					{
						val4 = val3.File;
					}
					if (val3 == null || val4 == null)
					{
						return;
					}
					try
					{
						if (!TryHandleOneOffHeaders(context, generatedInfo, val4))
						{
							ULS.SendTraceTag(1341142u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Starting one off generation based on file '{0}'.", rawUrl);
							if (!generatedInfo.IsValidFile(val4))
							{
								ULS.SendTraceTag(2404691u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Generation based on file '{0}' skipped, the file failed the generation validation.", rawUrl);
								return;
							}
							Stream stream = generatedInfo.GenerateFile(val4);
							ULS.SendTraceTag(1341143u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Generation based on file '{0}' compelte, starting to write it back.", rawUrl);
							WriteMimeType(context, localPath, generatedInfo);
							try
							{
								Stream outputStream = context.Response.OutputStream;
								long num = stream.Length;
								byte[] buffer = new byte[readChunkSizeInBytes];
								try
								{
									while (num > 0)
									{
										int num2 = readChunkSizeInBytes;
										if (num < num2)
										{
											num2 = (int)num;
										}
										stream.Read(buffer, 0, num2);
										outputStream.Write(buffer, 0, num2);
										num -= num2;
									}
								}
								finally
								{
									buffer = null;
								}
							}
							finally
							{
								stream?.Close();
							}
						}
					}
					catch (FileNotFoundException)
					{
						ULS.SendTraceTag(1341144u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Unable to generate file based on {0}.  The item was found, but the file was not found", localPath);
						return;
					}
					ULS.SendTraceTag(1341145u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "One off Generated file for {0} sent to the client successfuly.", rawUrl);
					context.Response.End();
				}
				else
				{
					ULS.SendTraceTag(1341146u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Failed to get item '{0}' for generated file", localPath);
				}
			}
			catch (Exception ex5)
			{
				if (!(ex5 is ThreadAbortException))
				{
					ULSEvent.eventCmsBlobCacheError_s.Send(ex5.Message);
				}
			}
			finally
			{
				if (val != null)
				{
					val.Close();
				}
				if (val2 != null)
				{
					val2.Close();
				}
			}
		}
	}

	[SuppressPoundPercentUnsafeRef(new string[] { "4bfb69d4-33a9-4a8d-881d-2fdbffbb0634" })]
	private static bool TryHandleOneOffHeaders(HttpContext context, BlobGeneratedInfo generatedInfo, SPFile file)
	{
		string fileETag = BlobCacheEntry.GetFileETag(file);
		if (string.IsNullOrEmpty(fileETag))
		{
			return false;
		}
		fileETag = generatedInfo.GenerateEtag(fileETag);
		context.Response.Cache.SetCacheability(HttpCacheability.ServerAndPrivate);
		context.Response.Cache.AppendCacheExtension("must-revalidate, proxy-revalidate");
		context.Response.Cache.SetETag(fileETag);
		return HandleIfNoneMatch(context, fileETag, file.Url);
	}

	private void WriteMimeType(HttpContext context, string checkedInPath, BlobGeneratedInfo generatedInfo)
	{
		string text = null;
		if (generatedInfo == null)
		{
			int num = checkedInPath.LastIndexOf('.');
			if (num > 0)
			{
				text = MimeMapping.GetMimeMapping(checkedInPath);
				ULS.SendTraceTag(1341147u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Getting MIME type based on file extension for '{0}' to '{1}'", checkedInPath, text);
			}
			else
			{
				ULS.SendTraceTag(946745399u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Checked in file with no extension: '{0}'", checkedInPath);
			}
		}
		else
		{
			text = generatedInfo.GetMimeType();
			ULS.SendTraceTag(1341148u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Getting MIME type for generated file '{0}' as '{1}'", checkedInPath, text);
		}
		if (!string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(946745397u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Setting MIME type for requested file '{0}' to '{1}'", checkedInPath, text);
			context.Response.ContentType = text;
			return;
		}
		ULS.SendTraceTag(1341149u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "Unable to determine MIME type for request '{0}'. Header is not set", checkedInPath, text);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ShieldMimeTypeOctetStream))
		{
			ULS.SendTraceTag(4847516u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Monitorable, "MIME Header is not set, defaulting MIME type to be application/octet-stream.");
			context.Response.ContentType = "application/octet-stream";
		}
	}

	private void CacheMiss()
	{
		ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheMiss_Rate, 1L);
		ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheMiss_Count, 1L);
	}

	private static bool HandleIfNoneMatch(HttpContext context, BlobCacheEntry target)
	{
		return HandleIfNoneMatch(context, target.Etag, target.LocalPath);
	}

	private static bool HandleIfNoneMatch(HttpContext context, string currentETag, string localPath)
	{
		string text = context.Request.Headers["If-None-Match"];
		if (!string.IsNullOrEmpty(text))
		{
			if (text == currentETag || DoesBaseETagMatchImageRenditionETag(text, currentETag))
			{
				ULS.SendTraceTag(946745400u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Incoming request for '{0}' has current etag, returning 304", localPath);
				context.Response.StatusCode = 304;
				context.Response.AddHeader("Content-Length", "0");
				context.ApplicationInstance.CompleteRequest();
				return true;
			}
			ULS.SendTraceTag(946745401u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Incoming request for '{0}' has an etag ('{1}') which is not the current one ('{2}'). Serve the request.", localPath, text, currentETag);
		}
		return false;
	}

	private static bool HandleIfUnmodifiedSince(HttpContext context, BlobCacheEntry target)
	{
		string text = context.Request.Headers["If-Unmodified-Since"];
		DateTime minValue = DateTime.MinValue;
		if (!string.IsNullOrEmpty(text))
		{
			try
			{
				minValue = DateTime.ParseExact(text, "r", CultureInfo.InvariantCulture);
				if (minValue != target.TimeLastModified)
				{
					ULS.SendTraceTag(946745441u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "If-Unmodified-Since header ('{1}') for item '{0}' not equal to current TimeLastModified ('{2}').  Sending 412 response.", target.LocalPath, text, target.TimeLastModified);
					context.Response.StatusCode = 412;
					context.ApplicationInstance.CompleteRequest();
					return true;
				}
				ULS.SendTraceTag(946745442u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "If-Unmodified-Since header ('{1}') for item '{0}' matches current TimeLastModified ('{2}').  We will serve the response.", target.LocalPath, text, target.TimeLastModified);
			}
			catch (FormatException)
			{
				minValue = DateTime.MinValue;
				ULS.SendTraceTag(946745443u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Invalid If-Unmodified-Since header received: '{0}'.  Ignoring.", text);
			}
		}
		return false;
	}

	private static bool HandleIfMatch(HttpContext context, BlobCacheEntry target)
	{
		string text = context.Request.Headers["If-Match"];
		if (!string.IsNullOrEmpty(text))
		{
			if (text != target.Etag)
			{
				ULS.SendTraceTag(946745444u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "If-Match header ('{1}') for item '{0}' not equal to current current ETag ('{2}').  Sending 412 response.", target.LocalPath, text, target.Etag);
				context.Response.StatusCode = 412;
				context.ApplicationInstance.CompleteRequest();
				return true;
			}
			ULS.SendTraceTag(946745445u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "If-Match header ('{1}') for item '{0}' matches current ETag ('{2}').  We will serve the response.", target.LocalPath, text, target.Etag);
		}
		return false;
	}

	private static void HandleIfRange(HttpContext context, BlobCacheEntry target, HttpByteRange byteRange)
	{
		string text = context.Request.Headers["If-Range"];
		if (!string.IsNullOrEmpty(text))
		{
			if (text == target.Etag)
			{
				ULS.SendTraceTag(946745446u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "If-Range header ('{1}') for item '{0}' matches current ETag ('{2}').  We will serve the partial response.", target.LocalPath, text, target.Etag);
			}
			else
			{
				ULS.SendTraceTag(946745447u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "If-Range header ('{1}') for item '{0}' does not match current ETag ('{2}').  We will serve the full response.", target.LocalPath, text, target.Etag);
				byteRange.SetToFullFile();
			}
		}
	}

	private static bool ETagMatches(HttpContext context, string currentETag, string localPath)
	{
		if (context != null && localPath != null)
		{
			string text = context.Request.Headers["If-None-Match"];
			if (!string.IsNullOrEmpty(text))
			{
				if (text == currentETag || DoesBaseETagMatchImageRenditionETag(text, currentETag))
				{
					ULS.SendTraceTag(17867970u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "[INFO] Incoming request for '{0}' has current etag, returning 304", localPath);
					return true;
				}
				ULS.SendTraceTag(17867971u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "[INFO] Incoming request for '{0}' has an etag ('{1}') which is not the current one ('{2}'). Serve the request.", localPath, text, currentETag);
			}
		}
		return false;
	}

	private bool SendCachedFile(HttpContext context, BlobCacheEntry target, SiteEntry currentSiteEntry, BlobGeneratedInfo generatedInfo)
	{
		return SendCachedFile(context, target, null, currentSiteEntry, generatedInfo);
	}

	private static void WriteAuditIfEnabled(BlobCacheEntry cacheEntry)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		if (cacheEntry == null || !SPAuditLog.Enabled)
		{
			return;
		}
		try
		{
			Uri currentUri = CommonUtilities.CurrentUri;
			string text = cacheEntry.ServerRelativePath.ToLowerInvariant();
			string urlFileName = SPUtility.GetUrlFileName(text.TrimEnd('/', '\\'));
			SharePointFileOperationAuditRecord val = new SharePointFileOperationAuditRecord();
			((BaseAuditRecord)val).Operation = ((object)(SharePointAuditOperation)107).ToString();
			((SharePointBaseAuditRecord)val).Site = cacheEntry.SiteId;
			((SharePointBaseAuditRecord)val).WebId = cacheEntry.WebId;
			((SharePointBaseAuditRecord)val).ListId = cacheEntry.ListId;
			((SharePointBaseAuditRecord)val).ListItemUniqueId = cacheEntry.ListItemUniqueId;
			((SharePointBaseAuditRecord)val).CustomUniqueId = false;
			((AuditRecord)val).ObjectId = currentUri.ToString().ToLowerInvariant();
			if (!string.IsNullOrWhiteSpace(cacheEntry.SiteUrl))
			{
				val.SiteUrl = (cacheEntry.SiteUrl.EndsWith("/") ? cacheEntry.SiteUrl : (cacheEntry.SiteUrl + "/"));
				Uri uri = new Uri(val.SiteUrl);
				val.SourceRelativeUrl = SPUtility.GetUrlDirectory(Uri.UnescapeDataString(uri.MakeRelativeUri(currentUri).ToString()));
			}
			else
			{
				string text2 = currentUri.GetLeftPart(UriPartial.Path).ToLowerInvariant().Replace(text, "");
				val.SiteUrl = (text2.EndsWith("/") ? text2 : (text2 + "/"));
				val.SourceRelativeUrl = SPUtility.GetUrlDirectory(text);
			}
			val.SourceFileName = urlFileName;
			val.SourceFileExtension = urlFileName.Substring(checked(urlFileName.LastIndexOf('.') + 1));
			((SharePointBaseAuditRecord)val).ItemType = ((object)(SPFileSystemObjectType)0).ToString();
			Dictionary<string, KeyValuePair<bool, string>> dictionary = new Dictionary<string, KeyValuePair<bool, string>>();
			dictionary.Add(SPAuditLog.FileOperationPropertyKeys[2], new KeyValuePair<bool, string>(key: false, cacheEntry.WebTemplateId.ToString()));
			if (cacheEntry.SiteId != Guid.Empty)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[1], new KeyValuePair<bool, string>(key: false, cacheEntry.SiteId.ToString()));
			}
			if (cacheEntry.WebId != Guid.Empty)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[5], new KeyValuePair<bool, string>(key: false, cacheEntry.WebId.ToString()));
			}
			if (cacheEntry.ListItemUniqueId != Guid.Empty)
			{
				dictionary.Add(SPAuditLog.FileOperationPropertyKeys[0], new KeyValuePair<bool, string>(key: false, cacheEntry.ListItemUniqueId.ToString()));
			}
			if (cacheEntry.ContentDbId != Guid.Empty)
			{
				dictionary.Add("ContentDbId", new KeyValuePair<bool, string>(key: false, cacheEntry.ContentDbId.ToString()));
			}
			if (!string.IsNullOrWhiteSpace(cacheEntry.FarmLabel))
			{
				dictionary.Add("FarmLabel", new KeyValuePair<bool, string>(key: false, cacheEntry.FarmLabel));
			}
			SPAuditLog.WriteAudit((SharePointBaseAuditRecord)(object)val, dictionary);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(24135616u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "BlobCache.WriteAuditIfEnabled() - Exception occurred. Error message: {0}", ex.ToString());
		}
	}

	internal static SafeSerialization.ExplicitReferenceSerializationBinder<object> CreateAllowedTypesSerializationBinder()
	{
		HashSet<Type> hashSet = new HashSet<Type>();
		hashSet.Add(typeof(Guid));
		hashSet.Add(typeof(List<string>));
		hashSet.Add(typeof(string));
		hashSet.Add(typeof(bool));
		hashSet.Add(typeof(InTransferInfo));
		hashSet.Add(typeof(Dictionary<Guid, string>));
		hashSet.Add(typeof(Dictionary<Guid, InTransferInfo>));
		hashSet.Add(typeof(Dictionary<string, InTransferInfo>));
		hashSet.Add(typeof(KeyValuePair<string, InTransferInfo>));
		return new SafeSerialization.ExplicitReferenceSerializationBinder<object>("Sharepoint BlobCache Deserialization", hashSet);
	}

	private bool SendCachedFile(HttpContext context, BlobCacheEntry target, SPUserToken currentUserToken, SiteEntry currentSiteEntry, BlobGeneratedInfo generatedInfo)
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		checked
		{
			totalHitCount++;
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheHit_Rate, 1L);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheHit_Count, 1L);
			ULS.PerfmonInstanceIncrement(perfHandle, PCID.CmsInstanceBlobCacheHit_Ratio, 1L);
			SetResponseHeaders(context, target);
			if (HandleIfNoneMatch(context, target) || HandleIfUnmodifiedSince(context, target) || HandleIfMatch(context, target))
			{
				return true;
			}
			bool fileSent = false;
			SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
			{
				if (target.Status == BlobCacheEntry.TransferStatus.FileNotYetTransferred)
				{
					string tempFileNameForTransfer = GetTempFileNameForTransfer(target);
					if (target.Size > largeFileThresholdInBytes && generatedInfo == null)
					{
						ULS.SendTraceTag(946745448u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is a large file and has not yet been transferred into the cache.  Fire up a background thread to stream it to temp file '{1}'.", target.LocalPath, tempFileNameForTransfer);
						StartStreamingFile(tempFileNameForTransfer, target, currentUserToken);
					}
					else
					{
						ULS.SendTraceTag(946745449u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is a small file and has not yet been transferred into the cache.  Go fetch it directly.", target.LocalPath, tempFileNameForTransfer);
						bool flag = false;
						try
						{
							if (!TryFetchItemFromWss(target, currentUserToken, generatedInfo))
							{
								ULS.SendTraceTag(946745451u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' appeared to be a small file but the currently requested version is large ({1} bytes).  Fire up a background thread to stream it to temp file '{2}'.", target.LocalPath, target.Size, tempFileNameForTransfer);
								StartStreamingFile(tempFileNameForTransfer, target, currentUserToken);
							}
						}
						catch (FileNotFoundException)
						{
							ULS.SendTraceTag(946745452u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Unable to cache file '{0}'.  The item was found, but the file was not found", target.LocalPath);
							throw;
						}
					}
				}
				HttpByteRange byteRange = HttpByteRange.GetByteRange(context, target.Size);
				HandleIfRange(context, target, byteRange);
				FileStream fileStream = null;
				InTransferInfo inTransferInfo = null;
				if (target.Status == BlobCacheEntry.TransferStatus.FileTransferInProgress)
				{
					ULS.SendTraceTag(946745453u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is in progress.  Open the temp file.", target.LocalPath);
					using (mutex.AcquireReaderLock())
					{
						if (target.Status == BlobCacheEntry.TransferStatus.FileTransferInProgress)
						{
							fileStream = target.InTransferInfo.CreateReadStream();
							inTransferInfo = target.InTransferInfo;
						}
						else
						{
							ULS.SendTraceTag(946745454u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Item '{0}' was in progress but now appears to be complete? (status == {1}).", target.LocalPath, target.Status.ToString());
						}
					}
				}
				if (fileStream != null)
				{
					try
					{
						bool flag2 = IsBlobThrottleEnabled(context, target, currentSiteEntry);
						if (flag2 && IsBlobThrottled(context, currentSiteEntry))
						{
							return;
						}
						using (new BlobThrottlingScope(currentSiteEntry, flag2))
						{
							WriteMimeType(context, target.CheckedInPath, generatedInfo);
							inTransferInfo.WaitForFirstWrite();
							byteRange.FileSize = target.Size;
							WriteAuditIfEnabled(target);
							if (!SendDynamicResponse(context, target, inTransferInfo, fileStream, byteRange, readChunkSizeInBytes, isDebugMode))
							{
								ULS.SendTraceTag(946745456u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "Dynamic response did not finish successfully.");
								fileSent = true;
								context.Response.End();
							}
							ULS.SendTraceTag(946745457u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Completing request.");
							context.ApplicationInstance.CompleteRequest();
							return;
						}
					}
					finally
					{
						fileStream.Close();
					}
				}
				if (target.Status == BlobCacheEntry.TransferStatus.FilePresent)
				{
					ULS.SendTraceTag(946745458u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Item '{0}' is fully cached.", target.LocalPath);
					WriteMimeType(context, target.CheckedInPath, generatedInfo);
					context.Response.Cache.SetLastModified(target.TimeLastModified.ToLocalTime());
					try
					{
						bool flag3 = IsBlobThrottleEnabled(context, target, currentSiteEntry);
						if (!flag3 || !IsBlobThrottled(context, currentSiteEntry))
						{
							using (new BlobThrottlingScope(currentSiteEntry, flag3))
							{
								AddDebugHeaders(context, target, isDebugMode);
								WriteAuditIfEnabled(target);
								if (byteRange.IsRange)
								{
									ULS.SendTraceTag(946745459u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Request for item '{0}' is a byte range.  Setting headers to: {1}", target.LocalPath, byteRange.ToString());
									context.Response.AppendHeader("Content-Length", byteRange.ByteCount.ToString(CultureInfo.InvariantCulture));
									SetRangeResponseHeaders(context, byteRange);
									ULS.SendTraceTag(946745461u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Calling TransmitFile for item '{0}' with firstByte: {1}, byteCount: {2}.", target.LocalPath, byteRange.FirstByte, byteRange.ByteCount);
									context.Response.TransmitFile(target.CheckedInPath, byteRange.FirstByte, byteRange.ByteCount);
									context.Response.Flush();
									CompleteRequest(context);
								}
								else
								{
									ULS.SendTraceTag(946745462u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Request for item '{0}' is a full file request.", target.LocalPath);
									context.Response.AppendHeader("Content-Length", target.Size.ToString(CultureInfo.InvariantCulture));
									context.Response.TransmitFile(target.CheckedInPath);
									context.Response.Flush();
									fileSent = true;
									CompleteRequest(context);
								}
							}
							ULS.SendTraceTag(946745464u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "TransmitFile for item '{0}' returned (file not necessarily completely sent yet).", target.LocalPath);
						}
						return;
					}
					catch (HttpException ex2)
					{
						if (context.Response.IsClientConnected)
						{
							ULS.SendExceptionTag(946745465u, ULSCat.msoulscat_CMS_Caching, ex2, "Unexpected HttpException while client is still connected.");
						}
						ClearHeaders(context);
						return;
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(1714517616u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "TransmitFile for item '{0}' failed due to exception : '{1}'). Fall back to WSS.", target.LocalPath, ex3);
						ClearHeaders(context);
						return;
					}
				}
				ULS.SendTraceTag(946745648u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Did not handle request for item '{0}'.  Something bad must have happened.", target.LocalPath);
			});
			return fileSent;
		}
	}

	private void SetResponseHeaders(HttpContext context, BlobCacheEntry target)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		context.Response.Cache.SetCacheability(HttpCacheability.Public);
		if ((SPPersistedObject)(object)currentWebApplication == (SPPersistedObject)null)
		{
			SPSite val = new SPSite(CommonUtilities.CurrentUri.ToString(), SPUserToken.SystemAccount);
			try
			{
				currentWebApplication = val.WebApplication;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		if (UserProfileGlobal.ShouldUseEnhancedBrowserCachingForUserPhotos(currentWebApplication) && OverrideMaxAgeInSeconds.HasValue)
		{
			ULS.SendTraceTag(2757410u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "OverrideMaxAgeInSeconds.HasValue is true; setting maximum max-age in response headers");
			context.Response.Cache.SetMaxAge(new TimeSpan(0, 0, OverrideMaxAgeInSeconds.Value));
		}
		else
		{
			context.Response.Cache.SetMaxAge(new TimeSpan(0, 0, maxAge));
		}
		context.Response.Cache.SetETag(target.Etag);
		context.Response.AppendHeader("Accept-Ranges", "bytes");
	}

	private bool IsBlobThrottled(HttpContext context, SiteEntry siteEntry)
	{
		bool flag = false;
		string text = CommonUtilities.CurrentUri.ToString();
		ULS.SendTraceTag(394327u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Entering IsBlobThrottled : this.blobThrottlingEnabled = '{0}', Url = '{1}'", blobThrottlingEnabled, text);
		if ((blobThrottlingEnabled || siteEntry != null) && siteEntry.RequestCount >= blobThrottlingThreshold)
		{
			string host = CommonUtilities.CurrentUri.Host;
			string text2 = blobThrottlingThreshold.ToString(CultureInfo.InvariantCulture);
			string text3 = siteEntry.IsPublishingSite.ToString(CultureInfo.InvariantCulture);
			ULS.SendTraceTag(394328u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.High, "Blobcache Throttling throttled the following URL '{0}'. Additional Information - Host Name : '{1}'. Throttling Threshold : '{2}'. IsPublishing Site = '{3}'", text, host, text2, text3);
			flag = true;
			ClearHeaders(context);
			context.Response.AddHeader("Content-Length", "0");
			context.Response.StatusCode = 403;
			context.Response.SubStatusCode = 9;
			CompleteRequest(context);
		}
		ULS.SendTraceTag(394329u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Exiting IsBlobThrottled : Url = '{0}', Current Request Throttled = '{1}'", text, flag);
		return flag;
	}

	internal bool IsBlobThrottleEnabled(HttpContext context, BlobCacheEntry entry, SiteEntry siteEntry)
	{
		bool flag = false;
		if (blobThrottlingEnabled && siteEntry != null && entry != null && entry.Size > largeFileThresholdInBytes)
		{
			flag = true;
			if (blobThrotthlingOnlyAnonymous && context.Request.IsAuthenticated)
			{
				flag = false;
			}
			else if (blobThrotthlingOnlyNonPublishing && siteEntry.IsPublishingSite)
			{
				flag = false;
			}
		}
		ULS.SendTraceTag(394330u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Exiting IsBlobThrottleEnabled : IsThrottling enabled for the current request = '{0}'", flag);
		return flag;
	}

	private static void CompleteRequest(HttpContext context)
	{
		ULS.SendTraceTag(946745466u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Completing request.");
		context.ApplicationInstance.CompleteRequest();
	}

	private static void ClearHeaders(HttpContext context)
	{
		ULS.SendTraceTag(1714517617u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Clearing Response Headers.");
		context.Response.ClearHeaders();
	}

	private static bool SendDynamicResponse(HttpContext context, BlobCacheEntry target, InTransferInfo transferInfo, FileStream inProgressStream, HttpByteRange byteRange, int chunkSize, bool isDebugMode)
	{
		ULS.SendTraceTag(946745649u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Sending dynamic response for file '{0}'", target.LocalPath);
		context.Response.BufferOutput = false;
		if (byteRange.IsRange)
		{
			ULS.SendTraceTag(946745650u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Sending byte range headers for file '{0}': {1}", target.LocalPath, byteRange.ToString());
			SetRangeResponseHeaders(context, byteRange);
		}
		long byteCount = byteRange.ByteCount;
		long num = 0L;
		context.Response.AppendHeader("Content-Length", byteCount.ToString(CultureInfo.InvariantCulture));
		AddDebugHeaders(context, target, isDebugMode);
		context.Response.Cache.SetLastModified(target.TimeLastModified.ToLocalTime());
		bool flag = true;
		byte[] array = new byte[chunkSize];
		checked
		{
			try
			{
				if (context.Response.IsClientConnected)
				{
					ULS.SendTraceTag(946745652u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Seeking to byte {0}", byteRange.FirstByte);
					transferInfo.Seek(inProgressStream, byteRange.FirstByte);
					ULS.SendTraceTag(946745653u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Finished seeking to byte {0}", byteRange.FirstByte);
				}
				do
				{
					int num2 = chunkSize;
					if (num + num2 > byteCount)
					{
						num2 = (int)(byteCount - num);
					}
					int num3 = -1;
					if (context.Response.IsClientConnected)
					{
						ULS.SendTraceTag(946745654u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Reading {0} bytes from temp file.", num2);
						num3 = transferInfo.Read(inProgressStream, array, num2);
						ULS.SendTraceTag(946745655u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Read {0} bytes from temp file.", num3);
					}
					else
					{
						ULS.SendTraceTag(1651324001u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "SendDynamicResponse : Client Disconnected.");
					}
					if (context.Response.IsClientConnected)
					{
						ULS.SendTraceTag(946745656u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Writing {0} bytes to response.", num3);
						context.Response.OutputStream.Write(array, 0, num3);
					}
					else
					{
						ULS.SendTraceTag(1651324002u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "SendDynamicResponse : Client Disconnected.");
					}
					if (context.Response.IsClientConnected)
					{
						ULS.SendTraceTag(946745657u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.VerboseEx, "Flushing response.");
						context.Response.Flush();
						num += num3;
						if (num3 < num2)
						{
							ULS.SendTraceTag(946745697u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Unexpected, "Failed to read correct # of bytes from file '{0}'.  rangeStart={1}, rangeEnd={2}, fileSize={3}, bytesRead={4}, bytesToRead={5}, curBytesRead={6}", target.LocalPath, byteRange.FirstByte.ToString(CultureInfo.InvariantCulture), byteRange.LastByte.ToString(CultureInfo.InvariantCulture), byteRange.FileSize.ToString(CultureInfo.InvariantCulture), num.ToString(CultureInfo.InvariantCulture), num2.ToString(CultureInfo.InvariantCulture), num3.ToString(CultureInfo.InvariantCulture));
							num = byteCount;
							flag = false;
						}
					}
					else
					{
						ULS.SendTraceTag(1651324003u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "SendDynamicResponse : Client Disconnected.");
					}
				}
				while (num < byteCount && context.Response.IsClientConnected && flag);
			}
			catch (HttpException ex)
			{
				if (context.Response.IsClientConnected)
				{
					ULS.SendExceptionTag(946745698u, ULSCat.msoulscat_CMS_Caching, ex, "Unexpected HttpException while client is still connected.");
				}
				else
				{
					ULS.SendTraceTag(946745699u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Medium, "HttpException occurred.  Client must have disconnected.");
				}
				flag = false;
			}
			finally
			{
				array = null;
			}
			ULS.SendTraceTag(946745700u, ULSCat.msoulscat_CMS_Caching, ULSTraceLevel.Verbose, "Finished sending dynamic response.  Request completed successfully: {0}, IsClientConnected: {1}.", flag.ToString(CultureInfo.InvariantCulture), context.Response.IsClientConnected.ToString(CultureInfo.InvariantCulture));
			return flag;
		}
	}

	private static void SetRangeResponseHeaders(HttpContext context, HttpByteRange byteRange)
	{
		context.Response.AppendHeader("Content-Range", byteRange.ToString());
		context.Response.StatusCode = 206;
	}

	private static void AddDebugHeaders(HttpContext context, BlobCacheEntry entry, bool isDebugMode)
	{
		if (isDebugMode)
		{
			context.Response.AppendHeader("hit-count", entry.HitCount.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal ListMetaData GetListMetaData(SPList list)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I8
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		bool flag;
		ListMetaData value;
		using (mutex.AcquireUpgradableReaderLock())
		{
			flag = listMetadataMap.TryGetValue(list.ID, out value);
		}
		if (!flag)
		{
			value = new ListMetaData();
			value.AnonymousAccessEnabled = (long)(list.AnonymousPermMask64 & 1) == 1;
			if (!value.AnonymousAccessEnabled)
			{
				value.AnonymousAccessEnabled = list.AllowEveryoneViewItems;
			}
			value.RoleAssignmentId = ((SPSecurableObject)list).RoleAssignments.Id;
			value.DraftVisibility = list.DraftVersionVisibility;
			using (mutex.AcquireWriterLock())
			{
				listMetadataMap[list.ID] = value;
			}
		}
		return value;
	}

	internal static XmlNode GetBlobCacheNodeFromWebConfig(XmlDocument webConfigDoc)
	{
		return webConfigDoc.SelectSingleNode("configuration/SharePoint/BlobCache");
	}

	internal static long GetMaxSizeFromString(string maxSizeAsString)
	{
		long num;
		if (double.TryParse(maxSizeAsString, out var result))
		{
			num = checked((long)(result * 1024.0 * 1024.0 * 1024.0));
			if (num < 1073741824)
			{
				num = 1073741824L;
			}
		}
		else
		{
			num = 10737418240L;
		}
		return num;
	}

	private static string GenerateNewCheckedInPath(string currentCheckedInPath)
	{
		int num = currentCheckedInPath.LastIndexOf('.');
		int length = currentCheckedInPath.LastIndexOf('.', 0, num);
		string text = currentCheckedInPath.Substring(num);
		string text2 = currentCheckedInPath.Substring(0, length);
		return text2 + "." + GetCompressedGuid() + text;
	}

	private bool ValidateStoragePath(string path)
	{
		bool result = false;
		if (path != null && !string.IsNullOrEmpty(driveLocation) && checked(driveLocation.Length + path.Length + 1 + 22) <= 256)
		{
			result = true;
		}
		return result;
	}

	private static string ValidateCacheLocation(string rootCacheLocation)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNullOrEmpty(rootCacheLocation, "rootCacheLocation");
		rootCacheLocation = Path.GetFullPath(rootCacheLocation);
		bool isRoot = true;
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			if (Directory.GetParent(rootCacheLocation) != null)
			{
				isRoot = false;
				CreateDirectory(rootCacheLocation, inheritFromParent: false);
			}
		});
		if (isRoot)
		{
			throw new ArgumentException("The cache location '{0}' should not be a root folder or network location.");
		}
		return rootCacheLocation;
	}

	private static bool IsWebDAVRequest(HttpRequest request)
	{
		if (request == null)
		{
			return false;
		}
		string text = request.Headers["translate"];
		if (!string.IsNullOrEmpty(text) && (text[0] == 'F' || text[0] == 'f'))
		{
			return true;
		}
		return false;
	}

	private static bool DoesBaseETagMatchImageRenditionETag(string incomingETag, string currentETag)
	{
		bool result = false;
		if (!string.IsNullOrEmpty(incomingETag) && !string.IsNullOrEmpty(currentETag))
		{
			result = CommonUtilities.IsImageRenditionETag(incomingETag) && CommonUtilities.BaseETagsMatch(incomingETag, currentETag);
		}
		return result;
	}
}
