using System;
using System.Diagnostics;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A3F RID: 6719
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheTelemetryData : IDisposable
	{
		// Token: 0x06010D5B RID: 68955 RVA: 0x00682318 File Offset: 0x00680518
		public SPDistributedCacheTelemetryData(bool isDevDashEnabled)
		{
			this._isDevDashEnabled = isDevDashEnabled;
			this._stopWatch.Start();
		}

		// Token: 0x17005335 RID: 21301
		// (get) Token: 0x06010D5C RID: 68956 RVA: 0x0068237F File Offset: 0x0068057F
		// (set) Token: 0x06010D5D RID: 68957 RVA: 0x00682387 File Offset: 0x00680587
		internal string UsageName
		{
			get
			{
				return this._usage;
			}
			set
			{
				this._usage = value;
			}
		}

		// Token: 0x17005336 RID: 21302
		// (get) Token: 0x06010D5E RID: 68958 RVA: 0x00682390 File Offset: 0x00680590
		// (set) Token: 0x06010D5F RID: 68959 RVA: 0x00682398 File Offset: 0x00680598
		internal string Key
		{
			get
			{
				return this._key;
			}
			set
			{
				if (this._isDevDashEnabled)
				{
					this._key = value;
				}
			}
		}

		// Token: 0x17005337 RID: 21303
		// (get) Token: 0x06010D60 RID: 68960 RVA: 0x006823A9 File Offset: 0x006805A9
		// (set) Token: 0x06010D61 RID: 68961 RVA: 0x006823B1 File Offset: 0x006805B1
		internal string MethodName
		{
			get
			{
				return this._methodName;
			}
			set
			{
				this._methodName = value;
			}
		}

		// Token: 0x17005338 RID: 21304
		// (get) Token: 0x06010D62 RID: 68962 RVA: 0x006823BA File Offset: 0x006805BA
		internal double Duration
		{
			get
			{
				return this._duration;
			}
		}

		// Token: 0x17005339 RID: 21305
		// (get) Token: 0x06010D63 RID: 68963 RVA: 0x006823C2 File Offset: 0x006805C2
		// (set) Token: 0x06010D64 RID: 68964 RVA: 0x006823CA File Offset: 0x006805CA
		public int ObjectSize
		{
			get
			{
				return this._objectSize;
			}
			set
			{
				this._objectSize = value;
			}
		}

		// Token: 0x1700533A RID: 21306
		// (get) Token: 0x06010D65 RID: 68965 RVA: 0x006823D3 File Offset: 0x006805D3
		// (set) Token: 0x06010D66 RID: 68966 RVA: 0x006823DB File Offset: 0x006805DB
		public CacheOperation OpType
		{
			get
			{
				return this._op;
			}
			set
			{
				this._op = value;
			}
		}

		// Token: 0x1700533B RID: 21307
		// (get) Token: 0x06010D67 RID: 68967 RVA: 0x006823E4 File Offset: 0x006805E4
		internal string CallStack
		{
			get
			{
				return this._stackTrace;
			}
		}

		// Token: 0x1700533C RID: 21308
		// (get) Token: 0x06010D68 RID: 68968 RVA: 0x006823EC File Offset: 0x006805EC
		// (set) Token: 0x06010D69 RID: 68969 RVA: 0x006823F4 File Offset: 0x006805F4
		internal int NumberOfObjectsRequested
		{
			get
			{
				return this._numberOfObjectsRequested;
			}
			set
			{
				this._numberOfObjectsRequested = value;
			}
		}

		// Token: 0x1700533D RID: 21309
		// (get) Token: 0x06010D6A RID: 68970 RVA: 0x006823FD File Offset: 0x006805FD
		// (set) Token: 0x06010D6B RID: 68971 RVA: 0x00682405 File Offset: 0x00680605
		internal int NumberOfObjectsReturned
		{
			get
			{
				return this._numberOfObjectsReturned;
			}
			set
			{
				this._numberOfObjectsReturned = value;
			}
		}

		// Token: 0x1700533E RID: 21310
		// (get) Token: 0x06010D6C RID: 68972 RVA: 0x0068240E File Offset: 0x0068060E
		// (set) Token: 0x06010D6D RID: 68973 RVA: 0x00682416 File Offset: 0x00680616
		internal string FailedRequestEndPoint
		{
			get
			{
				return this._failedRequestEndPoint;
			}
			set
			{
				this._failedRequestEndPoint = value;
			}
		}

		// Token: 0x06010D6E RID: 68974 RVA: 0x0068241F File Offset: 0x0068061F
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06010D6F RID: 68975 RVA: 0x00682428 File Offset: 0x00680628
		private void Dispose(bool disposing)
		{
			this._stopWatch.Stop();
			this._duration = (double)this._stopWatch.ElapsedTicks / SPDistributedCacheTelemetryData.s_TicksPerMillisecond;
			if (this._isDevDashEnabled && SPMonitoredScope.Current != null)
			{
				this._stackTrace = new StackTrace(6).ToString();
			}
			SPDistributedCacheCounter.AddDataToScope(this, SPMonitoredScope.Current);
			this.WriteUsageEntry();
			if (disposing)
			{
				GC.SuppressFinalize(this);
			}
		}

		// Token: 0x06010D70 RID: 68976 RVA: 0x00682494 File Offset: 0x00680694
		private void WriteUsageEntry()
		{
			SPDistributedCacheUsageEntry spdistributedCacheUsageEntry = new SPDistributedCacheUsageEntry();
			spdistributedCacheUsageEntry.DistributedCacheName = this._usage;
			spdistributedCacheUsageEntry.DistributedCacheApiName = this._methodName;
			spdistributedCacheUsageEntry.DistributedCacheApiDuration = (long)this._duration;
			spdistributedCacheUsageEntry.DistributedCacheObjectSize = (long)this._objectSize;
			spdistributedCacheUsageEntry.DistributedCacheFailedRequestEndPoint = this._failedRequestEndPoint;
			switch (this._op)
			{
			case CacheOperation.Read:
			case CacheOperation.Miss:
				spdistributedCacheUsageEntry.DistributedCacheMisses = (long)(this._numberOfObjectsRequested - this._numberOfObjectsReturned);
				spdistributedCacheUsageEntry.DistributedCacheHits = (long)this._numberOfObjectsReturned;
				spdistributedCacheUsageEntry.DistributedCacheObjectsRequested = (long)this._numberOfObjectsRequested;
				break;
			case CacheOperation.ReadFailure:
				spdistributedCacheUsageEntry.DistributedCacheObjectsRequested = (long)this._numberOfObjectsRequested;
				spdistributedCacheUsageEntry.DistributedCacheFailures = 1L;
				break;
			case CacheOperation.WriteFailure:
				spdistributedCacheUsageEntry.DistributedCacheFailures = 1L;
				break;
			}
			SPDistributedCacheCallUsageManager.WriteUsageEntry(spdistributedCacheUsageEntry);
		}

		// Token: 0x0400ACFE RID: 44286
		private int _objectSize;

		// Token: 0x0400ACFF RID: 44287
		private double _duration;

		// Token: 0x0400AD00 RID: 44288
		private CacheOperation _op;

		// Token: 0x0400AD01 RID: 44289
		private Stopwatch _stopWatch = new Stopwatch();

		// Token: 0x0400AD02 RID: 44290
		private string _usage = string.Empty;

		// Token: 0x0400AD03 RID: 44291
		private string _key = string.Empty;

		// Token: 0x0400AD04 RID: 44292
		private bool _isDevDashEnabled;

		// Token: 0x0400AD05 RID: 44293
		private string _methodName = string.Empty;

		// Token: 0x0400AD06 RID: 44294
		private string _stackTrace = string.Empty;

		// Token: 0x0400AD07 RID: 44295
		private int _numberOfObjectsRequested;

		// Token: 0x0400AD08 RID: 44296
		private int _numberOfObjectsReturned;

		// Token: 0x0400AD09 RID: 44297
		private static double s_TicksPerMillisecond = (double)Stopwatch.Frequency / 1000.0;

		// Token: 0x0400AD0A RID: 44298
		private string _failedRequestEndPoint = string.Empty;
	}
}
