using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B8E RID: 2958
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPAsyncFeatureActivationJobUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007D7E RID: 32126 RVA: 0x0039664C File Offset: 0x0039484C
		internal SPAsyncFeatureActivationJobUsageEntry()
		{
		}

		// Token: 0x06007D7F RID: 32127 RVA: 0x003966B8 File Offset: 0x003948B8
		internal SPAsyncFeatureActivationJobUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.siteId);
			info.TryGetValue<string>("ContentDatabase", out this.contentDatabase);
			info.TryGetValue<string>("WebTemplate", out this.webTemplate);
			info.TryGetValue<DateTime>("StartTime", out this.startTime);
			info.TryGetValue<DateTime>("EndTime", out this.endTime);
			info.TryGetValue<long>("Duration", out this.duration);
			info.TryGetValue<long>("WaitTime", out this.waitTime);
			info.TryGetValue<long>("RetryCount", out this.retryCount);
			info.TryGetValue<string>("ErrorMessage", out this.errorMessage);
			info.TryGetValue<bool>("Success", out this.success);
			info.TryGetValue<long>("SqlQueryCount", out this.sqlQueryCount);
			info.TryGetValue<long>("SqlQueryTime", out this.sqlQueryTime);
			info.TryGetValue<long>("SqlConnectionTime", out this.sqlConnectionTime);
			info.TryGetValue<string>("SlowestQueryDatabase", out this.slowestQueryDatabase);
			info.TryGetValue<long>("CpuDuration", out this.cpuDuration);
			info.TryGetValue<long>("CpuCycles", out this.cpuCycles);
			info.TryGetValue<long>("ServiceCallDuration", out this.serviceCallDuration);
			info.TryGetValue<long>("ServiceCallCount", out this.serviceCallCount);
			info.TryGetValue<string>("JobName", out this.jobName);
		}

		// Token: 0x06007D80 RID: 32128 RVA: 0x0039687C File Offset: 0x00394A7C
		public SPAsyncFeatureActivationJobUsageEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.contentDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.webTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.startTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
			this.endTime = (DateTime)data[SPUsageEntry.CommonColumnCount + num++];
			this.duration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.waitTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.retryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.errorMessage = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.success = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlQueryTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlConnectionTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.slowestQueryDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.cpuDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.cpuCycles = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.serviceCallDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.serviceCallCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.jobName = (string)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x17002484 RID: 9348
		// (get) Token: 0x06007D81 RID: 32129 RVA: 0x00396AB2 File Offset: 0x00394CB2
		public override Type ParentType
		{
			get
			{
				return typeof(SPAsyncFeatureActivationJobUsageProvider);
			}
		}

		// Token: 0x17002485 RID: 9349
		// (get) Token: 0x06007D82 RID: 32130 RVA: 0x00396ABE File Offset: 0x00394CBE
		// (set) Token: 0x06007D83 RID: 32131 RVA: 0x00396AC6 File Offset: 0x00394CC6
		public Guid SiteId
		{
			get
			{
				return this.siteId;
			}
			set
			{
				this.siteId = value;
			}
		}

		// Token: 0x17002486 RID: 9350
		// (get) Token: 0x06007D84 RID: 32132 RVA: 0x00396ACF File Offset: 0x00394CCF
		// (set) Token: 0x06007D85 RID: 32133 RVA: 0x00396AD7 File Offset: 0x00394CD7
		public string ContentDatabase
		{
			get
			{
				return this.contentDatabase;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(17609997U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The contentDatabase is null.");
					throw new ArgumentNullException("value");
				}
				this.contentDatabase = value;
			}
		}

		// Token: 0x17002487 RID: 9351
		// (get) Token: 0x06007D86 RID: 32134 RVA: 0x00396B04 File Offset: 0x00394D04
		// (set) Token: 0x06007D87 RID: 32135 RVA: 0x00396B0C File Offset: 0x00394D0C
		public string WebTemplate
		{
			get
			{
				return this.webTemplate;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(17609998U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The webTemplate is null.");
					throw new ArgumentNullException("value");
				}
				this.webTemplate = value;
			}
		}

		// Token: 0x17002488 RID: 9352
		// (get) Token: 0x06007D88 RID: 32136 RVA: 0x00396B39 File Offset: 0x00394D39
		// (set) Token: 0x06007D89 RID: 32137 RVA: 0x00396B41 File Offset: 0x00394D41
		public DateTime StartTime
		{
			get
			{
				return this.startTime;
			}
			set
			{
				this.startTime = value;
			}
		}

		// Token: 0x17002489 RID: 9353
		// (get) Token: 0x06007D8A RID: 32138 RVA: 0x00396B4A File Offset: 0x00394D4A
		// (set) Token: 0x06007D8B RID: 32139 RVA: 0x00396B52 File Offset: 0x00394D52
		public DateTime EndTime
		{
			get
			{
				return this.endTime;
			}
			set
			{
				this.endTime = value;
			}
		}

		// Token: 0x1700248A RID: 9354
		// (get) Token: 0x06007D8C RID: 32140 RVA: 0x00396B5B File Offset: 0x00394D5B
		// (set) Token: 0x06007D8D RID: 32141 RVA: 0x00396B63 File Offset: 0x00394D63
		public long Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x1700248B RID: 9355
		// (get) Token: 0x06007D8E RID: 32142 RVA: 0x00396B6C File Offset: 0x00394D6C
		// (set) Token: 0x06007D8F RID: 32143 RVA: 0x00396B74 File Offset: 0x00394D74
		public long WaitTime
		{
			get
			{
				return this.waitTime;
			}
			set
			{
				this.waitTime = value;
			}
		}

		// Token: 0x1700248C RID: 9356
		// (get) Token: 0x06007D90 RID: 32144 RVA: 0x00396B7D File Offset: 0x00394D7D
		// (set) Token: 0x06007D91 RID: 32145 RVA: 0x00396B85 File Offset: 0x00394D85
		public long RetryCount
		{
			get
			{
				return this.retryCount;
			}
			set
			{
				this.retryCount = value;
			}
		}

		// Token: 0x1700248D RID: 9357
		// (get) Token: 0x06007D92 RID: 32146 RVA: 0x00396B8E File Offset: 0x00394D8E
		// (set) Token: 0x06007D93 RID: 32147 RVA: 0x00396B96 File Offset: 0x00394D96
		public string ErrorMessage
		{
			get
			{
				return this.errorMessage;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(17610001U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The errorMessage is null.");
					throw new ArgumentNullException("value");
				}
				this.errorMessage = value;
			}
		}

		// Token: 0x1700248E RID: 9358
		// (get) Token: 0x06007D94 RID: 32148 RVA: 0x00396BC3 File Offset: 0x00394DC3
		// (set) Token: 0x06007D95 RID: 32149 RVA: 0x00396BCB File Offset: 0x00394DCB
		public bool Success
		{
			get
			{
				return this.success;
			}
			set
			{
				this.success = value;
			}
		}

		// Token: 0x1700248F RID: 9359
		// (get) Token: 0x06007D96 RID: 32150 RVA: 0x00396BD4 File Offset: 0x00394DD4
		// (set) Token: 0x06007D97 RID: 32151 RVA: 0x00396BDC File Offset: 0x00394DDC
		public long SqlQueryCount
		{
			get
			{
				return this.sqlQueryCount;
			}
			set
			{
				this.sqlQueryCount = value;
			}
		}

		// Token: 0x17002490 RID: 9360
		// (get) Token: 0x06007D98 RID: 32152 RVA: 0x00396BE5 File Offset: 0x00394DE5
		// (set) Token: 0x06007D99 RID: 32153 RVA: 0x00396BED File Offset: 0x00394DED
		public long SqlQueryTime
		{
			get
			{
				return this.sqlQueryTime;
			}
			set
			{
				this.sqlQueryTime = value;
			}
		}

		// Token: 0x17002491 RID: 9361
		// (get) Token: 0x06007D9A RID: 32154 RVA: 0x00396BF6 File Offset: 0x00394DF6
		// (set) Token: 0x06007D9B RID: 32155 RVA: 0x00396BFE File Offset: 0x00394DFE
		public long SqlConnectionTime
		{
			get
			{
				return this.sqlConnectionTime;
			}
			set
			{
				this.sqlConnectionTime = value;
			}
		}

		// Token: 0x17002492 RID: 9362
		// (get) Token: 0x06007D9C RID: 32156 RVA: 0x00396C07 File Offset: 0x00394E07
		// (set) Token: 0x06007D9D RID: 32157 RVA: 0x00396C0F File Offset: 0x00394E0F
		public string SlowestQueryDatabase
		{
			get
			{
				return this.slowestQueryDatabase;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(17610002U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The slowestQueryDatabase is null.");
					throw new ArgumentNullException("value");
				}
				this.slowestQueryDatabase = value;
			}
		}

		// Token: 0x17002493 RID: 9363
		// (get) Token: 0x06007D9E RID: 32158 RVA: 0x00396C3C File Offset: 0x00394E3C
		// (set) Token: 0x06007D9F RID: 32159 RVA: 0x00396C44 File Offset: 0x00394E44
		public long CpuDuration
		{
			get
			{
				return this.cpuDuration;
			}
			set
			{
				this.cpuDuration = value;
			}
		}

		// Token: 0x17002494 RID: 9364
		// (get) Token: 0x06007DA0 RID: 32160 RVA: 0x00396C4D File Offset: 0x00394E4D
		// (set) Token: 0x06007DA1 RID: 32161 RVA: 0x00396C55 File Offset: 0x00394E55
		public long CpuCycles
		{
			get
			{
				return this.cpuCycles;
			}
			set
			{
				this.cpuCycles = value;
			}
		}

		// Token: 0x17002495 RID: 9365
		// (get) Token: 0x06007DA2 RID: 32162 RVA: 0x00396C5E File Offset: 0x00394E5E
		// (set) Token: 0x06007DA3 RID: 32163 RVA: 0x00396C66 File Offset: 0x00394E66
		public long ServiceCallDuration
		{
			get
			{
				return this.serviceCallDuration;
			}
			set
			{
				this.serviceCallDuration = value;
			}
		}

		// Token: 0x17002496 RID: 9366
		// (get) Token: 0x06007DA4 RID: 32164 RVA: 0x00396C6F File Offset: 0x00394E6F
		// (set) Token: 0x06007DA5 RID: 32165 RVA: 0x00396C77 File Offset: 0x00394E77
		public long ServiceCallCount
		{
			get
			{
				return this.serviceCallCount;
			}
			set
			{
				this.serviceCallCount = value;
			}
		}

		// Token: 0x17002497 RID: 9367
		// (get) Token: 0x06007DA6 RID: 32166 RVA: 0x00396C80 File Offset: 0x00394E80
		// (set) Token: 0x06007DA7 RID: 32167 RVA: 0x00396C88 File Offset: 0x00394E88
		public string JobName
		{
			get
			{
				return this.jobName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(18362717U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The JobName is null.");
					throw new ArgumentNullException("value");
				}
				this.jobName = value;
			}
		}

		// Token: 0x06007DA8 RID: 32168 RVA: 0x00396CB8 File Offset: 0x00394EB8
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.siteId);
			info.AddValue("ContentDatabase", this.contentDatabase);
			info.AddValue("WebTemplate", this.webTemplate);
			info.AddValue("StartTime", this.startTime);
			info.AddValue("EndTime", this.endTime);
			info.AddValue("Duration", this.duration);
			info.AddValue("WaitTime", this.waitTime);
			info.AddValue("RetryCount", this.retryCount);
			info.AddValue("ErrorMessage", this.errorMessage);
			info.AddValue("Success", this.success);
			info.AddValue("SqlQueryCount", this.sqlQueryCount);
			info.AddValue("SqlQueryTime", this.sqlQueryTime);
			info.AddValue("SqlConnectionTime", this.sqlConnectionTime);
			info.AddValue("SlowestQueryDatabase", this.slowestQueryDatabase);
			info.AddValue("CpuDuration", this.cpuDuration);
			info.AddValue("CpuCycles", this.cpuCycles);
			info.AddValue("ServiceCallDuration", this.serviceCallDuration);
			info.AddValue("ServiceCallCount", this.serviceCallCount);
			info.AddValue("JobName", this.jobName);
		}

		// Token: 0x04004678 RID: 18040
		private Guid siteId = Guid.Empty;

		// Token: 0x04004679 RID: 18041
		private string contentDatabase = string.Empty;

		// Token: 0x0400467A RID: 18042
		private string webTemplate = string.Empty;

		// Token: 0x0400467B RID: 18043
		private DateTime startTime = DateTime.MinValue;

		// Token: 0x0400467C RID: 18044
		private DateTime endTime = DateTime.MinValue;

		// Token: 0x0400467D RID: 18045
		private long duration;

		// Token: 0x0400467E RID: 18046
		private long waitTime;

		// Token: 0x0400467F RID: 18047
		private long retryCount;

		// Token: 0x04004680 RID: 18048
		private string errorMessage = string.Empty;

		// Token: 0x04004681 RID: 18049
		private bool success;

		// Token: 0x04004682 RID: 18050
		private long sqlQueryCount;

		// Token: 0x04004683 RID: 18051
		private long sqlQueryTime;

		// Token: 0x04004684 RID: 18052
		private long sqlConnectionTime;

		// Token: 0x04004685 RID: 18053
		private string slowestQueryDatabase = string.Empty;

		// Token: 0x04004686 RID: 18054
		private long cpuDuration;

		// Token: 0x04004687 RID: 18055
		private long cpuCycles;

		// Token: 0x04004688 RID: 18056
		private long serviceCallDuration;

		// Token: 0x04004689 RID: 18057
		private long serviceCallCount;

		// Token: 0x0400468A RID: 18058
		private string jobName = string.Empty;
	}
}
