using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BE7 RID: 3047
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal sealed class SPSiteCreationUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x060082F4 RID: 33524 RVA: 0x003ABD4C File Offset: 0x003A9F4C
		internal SPSiteCreationUsageEntry()
		{
		}

		// Token: 0x060082F5 RID: 33525 RVA: 0x003ABD78 File Offset: 0x003A9F78
		internal SPSiteCreationUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid>("SiteId", out this.siteId);
			info.TryGetValue<string>("RootWebTemplate", out this.rootWebTemplate);
			info.TryGetValue<long>("CreationTimeMs", out this.creationTimeMs);
			info.TryGetValue<long>("SqlQueryCount", out this.sqlQueryCount);
			info.TryGetValue<long>("SqlQueryTime", out this.sqlQueryTime);
			info.TryGetValue<long>("SqlConnectionTime", out this.sqlConnectionTime);
			info.TryGetValue<string>("SlowestQueryDatabase", out this.slowestQueryDatabase);
			info.TryGetValue<long>("CpuDuration", out this.cpuDuration);
			info.TryGetValue<long>("CpuCycles", out this.cpuCycles);
			info.TryGetValue<long>("ServiceCallDuration", out this.serviceCallDuration);
			info.TryGetValue<long>("ServiceCallCount", out this.serviceCallCount);
			info.TryGetValue<bool>("CreatingSiteMaster", out this.creatingSiteMaster);
			info.TryGetValue<bool>("CreateFromSiteMaster", out this.createFromSiteMaster);
			info.TryGetValue<bool>("BatchTableCopy", out this.batchTableCopy);
			info.TryGetValue<long>("SiteCopyTimeMs", out this.siteCopyTimeMs);
			info.TryGetValue<long>("SiteCopySqlQueryCount", out this.siteCopySqlQueryCount);
			info.TryGetValue<long>("FeatureActivationTimeMs", out this.featureActivationTimeMs);
			info.TryGetValue<long>("FeatureActivationSqlQueryCount", out this.featureActivationSqlQueryCount);
			info.TryGetValue<long>("RowCopyTimeMs", out this.rowCopyTimeMs);
			info.TryGetValue<bool>("SiteDatabaseOnSqlAzure", out this.siteDatabaseOnSqlAzure);
			info.TryGetValue<long>("DatabaseCheckMillisec", out this.databaseCheckMillisec);
			info.TryGetValue<long>("SiteMasterCheckMillisec", out this.siteMasterCheckMillisec);
			info.TryGetValue<long>("ConfigDBCreateSiteMillisec", out this.configDBCreateSiteMillisec);
			info.TryGetValue<long>("SpRequestCreateSiteMillisec", out this.spRequestCreateSiteMillisec);
			info.TryGetValue<long>("QuotaTemplateMillisec", out this.quotaTemplateMillisec);
			info.TryGetValue<long>("NonSiteMasterBasedCreationMillisec", out this.nonSiteMasterBasedCreationMillisec);
			info.TryGetValue<long>("EnsureSiteMasterMillisec", out this.ensureSiteMasterMillisec);
			info.TryGetValue<long>("UpdateSiteSettingsMillisec", out this.updateSiteSettingsMillisec);
			info.TryGetValue<long>("UpdateRootWebPropertiesMillisec", out this.updateRootWebPropertiesMillisec);
			info.TryGetValue<long>("CopyFinalizationMillisec", out this.copyFinalizationMillisec);
			info.TryGetValue<long>("UpdateSiteSettingsUserInfoMillisec", out this.updateSiteSettingsUserInfoMillisec);
			info.TryGetValue<long>("UpdateSiteSettingsOwnerMillisec", out this.updateSiteSettingsOwnerMillisec);
			info.TryGetValue<long>("UpdateSiteSettingsSubscriptionMillisec", out this.updateSiteSettingsSubscriptionMillisec);
		}

		// Token: 0x060082F6 RID: 33526 RVA: 0x003AC000 File Offset: 0x003AA200
		public SPSiteCreationUsageEntry(object[] data)
			: base(data)
		{
			int num = 0;
			this.siteId = (Guid)data[SPUsageEntry.CommonColumnCount + num++];
			this.rootWebTemplate = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.creationTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlQueryTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.sqlConnectionTime = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.slowestQueryDatabase = (string)data[SPUsageEntry.CommonColumnCount + num++];
			this.cpuDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.cpuCycles = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.serviceCallDuration = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.serviceCallCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.creatingSiteMaster = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.createFromSiteMaster = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.batchTableCopy = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.siteCopyTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.siteCopySqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.FeatureActivationTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.FeatureActivationSqlQueryCount = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.rowCopyTimeMs = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.siteDatabaseOnSqlAzure = (bool)data[SPUsageEntry.CommonColumnCount + num++];
			this.databaseCheckMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.siteMasterCheckMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.configDBCreateSiteMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.spRequestCreateSiteMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.quotaTemplateMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.nonSiteMasterBasedCreationMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.ensureSiteMasterMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.updateSiteSettingsMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.updateRootWebPropertiesMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.copyFinalizationMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.updateSiteSettingsUserInfoMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.updateSiteSettingsOwnerMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
			this.updateSiteSettingsSubscriptionMillisec = (long)data[SPUsageEntry.CommonColumnCount + num++];
		}

		// Token: 0x170026C4 RID: 9924
		// (get) Token: 0x060082F7 RID: 33527 RVA: 0x003AC34F File Offset: 0x003AA54F
		public override Type ParentType
		{
			get
			{
				return typeof(SPSiteCreationUsageProvider);
			}
		}

		// Token: 0x170026C5 RID: 9925
		// (get) Token: 0x060082F8 RID: 33528 RVA: 0x003AC35B File Offset: 0x003AA55B
		// (set) Token: 0x060082F9 RID: 33529 RVA: 0x003AC363 File Offset: 0x003AA563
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

		// Token: 0x170026C6 RID: 9926
		// (get) Token: 0x060082FA RID: 33530 RVA: 0x003AC36C File Offset: 0x003AA56C
		// (set) Token: 0x060082FB RID: 33531 RVA: 0x003AC374 File Offset: 0x003AA574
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
					ULS.SendTraceTag(16868550U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The rootWebTemplate is null.");
					throw new ArgumentNullException("value");
				}
				this.rootWebTemplate = value;
			}
		}

		// Token: 0x170026C7 RID: 9927
		// (get) Token: 0x060082FC RID: 33532 RVA: 0x003AC3A1 File Offset: 0x003AA5A1
		// (set) Token: 0x060082FD RID: 33533 RVA: 0x003AC3A9 File Offset: 0x003AA5A9
		public long CreationTimeMs
		{
			get
			{
				return this.creationTimeMs;
			}
			set
			{
				this.creationTimeMs = value;
			}
		}

		// Token: 0x170026C8 RID: 9928
		// (get) Token: 0x060082FE RID: 33534 RVA: 0x003AC3B2 File Offset: 0x003AA5B2
		// (set) Token: 0x060082FF RID: 33535 RVA: 0x003AC3BA File Offset: 0x003AA5BA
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

		// Token: 0x170026C9 RID: 9929
		// (get) Token: 0x06008300 RID: 33536 RVA: 0x003AC3C3 File Offset: 0x003AA5C3
		// (set) Token: 0x06008301 RID: 33537 RVA: 0x003AC3CB File Offset: 0x003AA5CB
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

		// Token: 0x170026CA RID: 9930
		// (get) Token: 0x06008302 RID: 33538 RVA: 0x003AC3D4 File Offset: 0x003AA5D4
		// (set) Token: 0x06008303 RID: 33539 RVA: 0x003AC3DC File Offset: 0x003AA5DC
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

		// Token: 0x170026CB RID: 9931
		// (get) Token: 0x06008304 RID: 33540 RVA: 0x003AC3E5 File Offset: 0x003AA5E5
		// (set) Token: 0x06008305 RID: 33541 RVA: 0x003AC3ED File Offset: 0x003AA5ED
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
					ULS.SendTraceTag(16868551U, ULSCat.msoulscat_WSS_Usage, ULSTraceLevel.Unexpected, "The slowestQueryDatabase is null.");
					throw new ArgumentNullException("value");
				}
				this.slowestQueryDatabase = value;
			}
		}

		// Token: 0x170026CC RID: 9932
		// (get) Token: 0x06008306 RID: 33542 RVA: 0x003AC41A File Offset: 0x003AA61A
		// (set) Token: 0x06008307 RID: 33543 RVA: 0x003AC422 File Offset: 0x003AA622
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

		// Token: 0x170026CD RID: 9933
		// (get) Token: 0x06008308 RID: 33544 RVA: 0x003AC42B File Offset: 0x003AA62B
		// (set) Token: 0x06008309 RID: 33545 RVA: 0x003AC433 File Offset: 0x003AA633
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

		// Token: 0x170026CE RID: 9934
		// (get) Token: 0x0600830A RID: 33546 RVA: 0x003AC43C File Offset: 0x003AA63C
		// (set) Token: 0x0600830B RID: 33547 RVA: 0x003AC444 File Offset: 0x003AA644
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

		// Token: 0x170026CF RID: 9935
		// (get) Token: 0x0600830C RID: 33548 RVA: 0x003AC44D File Offset: 0x003AA64D
		// (set) Token: 0x0600830D RID: 33549 RVA: 0x003AC455 File Offset: 0x003AA655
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

		// Token: 0x170026D0 RID: 9936
		// (get) Token: 0x0600830E RID: 33550 RVA: 0x003AC45E File Offset: 0x003AA65E
		// (set) Token: 0x0600830F RID: 33551 RVA: 0x003AC466 File Offset: 0x003AA666
		public bool CreatingSiteMaster
		{
			get
			{
				return this.creatingSiteMaster;
			}
			set
			{
				this.creatingSiteMaster = value;
			}
		}

		// Token: 0x170026D1 RID: 9937
		// (get) Token: 0x06008310 RID: 33552 RVA: 0x003AC46F File Offset: 0x003AA66F
		// (set) Token: 0x06008311 RID: 33553 RVA: 0x003AC477 File Offset: 0x003AA677
		public bool CreateFromSiteMaster
		{
			get
			{
				return this.createFromSiteMaster;
			}
			set
			{
				this.createFromSiteMaster = value;
			}
		}

		// Token: 0x170026D2 RID: 9938
		// (get) Token: 0x06008312 RID: 33554 RVA: 0x003AC480 File Offset: 0x003AA680
		// (set) Token: 0x06008313 RID: 33555 RVA: 0x003AC488 File Offset: 0x003AA688
		public bool BatchTableCopy
		{
			get
			{
				return this.batchTableCopy;
			}
			set
			{
				this.batchTableCopy = value;
			}
		}

		// Token: 0x170026D3 RID: 9939
		// (get) Token: 0x06008314 RID: 33556 RVA: 0x003AC491 File Offset: 0x003AA691
		// (set) Token: 0x06008315 RID: 33557 RVA: 0x003AC499 File Offset: 0x003AA699
		public long SiteCopyTimeMs
		{
			get
			{
				return this.siteCopyTimeMs;
			}
			set
			{
				this.siteCopyTimeMs = value;
			}
		}

		// Token: 0x170026D4 RID: 9940
		// (get) Token: 0x06008316 RID: 33558 RVA: 0x003AC4A2 File Offset: 0x003AA6A2
		// (set) Token: 0x06008317 RID: 33559 RVA: 0x003AC4AA File Offset: 0x003AA6AA
		public long RowCopyTimeMs
		{
			get
			{
				return this.rowCopyTimeMs;
			}
			set
			{
				this.rowCopyTimeMs = value;
			}
		}

		// Token: 0x170026D5 RID: 9941
		// (get) Token: 0x06008318 RID: 33560 RVA: 0x003AC4B3 File Offset: 0x003AA6B3
		// (set) Token: 0x06008319 RID: 33561 RVA: 0x003AC4BB File Offset: 0x003AA6BB
		public long SiteCopySqlQueryCount
		{
			get
			{
				return this.siteCopySqlQueryCount;
			}
			set
			{
				this.siteCopySqlQueryCount = value;
			}
		}

		// Token: 0x170026D6 RID: 9942
		// (get) Token: 0x0600831A RID: 33562 RVA: 0x003AC4C4 File Offset: 0x003AA6C4
		// (set) Token: 0x0600831B RID: 33563 RVA: 0x003AC4CC File Offset: 0x003AA6CC
		public long FeatureActivationTimeMs
		{
			get
			{
				return this.featureActivationTimeMs;
			}
			set
			{
				this.featureActivationTimeMs = value;
			}
		}

		// Token: 0x170026D7 RID: 9943
		// (get) Token: 0x0600831C RID: 33564 RVA: 0x003AC4D5 File Offset: 0x003AA6D5
		// (set) Token: 0x0600831D RID: 33565 RVA: 0x003AC4DD File Offset: 0x003AA6DD
		public long FeatureActivationSqlQueryCount
		{
			get
			{
				return this.featureActivationSqlQueryCount;
			}
			set
			{
				this.featureActivationSqlQueryCount = value;
			}
		}

		// Token: 0x170026D8 RID: 9944
		// (get) Token: 0x0600831E RID: 33566 RVA: 0x003AC4E6 File Offset: 0x003AA6E6
		// (set) Token: 0x0600831F RID: 33567 RVA: 0x003AC4EE File Offset: 0x003AA6EE
		public bool SiteDatabaseOnSqlAzure
		{
			get
			{
				return this.siteDatabaseOnSqlAzure;
			}
			set
			{
				this.siteDatabaseOnSqlAzure = value;
			}
		}

		// Token: 0x170026D9 RID: 9945
		// (get) Token: 0x06008320 RID: 33568 RVA: 0x003AC4F7 File Offset: 0x003AA6F7
		// (set) Token: 0x06008321 RID: 33569 RVA: 0x003AC4FF File Offset: 0x003AA6FF
		public long DatabaseCheckMillisec
		{
			get
			{
				return this.databaseCheckMillisec;
			}
			set
			{
				this.databaseCheckMillisec = value;
			}
		}

		// Token: 0x170026DA RID: 9946
		// (get) Token: 0x06008322 RID: 33570 RVA: 0x003AC508 File Offset: 0x003AA708
		// (set) Token: 0x06008323 RID: 33571 RVA: 0x003AC510 File Offset: 0x003AA710
		public long SiteMasterCheckMillisec
		{
			get
			{
				return this.siteMasterCheckMillisec;
			}
			set
			{
				this.siteMasterCheckMillisec = value;
			}
		}

		// Token: 0x170026DB RID: 9947
		// (get) Token: 0x06008324 RID: 33572 RVA: 0x003AC519 File Offset: 0x003AA719
		// (set) Token: 0x06008325 RID: 33573 RVA: 0x003AC521 File Offset: 0x003AA721
		public long ConfigDBCreateSiteMillisec
		{
			get
			{
				return this.configDBCreateSiteMillisec;
			}
			set
			{
				this.configDBCreateSiteMillisec = value;
			}
		}

		// Token: 0x170026DC RID: 9948
		// (get) Token: 0x06008326 RID: 33574 RVA: 0x003AC52A File Offset: 0x003AA72A
		// (set) Token: 0x06008327 RID: 33575 RVA: 0x003AC532 File Offset: 0x003AA732
		public long SpRequestCreateSiteMillisec
		{
			get
			{
				return this.spRequestCreateSiteMillisec;
			}
			set
			{
				this.spRequestCreateSiteMillisec = value;
			}
		}

		// Token: 0x170026DD RID: 9949
		// (get) Token: 0x06008328 RID: 33576 RVA: 0x003AC53B File Offset: 0x003AA73B
		// (set) Token: 0x06008329 RID: 33577 RVA: 0x003AC543 File Offset: 0x003AA743
		public long QuotaTemplateMillisec
		{
			get
			{
				return this.quotaTemplateMillisec;
			}
			set
			{
				this.quotaTemplateMillisec = value;
			}
		}

		// Token: 0x170026DE RID: 9950
		// (get) Token: 0x0600832A RID: 33578 RVA: 0x003AC54C File Offset: 0x003AA74C
		// (set) Token: 0x0600832B RID: 33579 RVA: 0x003AC554 File Offset: 0x003AA754
		public long NonSiteMasterBasedCreationMillisec
		{
			get
			{
				return this.nonSiteMasterBasedCreationMillisec;
			}
			set
			{
				this.nonSiteMasterBasedCreationMillisec = value;
			}
		}

		// Token: 0x170026DF RID: 9951
		// (get) Token: 0x0600832C RID: 33580 RVA: 0x003AC55D File Offset: 0x003AA75D
		// (set) Token: 0x0600832D RID: 33581 RVA: 0x003AC565 File Offset: 0x003AA765
		public long EnsureSiteMasterMillisec
		{
			get
			{
				return this.ensureSiteMasterMillisec;
			}
			set
			{
				this.ensureSiteMasterMillisec = value;
			}
		}

		// Token: 0x170026E0 RID: 9952
		// (get) Token: 0x0600832E RID: 33582 RVA: 0x003AC56E File Offset: 0x003AA76E
		// (set) Token: 0x0600832F RID: 33583 RVA: 0x003AC576 File Offset: 0x003AA776
		public long UpdateSiteSettingsMillisec
		{
			get
			{
				return this.updateSiteSettingsMillisec;
			}
			set
			{
				this.updateSiteSettingsMillisec = value;
			}
		}

		// Token: 0x170026E1 RID: 9953
		// (get) Token: 0x06008330 RID: 33584 RVA: 0x003AC57F File Offset: 0x003AA77F
		// (set) Token: 0x06008331 RID: 33585 RVA: 0x003AC587 File Offset: 0x003AA787
		public long UpdateRootWebPropertiesMillisec
		{
			get
			{
				return this.updateRootWebPropertiesMillisec;
			}
			set
			{
				this.updateRootWebPropertiesMillisec = value;
			}
		}

		// Token: 0x170026E2 RID: 9954
		// (get) Token: 0x06008332 RID: 33586 RVA: 0x003AC590 File Offset: 0x003AA790
		// (set) Token: 0x06008333 RID: 33587 RVA: 0x003AC598 File Offset: 0x003AA798
		public long CopyFinalizationMillisec
		{
			get
			{
				return this.copyFinalizationMillisec;
			}
			set
			{
				this.copyFinalizationMillisec = value;
			}
		}

		// Token: 0x170026E3 RID: 9955
		// (get) Token: 0x06008334 RID: 33588 RVA: 0x003AC5A1 File Offset: 0x003AA7A1
		// (set) Token: 0x06008335 RID: 33589 RVA: 0x003AC5A9 File Offset: 0x003AA7A9
		public long UpdateSiteSettingsUserInfoMillisec
		{
			get
			{
				return this.updateSiteSettingsUserInfoMillisec;
			}
			set
			{
				this.updateSiteSettingsUserInfoMillisec = value;
			}
		}

		// Token: 0x170026E4 RID: 9956
		// (get) Token: 0x06008336 RID: 33590 RVA: 0x003AC5B2 File Offset: 0x003AA7B2
		// (set) Token: 0x06008337 RID: 33591 RVA: 0x003AC5BA File Offset: 0x003AA7BA
		public long UpdateSiteSettingsOwnerMillisec
		{
			get
			{
				return this.updateSiteSettingsOwnerMillisec;
			}
			set
			{
				this.updateSiteSettingsOwnerMillisec = value;
			}
		}

		// Token: 0x170026E5 RID: 9957
		// (get) Token: 0x06008338 RID: 33592 RVA: 0x003AC5C3 File Offset: 0x003AA7C3
		// (set) Token: 0x06008339 RID: 33593 RVA: 0x003AC5CB File Offset: 0x003AA7CB
		public long UpdateSiteSettingsSubscriptionMillisec
		{
			get
			{
				return this.updateSiteSettingsSubscriptionMillisec;
			}
			set
			{
				this.updateSiteSettingsSubscriptionMillisec = value;
			}
		}

		// Token: 0x0600833A RID: 33594 RVA: 0x003AC5D4 File Offset: 0x003AA7D4
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.siteId);
			info.AddValue("RootWebTemplate", this.rootWebTemplate);
			info.AddValue("CreationTimeMs", this.creationTimeMs);
			info.AddValue("SqlQueryCount", this.sqlQueryCount);
			info.AddValue("SqlQueryTime", this.sqlQueryTime);
			info.AddValue("SqlConnectionTime", this.sqlConnectionTime);
			info.AddValue("SlowestQueryDatabase", this.slowestQueryDatabase);
			info.AddValue("CpuDuration", this.cpuDuration);
			info.AddValue("CpuCycles", this.cpuCycles);
			info.AddValue("ServiceCallDuration", this.serviceCallDuration);
			info.AddValue("ServiceCallCount", this.serviceCallCount);
			info.AddValue("CreatingSiteMaster", this.creatingSiteMaster);
			info.AddValue("CreateFromSiteMaster", this.createFromSiteMaster);
			info.AddValue("BatchTableCopy", this.batchTableCopy);
			info.AddValue("SiteCopyTimeMs", this.siteCopyTimeMs);
			info.AddValue("SiteCopySqlQueryCount", this.siteCopySqlQueryCount);
			info.AddValue("FeatureActivationTimeMs", this.featureActivationTimeMs);
			info.AddValue("FeatureActivationSqlQueryCount", this.featureActivationSqlQueryCount);
			info.AddValue("RowCopyTimeMs", this.rowCopyTimeMs);
			info.AddValue("SiteDatabaseOnSqlAzure", this.siteDatabaseOnSqlAzure);
			info.AddValue("DatabaseCheckMillisec", this.databaseCheckMillisec);
			info.AddValue("SiteMasterCheckMillisec", this.siteMasterCheckMillisec);
			info.AddValue("ConfigDBCreateSiteMillisec", this.configDBCreateSiteMillisec);
			info.AddValue("SpRequestCreateSiteMillisec", this.spRequestCreateSiteMillisec);
			info.AddValue("QuotaTemplateMillisec", this.quotaTemplateMillisec);
			info.AddValue("NonSiteMasterBasedCreationMillisec", this.nonSiteMasterBasedCreationMillisec);
			info.AddValue("EnsureSiteMasterMillisec", this.ensureSiteMasterMillisec);
			info.AddValue("UpdateSiteSettingsMillisec", this.updateSiteSettingsMillisec);
			info.AddValue("UpdateRootWebPropertiesMillisec", this.updateRootWebPropertiesMillisec);
			info.AddValue("CopyFinalizationMillisec", this.copyFinalizationMillisec);
			info.AddValue("UpdateSiteSettingsUserInfoMillisec", this.updateSiteSettingsUserInfoMillisec);
			info.AddValue("UpdateSiteSettingsOwnerMillisec", this.updateSiteSettingsOwnerMillisec);
			info.AddValue("UpdateSiteSettingsSubscriptionMillisec", this.updateSiteSettingsSubscriptionMillisec);
		}

		// Token: 0x040049A5 RID: 18853
		private Guid siteId = Guid.Empty;

		// Token: 0x040049A6 RID: 18854
		private string rootWebTemplate = string.Empty;

		// Token: 0x040049A7 RID: 18855
		private long creationTimeMs;

		// Token: 0x040049A8 RID: 18856
		private long sqlQueryCount;

		// Token: 0x040049A9 RID: 18857
		private long sqlQueryTime;

		// Token: 0x040049AA RID: 18858
		private long sqlConnectionTime;

		// Token: 0x040049AB RID: 18859
		private string slowestQueryDatabase = string.Empty;

		// Token: 0x040049AC RID: 18860
		private long cpuDuration;

		// Token: 0x040049AD RID: 18861
		private long cpuCycles;

		// Token: 0x040049AE RID: 18862
		private long serviceCallDuration;

		// Token: 0x040049AF RID: 18863
		private long serviceCallCount;

		// Token: 0x040049B0 RID: 18864
		private bool createFromSiteMaster;

		// Token: 0x040049B1 RID: 18865
		private bool batchTableCopy;

		// Token: 0x040049B2 RID: 18866
		private bool creatingSiteMaster;

		// Token: 0x040049B3 RID: 18867
		private long siteCopyTimeMs;

		// Token: 0x040049B4 RID: 18868
		private long rowCopyTimeMs;

		// Token: 0x040049B5 RID: 18869
		private long siteCopySqlQueryCount;

		// Token: 0x040049B6 RID: 18870
		private long featureActivationTimeMs;

		// Token: 0x040049B7 RID: 18871
		private long featureActivationSqlQueryCount;

		// Token: 0x040049B8 RID: 18872
		private bool siteDatabaseOnSqlAzure;

		// Token: 0x040049B9 RID: 18873
		private long databaseCheckMillisec;

		// Token: 0x040049BA RID: 18874
		private long siteMasterCheckMillisec;

		// Token: 0x040049BB RID: 18875
		private long configDBCreateSiteMillisec;

		// Token: 0x040049BC RID: 18876
		private long spRequestCreateSiteMillisec;

		// Token: 0x040049BD RID: 18877
		private long quotaTemplateMillisec;

		// Token: 0x040049BE RID: 18878
		private long nonSiteMasterBasedCreationMillisec;

		// Token: 0x040049BF RID: 18879
		private long ensureSiteMasterMillisec;

		// Token: 0x040049C0 RID: 18880
		private long updateSiteSettingsMillisec;

		// Token: 0x040049C1 RID: 18881
		private long updateRootWebPropertiesMillisec;

		// Token: 0x040049C2 RID: 18882
		private long copyFinalizationMillisec;

		// Token: 0x040049C3 RID: 18883
		private long updateSiteSettingsUserInfoMillisec;

		// Token: 0x040049C4 RID: 18884
		private long updateSiteSettingsOwnerMillisec;

		// Token: 0x040049C5 RID: 18885
		private long updateSiteSettingsSubscriptionMillisec;
	}
}
