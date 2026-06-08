using System;
using System.Security.Permissions;
using System.Web;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities;

internal static class CobaltVelocityCaches
{
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SharedAccessCache : SPDistributedCache
	{
		private const int DefaultExpirationHours = 1;

		internal override Type ClassType => GetType();

		public SharedAccessCache()
			: base("SharedAccessCache", TimeSpan.FromHours(1.0), SPDistributedCacheContainerType.DistributedAccessCache, encryptData: false)
		{
		}
	}

	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal class SPBouncerStateCache : SPDistributedCache
	{
		private const int DefaultExpirationHours = 1;

		internal override Type ClassType => GetType();

		public SPBouncerStateCache()
			: base("Bouncer", TimeSpan.FromHours(1.0), SPDistributedCacheContainerType.DistributedBouncerCache, encryptData: false)
		{
		}
	}

	internal class FileLockThrottlerCache : SPDistributedCache
	{
		internal override Type ClassType => GetType();

		public FileLockThrottlerCache(double throttlingTimeoutInMinutes)
			: base("FileLockThrottler", TimeSpan.FromMinutes(throttlingTimeoutInMinutes), SPDistributedCacheContainerType.DistributedFileLockThrottlerCache, encryptData: false)
		{
		}
	}

	internal class PerformanceTraceCache : SPDistributedCache
	{
		[Serializable]
		private class CacheObject
		{
			public SystemSerializable<PerformanceTrace> SerializablePerformanceTrace;

			public Atom RealKey;
		}

		private const string InternalKey = "CobaltPerformanceTrace";

		internal override Type ClassType => GetType();

		public static PerformanceTraceCache Create()
		{
			return new PerformanceTraceCache(TimeSpan.FromMinutes(5.0));
		}

		private PerformanceTraceCache(TimeSpan timeToLive)
			: base("PerformanceTrace", timeToLive, SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedFileStorePerformanceTraceCache), encryptData: false)
		{
		}

		public static Atom GetPerformanceTraceKey()
		{
			HttpContext current = HttpContext.Current;
			if (current == null)
			{
				throw new Exception("Error getting performance trace key. HttpContext does not exists.");
			}
			Atom atom = current.Items["PerformanceTraceCacheKey"] as Atom;
			if (atom == null)
			{
				atom = Atom.CreateFromArray(Guid.NewGuid().ToByteArray());
				current.Items["PerformanceTraceCacheKey"] = atom;
			}
			return atom;
		}

		public void Put(PerformanceTrace performanceTrace, Atom key)
		{
			CacheObject cacheObject = new CacheObject();
			cacheObject.SerializablePerformanceTrace = new SystemSerializable<PerformanceTrace>(performanceTrace);
			cacheObject.RealKey = key;
			CacheObject value = cacheObject;
			Put("CobaltPerformanceTrace", value);
		}

		public PerformanceTrace Get(Atom key, out Error error)
		{
			CacheObject cacheObject = GetObject<CacheObject>("CobaltPerformanceTrace");
			if (cacheObject == null)
			{
				error = new Error(ErrorValue.PerformanceTraceNotFound);
				return null;
			}
			CacheObject cacheObject2 = cacheObject;
			if (cacheObject2 == null)
			{
				error = new Error(ErrorValue.InternalImplementationFailure43);
				return null;
			}
			if (!Bytes.AreEqualBytes(key, cacheObject2.RealKey))
			{
				error = new Error(ErrorValue.PerformanceTraceNotFound);
				return null;
			}
			error = null;
			return cacheObject2.SerializablePerformanceTrace.CobaltObject;
		}
	}
}
