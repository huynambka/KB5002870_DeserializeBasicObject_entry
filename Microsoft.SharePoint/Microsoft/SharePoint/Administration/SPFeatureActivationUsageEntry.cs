using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BBD RID: 3005
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPFeatureActivationUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007F29 RID: 32553 RVA: 0x0039DC4C File Offset: 0x0039BE4C
		internal SPFeatureActivationUsageEntry()
		{
		}

		// Token: 0x06007F2A RID: 32554 RVA: 0x0039DCB8 File Offset: 0x0039BEB8
		internal SPFeatureActivationUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.siteId);
			info.TryGetValue<string>("RootWebTemplate", out this.rootWebTemplate);
			info.TryGetValue<Guid>("WebId", out this.webId);
			info.TryGetValue<string>("WebTemplate", out this.webTemplate);
			info.TryGetValue<string>("FeatureName", out this.featureName);
			info.TryGetValue<Guid>("FeatureId", out this.featureId);
			info.TryGetValue<long>("ActivationTimeMs", out this.activationTimeMs);
			info.TryGetValue<long>("SqlQueryCount", out this.sqlQueryCount);
			info.TryGetValue<long>("SqlQueryTime", out this.sqlQueryTime);
			info.TryGetValue<long>("SqlConnectionTime", out this.sqlConnectionTime);
			info.TryGetValue<string>("SlowestQueryDatabase", out this.slowestQueryDatabase);
			info.TryGetValue<long>("CpuDuration", out this.cpuDuration);
			info.TryGetValue<long>("CpuCycles", out this.cpuCycles);
			info.TryGetValue<long>("ServiceCallDuration", out this.serviceCallDuration);
			info.TryGetValue<long>("ServiceCallCount", out this.serviceCallCount);
			info.TryGetValue<string>("FeatureActivationPhase", out this.featureActivationPhase);
			info.TryGetValue<bool>("IsAsynchronousFeatureActivationPhase", out this.isAsynchronousFeatureActivationPhase);
		}

		// Token: 0x06007F2B RID: 32555 RVA: 0x0039DE58 File Offset: 0x0039C058
		public SPFeatureActivationUsageEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.rootWebTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.webId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.webTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.featureName = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.featureId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.activationTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlQueryTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlConnectionTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.slowestQueryDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.cpuDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.cpuCycles = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.serviceCallDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.serviceCallCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.featureActivationPhase = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.isAsynchronousFeatureActivationPhase = (bool)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x17002513 RID: 9491
		// (get) Token: 0x06007F2C RID: 32556 RVA: 0x0039E05E File Offset: 0x0039C25E
		public override Type ParentType
		{
			get
			{
				return typeof(SPFeatureActivationUsageProvider);
			}
		}

		// Token: 0x17002514 RID: 9492
		// (get) Token: 0x06007F2D RID: 32557 RVA: 0x0039E06A File Offset: 0x0039C26A
		// (set) Token: 0x06007F2E RID: 32558 RVA: 0x0039E072 File Offset: 0x0039C272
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

		// Token: 0x17002515 RID: 9493
		// (get) Token: 0x06007F2F RID: 32559 RVA: 0x0039E07B File Offset: 0x0039C27B
		// (set) Token: 0x06007F30 RID: 32560 RVA: 0x0039E083 File Offset: 0x0039C283
		public Guid WebId
		{
			get
			{
				return this.webId;
			}
			set
			{
				this.webId = value;
			}
		}

		// Token: 0x17002516 RID: 9494
		// (get) Token: 0x06007F31 RID: 32561 RVA: 0x0039E08C File Offset: 0x0039C28C
		// (set) Token: 0x06007F32 RID: 32562 RVA: 0x0039E094 File Offset: 0x0039C294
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
					ULS.SendTraceTag(16868544U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The webTemplate is null.");
					throw new ArgumentNullException("value");
				}
				this.webTemplate = value;
			}
		}

		// Token: 0x17002517 RID: 9495
		// (get) Token: 0x06007F33 RID: 32563 RVA: 0x0039E0C1 File Offset: 0x0039C2C1
		// (set) Token: 0x06007F34 RID: 32564 RVA: 0x0039E0C9 File Offset: 0x0039C2C9
		public string RootWebTemplate
		{
			get
			{
				return this.rootWebTemplate;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(16868545U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The rootWebTemplate is null.");
					throw new ArgumentNullException("value");
				}
				this.rootWebTemplate = value;
			}
		}

		// Token: 0x17002518 RID: 9496
		// (get) Token: 0x06007F35 RID: 32565 RVA: 0x0039E0F6 File Offset: 0x0039C2F6
		// (set) Token: 0x06007F36 RID: 32566 RVA: 0x0039E0FE File Offset: 0x0039C2FE
		public string FeatureName
		{
			get
			{
				return this.featureName;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(16868546U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The featureName is null.");
					throw new ArgumentNullException("value");
				}
				this.featureName = value;
			}
		}

		// Token: 0x17002519 RID: 9497
		// (get) Token: 0x06007F37 RID: 32567 RVA: 0x0039E12B File Offset: 0x0039C32B
		// (set) Token: 0x06007F38 RID: 32568 RVA: 0x0039E133 File Offset: 0x0039C333
		public Guid FeatureId
		{
			get
			{
				return this.featureId;
			}
			set
			{
				this.featureId = value;
			}
		}

		// Token: 0x1700251A RID: 9498
		// (get) Token: 0x06007F39 RID: 32569 RVA: 0x0039E13C File Offset: 0x0039C33C
		// (set) Token: 0x06007F3A RID: 32570 RVA: 0x0039E144 File Offset: 0x0039C344
		public long ActivationTimeMs
		{
			get
			{
				return this.activationTimeMs;
			}
			set
			{
				this.activationTimeMs = value;
			}
		}

		// Token: 0x1700251B RID: 9499
		// (get) Token: 0x06007F3B RID: 32571 RVA: 0x0039E14D File Offset: 0x0039C34D
		// (set) Token: 0x06007F3C RID: 32572 RVA: 0x0039E155 File Offset: 0x0039C355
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

		// Token: 0x1700251C RID: 9500
		// (get) Token: 0x06007F3D RID: 32573 RVA: 0x0039E15E File Offset: 0x0039C35E
		// (set) Token: 0x06007F3E RID: 32574 RVA: 0x0039E166 File Offset: 0x0039C366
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

		// Token: 0x1700251D RID: 9501
		// (get) Token: 0x06007F3F RID: 32575 RVA: 0x0039E16F File Offset: 0x0039C36F
		// (set) Token: 0x06007F40 RID: 32576 RVA: 0x0039E177 File Offset: 0x0039C377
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

		// Token: 0x1700251E RID: 9502
		// (get) Token: 0x06007F41 RID: 32577 RVA: 0x0039E180 File Offset: 0x0039C380
		// (set) Token: 0x06007F42 RID: 32578 RVA: 0x0039E188 File Offset: 0x0039C388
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
					ULS.SendTraceTag(16868548U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The slowestQueryDatabase is null.");
					throw new ArgumentNullException("value");
				}
				this.slowestQueryDatabase = value;
			}
		}

		// Token: 0x1700251F RID: 9503
		// (get) Token: 0x06007F43 RID: 32579 RVA: 0x0039E1B5 File Offset: 0x0039C3B5
		// (set) Token: 0x06007F44 RID: 32580 RVA: 0x0039E1BD File Offset: 0x0039C3BD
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

		// Token: 0x17002520 RID: 9504
		// (get) Token: 0x06007F45 RID: 32581 RVA: 0x0039E1C6 File Offset: 0x0039C3C6
		// (set) Token: 0x06007F46 RID: 32582 RVA: 0x0039E1CE File Offset: 0x0039C3CE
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

		// Token: 0x17002521 RID: 9505
		// (get) Token: 0x06007F47 RID: 32583 RVA: 0x0039E1D7 File Offset: 0x0039C3D7
		// (set) Token: 0x06007F48 RID: 32584 RVA: 0x0039E1DF File Offset: 0x0039C3DF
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

		// Token: 0x17002522 RID: 9506
		// (get) Token: 0x06007F49 RID: 32585 RVA: 0x0039E1E8 File Offset: 0x0039C3E8
		// (set) Token: 0x06007F4A RID: 32586 RVA: 0x0039E1F0 File Offset: 0x0039C3F0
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

		// Token: 0x17002523 RID: 9507
		// (get) Token: 0x06007F4B RID: 32587 RVA: 0x0039E1F9 File Offset: 0x0039C3F9
		// (set) Token: 0x06007F4C RID: 32588 RVA: 0x0039E201 File Offset: 0x0039C401
		public string FeatureActivationPhase
		{
			get
			{
				return this.featureActivationPhase;
			}
			set
			{
				if (value == null)
				{
					ULS.SendTraceTag(17400529U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The FeatureActivationPhase is null.");
					throw new ArgumentNullException("value");
				}
				this.featureActivationPhase = value;
			}
		}

		// Token: 0x17002524 RID: 9508
		// (get) Token: 0x06007F4D RID: 32589 RVA: 0x0039E22E File Offset: 0x0039C42E
		// (set) Token: 0x06007F4E RID: 32590 RVA: 0x0039E236 File Offset: 0x0039C436
		public bool IsAsynchronousFeatureActivationPhase
		{
			get
			{
				return this.isAsynchronousFeatureActivationPhase;
			}
			set
			{
				this.isAsynchronousFeatureActivationPhase = value;
			}
		}

		// Token: 0x06007F4F RID: 32591 RVA: 0x0039E240 File Offset: 0x0039C440
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.siteId);
			info.AddValue("RootWebTemplate", this.rootWebTemplate);
			info.AddValue("WebId", this.webId);
			info.AddValue("WebTemplate", this.webTemplate);
			info.AddValue("FeatureName", this.featureName);
			info.AddValue("FeatureId", this.featureId);
			info.AddValue("ActivationTimeMs", this.activationTimeMs);
			info.AddValue("SqlQueryCount", this.sqlQueryCount);
			info.AddValue("SqlQueryTime", this.sqlQueryTime);
			info.AddValue("SqlConnectionTime", this.sqlConnectionTime);
			info.AddValue("SlowestQueryDatabase", this.slowestQueryDatabase);
			info.AddValue("CpuDuration", this.cpuDuration);
			info.AddValue("CpuCycles", this.cpuCycles);
			info.AddValue("ServiceCallDuration", this.serviceCallDuration);
			info.AddValue("ServiceCallCount", this.serviceCallCount);
			info.AddValue("FeatureActivationPhase", this.featureActivationPhase);
			info.AddValue("IsAsynchronousFeatureActivationPhase", this.isAsynchronousFeatureActivationPhase);
		}

		// Token: 0x040047E4 RID: 18404
		private Guid siteId = Guid.Empty;

		// Token: 0x040047E5 RID: 18405
		private string rootWebTemplate = string.Empty;

		// Token: 0x040047E6 RID: 18406
		private Guid webId = Guid.Empty;

		// Token: 0x040047E7 RID: 18407
		private string webTemplate = string.Empty;

		// Token: 0x040047E8 RID: 18408
		private string featureName = string.Empty;

		// Token: 0x040047E9 RID: 18409
		private Guid featureId = Guid.Empty;

		// Token: 0x040047EA RID: 18410
		private long activationTimeMs;

		// Token: 0x040047EB RID: 18411
		private long sqlQueryCount;

		// Token: 0x040047EC RID: 18412
		private long sqlQueryTime;

		// Token: 0x040047ED RID: 18413
		private long sqlConnectionTime;

		// Token: 0x040047EE RID: 18414
		private string slowestQueryDatabase = string.Empty;

		// Token: 0x040047EF RID: 18415
		private long cpuDuration;

		// Token: 0x040047F0 RID: 18416
		private long cpuCycles;

		// Token: 0x040047F1 RID: 18417
		private long serviceCallDuration;

		// Token: 0x040047F2 RID: 18418
		private long serviceCallCount;

		// Token: 0x040047F3 RID: 18419
		private string featureActivationPhase = string.Empty;

		// Token: 0x040047F4 RID: 18420
		private bool isAsynchronousFeatureActivationPhase;
	}
}
