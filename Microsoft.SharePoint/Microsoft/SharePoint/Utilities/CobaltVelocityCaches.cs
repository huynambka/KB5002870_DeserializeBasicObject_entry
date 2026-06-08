using System;
using System.Security.Permissions;
using System.Web;
using Cobalt;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Microsoft.SharePoint.DistributedCaching;
using Microsoft.SharePoint.DistributedCaching.Utilities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001151 RID: 4433
	internal static class CobaltVelocityCaches
	{
		// Token: 0x02001152 RID: 4434
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal class SharedAccessCache : SPDistributedCache
		{
			// Token: 0x0600B1C5 RID: 45509 RVA: 0x0047B5E6 File Offset: 0x004797E6
			public SharedAccessCache()
				: base("SharedAccessCache", TimeSpan.FromHours(1.0), SPDistributedCacheContainerType.DistributedAccessCache, false)
			{
			}

			// Token: 0x17003557 RID: 13655
			// (get) Token: 0x0600B1C6 RID: 45510 RVA: 0x0047B603 File Offset: 0x00479803
			internal override Type ClassType
			{
				get
				{
					return base.GetType();
				}
			}

			// Token: 0x040065BE RID: 26046
			private const int DefaultExpirationHours = 1;
		}

		// Token: 0x02001153 RID: 4435
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		internal class SPBouncerStateCache : SPDistributedCache
		{
			// Token: 0x0600B1C7 RID: 45511 RVA: 0x0047B60B File Offset: 0x0047980B
			public SPBouncerStateCache()
				: base("Bouncer", TimeSpan.FromHours(1.0), SPDistributedCacheContainerType.DistributedBouncerCache, false)
			{
			}

			// Token: 0x17003558 RID: 13656
			// (get) Token: 0x0600B1C8 RID: 45512 RVA: 0x0047B628 File Offset: 0x00479828
			internal override Type ClassType
			{
				get
				{
					return base.GetType();
				}
			}

			// Token: 0x040065BF RID: 26047
			private const int DefaultExpirationHours = 1;
		}

		// Token: 0x02001154 RID: 4436
		internal class FileLockThrottlerCache : SPDistributedCache
		{
			// Token: 0x0600B1C9 RID: 45513 RVA: 0x0047B630 File Offset: 0x00479830
			public FileLockThrottlerCache(double throttlingTimeoutInMinutes)
				: base("FileLockThrottler", TimeSpan.FromMinutes(throttlingTimeoutInMinutes), SPDistributedCacheContainerType.DistributedFileLockThrottlerCache, false)
			{
			}

			// Token: 0x17003559 RID: 13657
			// (get) Token: 0x0600B1CA RID: 45514 RVA: 0x0047B646 File Offset: 0x00479846
			internal override Type ClassType
			{
				get
				{
					return base.GetType();
				}
			}
		}

		// Token: 0x02001155 RID: 4437
		internal class PerformanceTraceCache : SPDistributedCache
		{
			// Token: 0x0600B1CB RID: 45515 RVA: 0x0047B64E File Offset: 0x0047984E
			public static CobaltVelocityCaches.PerformanceTraceCache Create()
			{
				return new CobaltVelocityCaches.PerformanceTraceCache(TimeSpan.FromMinutes(5.0));
			}

			// Token: 0x0600B1CC RID: 45516 RVA: 0x0047B663 File Offset: 0x00479863
			private PerformanceTraceCache(TimeSpan timeToLive)
				: base("PerformanceTrace", timeToLive, SPDistributedCacheClusterInfoManager.GetSPDistributedCacheContainerType(SPDistributedCacheContainerType.DistributedFileStorePerformanceTraceCache), false)
			{
			}

			// Token: 0x0600B1CD RID: 45517 RVA: 0x0047B67C File Offset: 0x0047987C
			public static Atom GetPerformanceTraceKey()
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					throw new Exception("Error getting performance trace key. HttpContext does not exists.");
				}
				Atom atom = httpContext.Items["PerformanceTraceCacheKey"] as Atom;
				if (atom == null)
				{
					atom = Atom.CreateFromArray(Guid.NewGuid().ToByteArray());
					httpContext.Items["PerformanceTraceCacheKey"] = atom;
				}
				return atom;
			}

			// Token: 0x0600B1CE RID: 45518 RVA: 0x0047B6DC File Offset: 0x004798DC
			public void Put(PerformanceTrace performanceTrace, Atom key)
			{
				CobaltVelocityCaches.PerformanceTraceCache.CacheObject cacheObject = new CobaltVelocityCaches.PerformanceTraceCache.CacheObject
				{
					SerializablePerformanceTrace = new SystemSerializable<PerformanceTrace>(performanceTrace),
					RealKey = key
				};
				this.Put("CobaltPerformanceTrace", cacheObject);
			}

			// Token: 0x0600B1CF RID: 45519 RVA: 0x0047B714 File Offset: 0x00479914
			public PerformanceTrace Get(Atom key, out Error error)
			{
				CobaltVelocityCaches.PerformanceTraceCache.CacheObject @object = this.GetObject<CobaltVelocityCaches.PerformanceTraceCache.CacheObject>("CobaltPerformanceTrace");
				if (@object == null)
				{
					error = new Error(ErrorValue.PerformanceTraceNotFound, 0U);
					return null;
				}
				CobaltVelocityCaches.PerformanceTraceCache.CacheObject cacheObject = @object;
				if (cacheObject == null)
				{
					error = new Error(ErrorValue.InternalImplementationFailure43, 0U);
					return null;
				}
				if (!Bytes.AreEqualBytes(key, cacheObject.RealKey))
				{
					error = new Error(ErrorValue.PerformanceTraceNotFound, 0U);
					return null;
				}
				error = null;
				return cacheObject.SerializablePerformanceTrace.CobaltObject;
			}

			// Token: 0x1700355A RID: 13658
			// (get) Token: 0x0600B1D0 RID: 45520 RVA: 0x0047B77E File Offset: 0x0047997E
			internal override Type ClassType
			{
				get
				{
					return base.GetType();
				}
			}

			// Token: 0x040065C0 RID: 26048
			private const string InternalKey = "CobaltPerformanceTrace";

			// Token: 0x02001156 RID: 4438
			[Serializable]
			private class CacheObject
			{
				// Token: 0x040065C1 RID: 26049
				public SystemSerializable<PerformanceTrace> SerializablePerformanceTrace;

				// Token: 0x040065C2 RID: 26050
				public Atom RealKey;
			}
		}
	}
}
