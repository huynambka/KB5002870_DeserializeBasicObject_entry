using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A3E RID: 6718
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPDistributedCacheCounter : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor, ISupportNameValuePairsSerialization
	{
		// Token: 0x06010D44 RID: 68932 RVA: 0x00681B46 File Offset: 0x0067FD46
		public SPDistributedCacheCounter(int maxValue)
		{
			this._maxMisses = maxValue;
		}

		// Token: 0x17005324 RID: 21284
		// (get) Token: 0x06010D45 RID: 68933 RVA: 0x00681B60 File Offset: 0x0067FD60
		public int TotalReads
		{
			get
			{
				return this._totalReads;
			}
		}

		// Token: 0x17005325 RID: 21285
		// (get) Token: 0x06010D46 RID: 68934 RVA: 0x00681B68 File Offset: 0x0067FD68
		public int TotalWrites
		{
			get
			{
				return this._totalWrites;
			}
		}

		// Token: 0x17005326 RID: 21286
		// (get) Token: 0x06010D47 RID: 68935 RVA: 0x00681B70 File Offset: 0x0067FD70
		public int TotalReadDuration
		{
			get
			{
				return this._totalReadDuration;
			}
		}

		// Token: 0x17005327 RID: 21287
		// (get) Token: 0x06010D48 RID: 68936 RVA: 0x00681B78 File Offset: 0x0067FD78
		public int TotalWriteDuration
		{
			get
			{
				return this._totalWriteDuration;
			}
		}

		// Token: 0x17005328 RID: 21288
		// (get) Token: 0x06010D49 RID: 68937 RVA: 0x00681B80 File Offset: 0x0067FD80
		public int TotalReadSize
		{
			get
			{
				return this._totalReadSize;
			}
		}

		// Token: 0x17005329 RID: 21289
		// (get) Token: 0x06010D4A RID: 68938 RVA: 0x00681B88 File Offset: 0x0067FD88
		public int TotalWriteSize
		{
			get
			{
				return this._totalWriteSize;
			}
		}

		// Token: 0x1700532A RID: 21290
		// (get) Token: 0x06010D4B RID: 68939 RVA: 0x00681B90 File Offset: 0x0067FD90
		public int TotalMisses
		{
			get
			{
				return this._totalMisses;
			}
		}

		// Token: 0x1700532B RID: 21291
		// (get) Token: 0x06010D4C RID: 68940 RVA: 0x00681B98 File Offset: 0x0067FD98
		public int TotalFailures
		{
			get
			{
				return this._totalFailures;
			}
		}

		// Token: 0x1700532C RID: 21292
		// (get) Token: 0x06010D4D RID: 68941 RVA: 0x00681BA0 File Offset: 0x0067FDA0
		public int TotalHits
		{
			get
			{
				return this._totalObjectsReturned;
			}
		}

		// Token: 0x1700532D RID: 21293
		// (get) Token: 0x06010D4E RID: 68942 RVA: 0x00681BA8 File Offset: 0x0067FDA8
		public int TotalObjectsRequested
		{
			get
			{
				return this._totalObjectsRequested;
			}
		}

		// Token: 0x1700532E RID: 21294
		// (get) Token: 0x06010D4F RID: 68943 RVA: 0x00681BB0 File Offset: 0x0067FDB0
		public virtual string Name
		{
			get
			{
				return "Distributed Cache";
			}
		}

		// Token: 0x1700532F RID: 21295
		// (get) Token: 0x06010D50 RID: 68944 RVA: 0x00681BB7 File Offset: 0x0067FDB7
		public virtual object Value
		{
			get
			{
				return this._totalMisses;
			}
		}

		// Token: 0x17005330 RID: 21296
		// (get) Token: 0x06010D51 RID: 68945 RVA: 0x00681BC4 File Offset: 0x0067FDC4
		public string Description
		{
			get
			{
				return "Distributed Cache Counters";
			}
		}

		// Token: 0x17005331 RID: 21297
		// (get) Token: 0x06010D52 RID: 68946 RVA: 0x00681BCB File Offset: 0x0067FDCB
		public bool ValueIsExcessive
		{
			get
			{
				return this._totalMisses > this._maxMisses;
			}
		}

		// Token: 0x06010D53 RID: 68947 RVA: 0x00681BDB File Offset: 0x0067FDDB
		public string RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x17005332 RID: 21298
		// (get) Token: 0x06010D54 RID: 68948 RVA: 0x00681BE2 File Offset: 0x0067FDE2
		public IList<SPDistributedCacheTelemetryData> CacheTelemetryDetails
		{
			get
			{
				return new List<SPDistributedCacheTelemetryData>(this._cacheTele);
			}
		}

		// Token: 0x06010D55 RID: 68949 RVA: 0x00681BEF File Offset: 0x0067FDEF
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06010D56 RID: 68950 RVA: 0x00681BF8 File Offset: 0x0067FDF8
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06010D57 RID: 68951 RVA: 0x00681BFC File Offset: 0x0067FDFC
		internal void Add(SPDistributedCacheTelemetryData data)
		{
			if (this._cacheTele.Count < 100)
			{
				this._cacheTele.Enqueue(data);
			}
			switch (data.OpType)
			{
			case CacheOperation.Read:
				Interlocked.Increment(ref this._totalReads);
				Interlocked.Add(ref this._totalReadDuration, (int)data.Duration);
				Interlocked.Add(ref this._totalReadSize, data.ObjectSize);
				Interlocked.Add(ref this._totalObjectsRequested, data.NumberOfObjectsRequested);
				Interlocked.Add(ref this._totalObjectsReturned, data.NumberOfObjectsReturned);
				return;
			case CacheOperation.Write:
				Interlocked.Increment(ref this._totalWrites);
				Interlocked.Add(ref this._totalWriteDuration, (int)data.Duration);
				Interlocked.Add(ref this._totalWriteSize, data.ObjectSize);
				return;
			case CacheOperation.Miss:
				Interlocked.Increment(ref this._totalReads);
				Interlocked.Add(ref this._totalReadDuration, (int)data.Duration);
				Interlocked.Add(ref this._totalReadSize, data.ObjectSize);
				Interlocked.Add(ref this._totalObjectsRequested, data.NumberOfObjectsRequested);
				Interlocked.Add(ref this._totalObjectsReturned, data.NumberOfObjectsReturned);
				Interlocked.Add(ref this._totalMisses, data.NumberOfObjectsRequested - data.NumberOfObjectsReturned);
				return;
			case CacheOperation.ReadFailure:
				Interlocked.Increment(ref this._totalReads);
				Interlocked.Add(ref this._totalReadDuration, (int)data.Duration);
				Interlocked.Add(ref this._totalReadSize, data.ObjectSize);
				Interlocked.Increment(ref this._totalFailures);
				Interlocked.Add(ref this._totalObjectsRequested, data.NumberOfObjectsRequested);
				Interlocked.Add(ref this._totalObjectsReturned, data.NumberOfObjectsReturned);
				return;
			case CacheOperation.WriteFailure:
				Interlocked.Increment(ref this._totalWrites);
				Interlocked.Add(ref this._totalWriteDuration, (int)data.Duration);
				Interlocked.Add(ref this._totalWriteSize, data.ObjectSize);
				Interlocked.Increment(ref this._totalFailures);
				return;
			default:
				return;
			}
		}

		// Token: 0x06010D58 RID: 68952 RVA: 0x00681DDC File Offset: 0x0067FFDC
		internal static void AddDataToScope(SPDistributedCacheTelemetryData data, SPMonitoredScope scope)
		{
			while (scope != null)
			{
				SPDistributedCacheCounter monitor = scope.GetMonitor<SPDistributedCacheCounter>();
				if (monitor != null)
				{
					monitor.Add(data);
				}
				scope = scope.Parent;
			}
		}

		// Token: 0x17005333 RID: 21299
		// (get) Token: 0x06010D59 RID: 68953 RVA: 0x00681E07 File Offset: 0x00680007
		public string Namespace
		{
			get
			{
				return "SPDistributedCache";
			}
		}

		// Token: 0x17005334 RID: 21300
		// (get) Token: 0x06010D5A RID: 68954 RVA: 0x00681E10 File Offset: 0x00680010
		public IList<KeyValuePair<string, object>> NameValuePairs
		{
			get
			{
				IList<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				foreach (SPDistributedCacheTelemetryData spdistributedCacheTelemetryData in this._cacheTele)
				{
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetMethodName(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.MethodName));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCacheOperationDuration(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.Duration));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedKey(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.Key));
					switch (spdistributedCacheTelemetryData.OpType)
					{
					case CacheOperation.Read:
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.ObjectSize));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.NumberOfObjectsReturned));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.NumberOfObjectsRequested));
						break;
					case CacheOperation.Write:
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.ObjectSize));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(spdistributedCacheTelemetryData.MethodName), 0));
						break;
					case CacheOperation.Miss:
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(spdistributedCacheTelemetryData.MethodName), 1));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.NumberOfObjectsReturned));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.NumberOfObjectsRequested));
						break;
					case CacheOperation.ReadFailure:
					case CacheOperation.WriteFailure:
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectFailure(spdistributedCacheTelemetryData.MethodName), 1));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectReadSize(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectHitCount(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectWriteSize(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectMissCount(spdistributedCacheTelemetryData.MethodName), 0));
						list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCachedObjectsRequested(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.NumberOfObjectsRequested));
						break;
					}
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCacheCallStack(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.CallStack));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.GetCacheUsageName(spdistributedCacheTelemetryData.MethodName), spdistributedCacheTelemetryData.UsageName));
				}
				if (this._cacheTele.Count<SPDistributedCacheTelemetryData>() > 0)
				{
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheTotalReads, this.TotalReads));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheReadsDuration, this.TotalReadDuration));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheReadsSize, this.TotalReadSize));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheTotalWrites, this.TotalWrites));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheWritesDuration, this.TotalWriteDuration));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheWritesSize, this.TotalWriteSize));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheMisses, this.TotalMisses));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheHits, this.TotalHits));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCacheFailures, this.TotalFailures));
					list.Add(new KeyValuePair<string, object>(DiagnosticsDataNamespaceFactory.SPDistributedCachedObjectsRequested, this.TotalObjectsRequested));
				}
				return list;
			}
		}

		// Token: 0x0400ACF2 RID: 44274
		private int _totalReads;

		// Token: 0x0400ACF3 RID: 44275
		private int _totalWrites;

		// Token: 0x0400ACF4 RID: 44276
		private int _totalReadDuration;

		// Token: 0x0400ACF5 RID: 44277
		private int _totalWriteDuration;

		// Token: 0x0400ACF6 RID: 44278
		private int _totalReadSize;

		// Token: 0x0400ACF7 RID: 44279
		private int _totalWriteSize;

		// Token: 0x0400ACF8 RID: 44280
		private int _totalMisses;

		// Token: 0x0400ACF9 RID: 44281
		private int _maxMisses;

		// Token: 0x0400ACFA RID: 44282
		private int _totalFailures;

		// Token: 0x0400ACFB RID: 44283
		private int _totalObjectsRequested;

		// Token: 0x0400ACFC RID: 44284
		private int _totalObjectsReturned;

		// Token: 0x0400ACFD RID: 44285
		private ConcurrentQueue<SPDistributedCacheTelemetryData> _cacheTele = new ConcurrentQueue<SPDistributedCacheTelemetryData>();
	}
}
