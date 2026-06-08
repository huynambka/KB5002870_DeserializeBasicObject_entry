using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BB8 RID: 3000
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPDatabaseWaitStatisticsEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007EE9 RID: 32489 RVA: 0x0039CB64 File Offset: 0x0039AD64
		internal SPDatabaseWaitStatisticsEntry()
		{
		}

		// Token: 0x06007EEA RID: 32490 RVA: 0x0039CB84 File Offset: 0x0039AD84
		internal SPDatabaseWaitStatisticsEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<string>("WaitType", out this.waitType);
			info.TryGetValue<long>("Waits", out this.waits);
			info.TryGetValue<long>("WaitMs", out this.waitMilliseconds);
			info.TryGetValue<long>("MaximumWaitMs", out this.maximumWaitMilliseconds);
			info.TryGetValue<long>("SignalWaitMs", out this.signalWaitMMilliseconds);
			info.TryGetValue<long>("DataPeriodMs", out this.dataPeriodMilliseconds);
			info.TryGetValue<string>("DatabaseServer", out this.databaseServer);
		}

		// Token: 0x06007EEB RID: 32491 RVA: 0x0039CC2C File Offset: 0x0039AE2C
		public SPDatabaseWaitStatisticsEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.waitType = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.waits = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.waitMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.maximumWaitMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.signalWaitMMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.dataPeriodMilliseconds = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.databaseServer = (string)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x170024F9 RID: 9465
		// (get) Token: 0x06007EEC RID: 32492 RVA: 0x0039CD00 File Offset: 0x0039AF00
		public override Type ParentType
		{
			get
			{
				return typeof(SPDatabaseWaitStatisticsProvider);
			}
		}

		// Token: 0x170024FA RID: 9466
		// (get) Token: 0x06007EED RID: 32493 RVA: 0x0039CD0C File Offset: 0x0039AF0C
		// (set) Token: 0x06007EEE RID: 32494 RVA: 0x0039CD14 File Offset: 0x0039AF14
		public string WaitType
		{
			get
			{
				return this.waitType;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(5572161U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The wait type is null.");
					throw new ArgumentNullException("value");
				}
				this.waitType = value;
			}
		}

		// Token: 0x170024FB RID: 9467
		// (get) Token: 0x06007EEF RID: 32495 RVA: 0x0039CD41 File Offset: 0x0039AF41
		// (set) Token: 0x06007EF0 RID: 32496 RVA: 0x0039CD49 File Offset: 0x0039AF49
		public long Waits
		{
			get
			{
				return this.waits;
			}
			set
			{
				if (value < 0L)
				{
					ULS.SendTraceTag(5572162U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The wait count is negative.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.waits = value;
			}
		}

		// Token: 0x170024FC RID: 9468
		// (get) Token: 0x06007EF1 RID: 32497 RVA: 0x0039CD78 File Offset: 0x0039AF78
		// (set) Token: 0x06007EF2 RID: 32498 RVA: 0x0039CD80 File Offset: 0x0039AF80
		public long WaitMilliseconds
		{
			get
			{
				return this.waitMilliseconds;
			}
			set
			{
				if (value < 0L)
				{
					ULS.SendTraceTag(5572163U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The total wait time is negative.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.waitMilliseconds = value;
			}
		}

		// Token: 0x170024FD RID: 9469
		// (get) Token: 0x06007EF3 RID: 32499 RVA: 0x0039CDAF File Offset: 0x0039AFAF
		// (set) Token: 0x06007EF4 RID: 32500 RVA: 0x0039CDB7 File Offset: 0x0039AFB7
		public long MaximumWaitMilliseconds
		{
			get
			{
				return this.maximumWaitMilliseconds;
			}
			set
			{
				if (value < 0L)
				{
					ULS.SendTraceTag(5572164U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The maximum wait time is negative.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.maximumWaitMilliseconds = value;
			}
		}

		// Token: 0x170024FE RID: 9470
		// (get) Token: 0x06007EF5 RID: 32501 RVA: 0x0039CDE6 File Offset: 0x0039AFE6
		// (set) Token: 0x06007EF6 RID: 32502 RVA: 0x0039CDEE File Offset: 0x0039AFEE
		public long SignalWaitMilliseconds
		{
			get
			{
				return this.signalWaitMMilliseconds;
			}
			set
			{
				if (value < 0L)
				{
					ULS.SendTraceTag(5572165U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The signal wait time is negative.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.signalWaitMMilliseconds = value;
			}
		}

		// Token: 0x170024FF RID: 9471
		// (get) Token: 0x06007EF7 RID: 32503 RVA: 0x0039CE1D File Offset: 0x0039B01D
		// (set) Token: 0x06007EF8 RID: 32504 RVA: 0x0039CE25 File Offset: 0x0039B025
		public long DataPeriodMilliseconds
		{
			get
			{
				return this.dataPeriodMilliseconds;
			}
			set
			{
				if (value < 0L)
				{
					ULS.SendTraceTag(5572166U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The data duration is negative.");
					throw new ArgumentOutOfRangeException("value");
				}
				this.dataPeriodMilliseconds = value;
			}
		}

		// Token: 0x17002500 RID: 9472
		// (get) Token: 0x06007EF9 RID: 32505 RVA: 0x0039CE54 File Offset: 0x0039B054
		// (set) Token: 0x06007EFA RID: 32506 RVA: 0x0039CE5C File Offset: 0x0039B05C
		public string DatabaseServer
		{
			get
			{
				return this.databaseServer;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(6398738U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The database server is null.");
					throw new ArgumentNullException("value");
				}
				this.databaseServer = value;
			}
		}

		// Token: 0x06007EFB RID: 32507 RVA: 0x0039CE8C File Offset: 0x0039B08C
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("WaitType", this.waitType);
			info.AddValue("Waits", this.waits);
			info.AddValue("WaitMs", this.waitMilliseconds);
			info.AddValue("MaximumWaitMs", this.maximumWaitMilliseconds);
			info.AddValue("SignalWaitMs", this.signalWaitMMilliseconds);
			info.AddValue("DataPeriodMs", this.dataPeriodMilliseconds);
			info.AddValue("DatabaseServer", this.databaseServer);
		}

		// Token: 0x040047CC RID: 18380
		private string waitType = string.Empty;

		// Token: 0x040047CD RID: 18381
		private long waits;

		// Token: 0x040047CE RID: 18382
		private long waitMilliseconds;

		// Token: 0x040047CF RID: 18383
		private long maximumWaitMilliseconds;

		// Token: 0x040047D0 RID: 18384
		private long signalWaitMMilliseconds;

		// Token: 0x040047D1 RID: 18385
		private long dataPeriodMilliseconds;

		// Token: 0x040047D2 RID: 18386
		private string databaseServer = string.Empty;
	}
}
