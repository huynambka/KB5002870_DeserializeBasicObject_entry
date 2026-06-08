using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BC6 RID: 3014
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public sealed class SPSiteInfoUsageEntry : SPUsageEntry, ISerializableUsageEntry
	{
		// Token: 0x06007FAA RID: 32682 RVA: 0x0039FA80 File Offset: 0x0039DC80
		internal SPSiteInfoUsageEntry()
		{
		}

		// Token: 0x06007FAB RID: 32683 RVA: 0x0039FA88 File Offset: 0x0039DC88
		internal SPSiteInfoUsageEntry(SPKeyValuePairSerializationInfo info)
			: base(info)
		{
			info.TryGetValue<Guid?>("SiteId", out this.m_SiteId);
			info.TryGetValue<Guid?>("ContentDBId", out this.m_ContentDBId);
			info.TryGetValue<DateTime>("TimeCreated", out this.m_TimeCreated);
			info.TryGetValue<long>("DiskUsed", out this.m_DiskUsed);
			info.TryGetValue<long>("DiskQuota", out this.m_DiskQuota);
			info.TryGetValue<DateTime>("LastContentChange", out this.m_LastContentChange);
			info.TryGetValue<Guid?>("SubscriptionId", out this.m_SubscriptionId);
			info.TryGetValue<bool>("Deleted", out this.m_Deleted);
			info.TryGetValue<string>("PlatformVersion", out this.m_PlatformVersion);
			info.TryGetValue<string>("SiteOwnerUserLogin", out this.m_SiteOwnerUserLogin);
			info.TryGetValue<string>("SiteOwnerSystemUserKey", out this.m_SiteOwnerSystemUserKey);
			info.TryGetValue<int?>("AuditFlags", out this.m_AuditFlags);
			info.TryGetValue<bool>("TrimAuditLog", out this.m_TrimAuditLog);
			info.TryGetValue<string>("SiteSecondaryOwnerLogin", out this.m_SiteSecondaryOwnerLogin);
			info.TryGetValue<bool>("ShareByEmailEnabled", out this.m_ShareByEmailEnabled);
			info.TryGetValue<bool>("ShareByLinkEnabled", out this.m_ShareByLinkEnabled);
			info.TryGetValue<int?>("DocumentCount", out this.m_DocumentCount);
			info.TryGetValue<string>("SiteUrl", out this.m_SiteUrl);
			info.TryGetValue<bool>("IsOneDrive", out this.m_IsOneDrive);
			info.TryGetValue<string>("SiteOwnerName", out this.m_SiteOwnerName);
			info.TryGetValue<string>("SiteSecondaryOwnerName", out this.m_SiteSecondaryOwnerName);
			info.TryGetValue<long>("StorageMetricsTotalSize", out this.m_StorageMetricsTotalSize);
			info.TryGetValue<Guid?>("GroupId", out this.m_GroupId);
			info.TryGetValue<int?>("GridFarmId", out this.m_GridFarmId);
			info.TryGetValue<string>("SiteClassification", out this.m_SiteClassification);
			info.TryGetValue<Guid?>("HubSiteId", out this.m_HubSiteId);
			info.TryGetValue<string>("GeoLocation", out this.m_GeoLocation);
			info.TryGetValue<Guid?>("TenantInstanceId", out this.m_TenantInstanceId);
		}

		// Token: 0x06007FAC RID: 32684 RVA: 0x0039FC94 File Offset: 0x0039DE94
		public SPSiteInfoUsageEntry(object[] value)
			: base(value)
		{
			this.m_SiteId = (Guid?)value[SPUsageEntry.CommonColumnCount];
			this.m_ContentDBId = (Guid?)value[SPUsageEntry.CommonColumnCount + 1];
			this.m_TimeCreated = (DateTime)value[SPUsageEntry.CommonColumnCount + 2];
			this.m_DiskUsed = (long)value[SPUsageEntry.CommonColumnCount + 3];
			this.m_DiskQuota = (long)value[SPUsageEntry.CommonColumnCount + 4];
			this.m_LastContentChange = (DateTime)value[SPUsageEntry.CommonColumnCount + 5];
			this.m_SubscriptionId = new Guid?((Guid)value[SPUsageEntry.CommonColumnCount + 6]);
			this.m_Deleted = (bool)value[SPUsageEntry.CommonColumnCount + 7];
			this.m_PlatformVersion = (string)value[SPUsageEntry.CommonColumnCount + 8];
			this.m_SiteOwnerUserLogin = (string)value[SPUsageEntry.CommonColumnCount + 9];
			this.m_SiteOwnerSystemUserKey = (string)value[SPUsageEntry.CommonColumnCount + 10];
			this.m_AuditFlags = (int?)value[SPUsageEntry.CommonColumnCount + 11];
			this.m_TrimAuditLog = (bool)value[SPUsageEntry.CommonColumnCount + 12];
			this.m_SiteSecondaryOwnerLogin = (string)value[SPUsageEntry.CommonColumnCount + 13];
			this.m_ShareByEmailEnabled = (bool)value[SPUsageEntry.CommonColumnCount + 14];
			this.m_ShareByLinkEnabled = (bool)value[SPUsageEntry.CommonColumnCount + 15];
			this.m_DocumentCount = new int?((int)value[SPUsageEntry.CommonColumnCount + 16]);
			this.m_SiteUrl = (string)value[SPUsageEntry.CommonColumnCount + 17];
			this.m_IsOneDrive = (bool)value[SPUsageEntry.CommonColumnCount + 18];
			this.m_SiteOwnerName = (string)value[SPUsageEntry.CommonColumnCount + 19];
			this.m_SiteSecondaryOwnerName = (string)value[SPUsageEntry.CommonColumnCount + 20];
			this.m_StorageMetricsTotalSize = (long)value[SPUsageEntry.CommonColumnCount + 21];
			this.m_GroupId = (Guid?)value[SPUsageEntry.CommonColumnCount + 22];
			this.m_GridFarmId = (int?)value[SPUsageEntry.CommonColumnCount + 23];
			this.m_SiteClassification = (string)value[SPUsageEntry.CommonColumnCount + 24];
			this.m_HubSiteId = (Guid?)value[SPUsageEntry.CommonColumnCount + 25];
			this.m_GeoLocation = (string)value[SPUsageEntry.CommonColumnCount + 26];
			this.m_TenantInstanceId = (Guid?)value[SPUsageEntry.CommonColumnCount + 27];
		}

		// Token: 0x1700254A RID: 9546
		// (get) Token: 0x06007FAD RID: 32685 RVA: 0x0039FEF3 File Offset: 0x0039E0F3
		public override Type ParentType
		{
			get
			{
				return typeof(SPSiteInfoUsageDefinition);
			}
		}

		// Token: 0x1700254B RID: 9547
		// (get) Token: 0x06007FAE RID: 32686 RVA: 0x0039FEFF File Offset: 0x0039E0FF
		// (set) Token: 0x06007FAF RID: 32687 RVA: 0x0039FF07 File Offset: 0x0039E107
		public Guid? SiteId
		{
			get
			{
				return this.m_SiteId;
			}
			set
			{
				this.m_SiteId = value;
			}
		}

		// Token: 0x1700254C RID: 9548
		// (get) Token: 0x06007FB0 RID: 32688 RVA: 0x0039FF10 File Offset: 0x0039E110
		// (set) Token: 0x06007FB1 RID: 32689 RVA: 0x0039FF18 File Offset: 0x0039E118
		public Guid? ContentDBId
		{
			get
			{
				return this.m_ContentDBId;
			}
			set
			{
				this.m_ContentDBId = value;
			}
		}

		// Token: 0x1700254D RID: 9549
		// (get) Token: 0x06007FB2 RID: 32690 RVA: 0x0039FF21 File Offset: 0x0039E121
		// (set) Token: 0x06007FB3 RID: 32691 RVA: 0x0039FF29 File Offset: 0x0039E129
		public DateTime TimeCreated
		{
			get
			{
				return this.m_TimeCreated;
			}
			set
			{
				this.m_TimeCreated = value;
			}
		}

		// Token: 0x1700254E RID: 9550
		// (get) Token: 0x06007FB4 RID: 32692 RVA: 0x0039FF32 File Offset: 0x0039E132
		// (set) Token: 0x06007FB5 RID: 32693 RVA: 0x0039FF3A File Offset: 0x0039E13A
		public long DiskUsed
		{
			get
			{
				return this.m_DiskUsed;
			}
			set
			{
				this.m_DiskUsed = value;
			}
		}

		// Token: 0x1700254F RID: 9551
		// (get) Token: 0x06007FB6 RID: 32694 RVA: 0x0039FF43 File Offset: 0x0039E143
		// (set) Token: 0x06007FB7 RID: 32695 RVA: 0x0039FF4B File Offset: 0x0039E14B
		public long DiskQuota
		{
			get
			{
				return this.m_DiskQuota;
			}
			set
			{
				this.m_DiskQuota = value;
			}
		}

		// Token: 0x17002550 RID: 9552
		// (get) Token: 0x06007FB8 RID: 32696 RVA: 0x0039FF54 File Offset: 0x0039E154
		// (set) Token: 0x06007FB9 RID: 32697 RVA: 0x0039FF5C File Offset: 0x0039E15C
		public DateTime LastContentChange
		{
			get
			{
				return this.m_LastContentChange;
			}
			set
			{
				this.m_LastContentChange = value;
			}
		}

		// Token: 0x17002551 RID: 9553
		// (get) Token: 0x06007FBA RID: 32698 RVA: 0x0039FF65 File Offset: 0x0039E165
		// (set) Token: 0x06007FBB RID: 32699 RVA: 0x0039FF6D File Offset: 0x0039E16D
		public Guid? SubscriptionId
		{
			get
			{
				return this.m_SubscriptionId;
			}
			set
			{
				this.m_SubscriptionId = value;
			}
		}

		// Token: 0x17002552 RID: 9554
		// (get) Token: 0x06007FBC RID: 32700 RVA: 0x0039FF76 File Offset: 0x0039E176
		// (set) Token: 0x06007FBD RID: 32701 RVA: 0x0039FF7E File Offset: 0x0039E17E
		public bool Deleted
		{
			get
			{
				return this.m_Deleted;
			}
			set
			{
				this.m_Deleted = value;
			}
		}

		// Token: 0x17002553 RID: 9555
		// (get) Token: 0x06007FBE RID: 32702 RVA: 0x0039FF87 File Offset: 0x0039E187
		// (set) Token: 0x06007FBF RID: 32703 RVA: 0x0039FF8F File Offset: 0x0039E18F
		public string PlatformVersion
		{
			get
			{
				return this.m_PlatformVersion;
			}
			set
			{
				this.m_PlatformVersion = value;
			}
		}

		// Token: 0x17002554 RID: 9556
		// (get) Token: 0x06007FC0 RID: 32704 RVA: 0x0039FF98 File Offset: 0x0039E198
		// (set) Token: 0x06007FC1 RID: 32705 RVA: 0x0039FFA0 File Offset: 0x0039E1A0
		public string SiteOwnerUserLogin
		{
			get
			{
				return this.m_SiteOwnerUserLogin;
			}
			set
			{
				this.m_SiteOwnerUserLogin = value;
			}
		}

		// Token: 0x17002555 RID: 9557
		// (get) Token: 0x06007FC2 RID: 32706 RVA: 0x0039FFA9 File Offset: 0x0039E1A9
		// (set) Token: 0x06007FC3 RID: 32707 RVA: 0x0039FFB1 File Offset: 0x0039E1B1
		public string SiteOwnerSystemUserKey
		{
			get
			{
				return this.m_SiteOwnerSystemUserKey;
			}
			set
			{
				this.m_SiteOwnerSystemUserKey = value;
			}
		}

		// Token: 0x17002556 RID: 9558
		// (get) Token: 0x06007FC4 RID: 32708 RVA: 0x0039FFBA File Offset: 0x0039E1BA
		// (set) Token: 0x06007FC5 RID: 32709 RVA: 0x0039FFC2 File Offset: 0x0039E1C2
		public int? AuditFlags
		{
			get
			{
				return this.m_AuditFlags;
			}
			set
			{
				this.m_AuditFlags = value;
			}
		}

		// Token: 0x17002557 RID: 9559
		// (get) Token: 0x06007FC6 RID: 32710 RVA: 0x0039FFCB File Offset: 0x0039E1CB
		// (set) Token: 0x06007FC7 RID: 32711 RVA: 0x0039FFD3 File Offset: 0x0039E1D3
		public bool TrimAuditLog
		{
			get
			{
				return this.m_TrimAuditLog;
			}
			set
			{
				this.m_TrimAuditLog = value;
			}
		}

		// Token: 0x17002558 RID: 9560
		// (get) Token: 0x06007FC8 RID: 32712 RVA: 0x0039FFDC File Offset: 0x0039E1DC
		// (set) Token: 0x06007FC9 RID: 32713 RVA: 0x0039FFE4 File Offset: 0x0039E1E4
		public string SiteSecondaryOwnerLogin
		{
			get
			{
				return this.m_SiteSecondaryOwnerLogin;
			}
			set
			{
				this.m_SiteSecondaryOwnerLogin = value;
			}
		}

		// Token: 0x17002559 RID: 9561
		// (get) Token: 0x06007FCA RID: 32714 RVA: 0x0039FFED File Offset: 0x0039E1ED
		// (set) Token: 0x06007FCB RID: 32715 RVA: 0x0039FFF5 File Offset: 0x0039E1F5
		public bool ShareByEmailEnabled
		{
			get
			{
				return this.m_ShareByEmailEnabled;
			}
			set
			{
				this.m_ShareByEmailEnabled = value;
			}
		}

		// Token: 0x1700255A RID: 9562
		// (get) Token: 0x06007FCC RID: 32716 RVA: 0x0039FFFE File Offset: 0x0039E1FE
		// (set) Token: 0x06007FCD RID: 32717 RVA: 0x003A0006 File Offset: 0x0039E206
		public bool ShareByLinkEnabled
		{
			get
			{
				return this.m_ShareByLinkEnabled;
			}
			set
			{
				this.m_ShareByLinkEnabled = value;
			}
		}

		// Token: 0x1700255B RID: 9563
		// (get) Token: 0x06007FCE RID: 32718 RVA: 0x003A000F File Offset: 0x0039E20F
		// (set) Token: 0x06007FCF RID: 32719 RVA: 0x003A0017 File Offset: 0x0039E217
		public int? DocumentCount
		{
			get
			{
				return this.m_DocumentCount;
			}
			set
			{
				this.m_DocumentCount = value;
			}
		}

		// Token: 0x1700255C RID: 9564
		// (get) Token: 0x06007FD0 RID: 32720 RVA: 0x003A0020 File Offset: 0x0039E220
		// (set) Token: 0x06007FD1 RID: 32721 RVA: 0x003A0028 File Offset: 0x0039E228
		public string SiteUrl
		{
			get
			{
				return this.m_SiteUrl;
			}
			set
			{
				this.m_SiteUrl = value;
			}
		}

		// Token: 0x1700255D RID: 9565
		// (get) Token: 0x06007FD2 RID: 32722 RVA: 0x003A0031 File Offset: 0x0039E231
		// (set) Token: 0x06007FD3 RID: 32723 RVA: 0x003A0039 File Offset: 0x0039E239
		public bool IsOneDrive
		{
			get
			{
				return this.m_IsOneDrive;
			}
			set
			{
				this.m_IsOneDrive = value;
			}
		}

		// Token: 0x1700255E RID: 9566
		// (get) Token: 0x06007FD4 RID: 32724 RVA: 0x003A0042 File Offset: 0x0039E242
		// (set) Token: 0x06007FD5 RID: 32725 RVA: 0x003A004A File Offset: 0x0039E24A
		public string SiteOwnerName
		{
			get
			{
				return this.m_SiteOwnerName;
			}
			set
			{
				this.m_SiteOwnerName = value;
			}
		}

		// Token: 0x1700255F RID: 9567
		// (get) Token: 0x06007FD6 RID: 32726 RVA: 0x003A0053 File Offset: 0x0039E253
		// (set) Token: 0x06007FD7 RID: 32727 RVA: 0x003A005B File Offset: 0x0039E25B
		public string SiteSecondaryOwnerName
		{
			get
			{
				return this.m_SiteSecondaryOwnerName;
			}
			set
			{
				this.m_SiteSecondaryOwnerName = value;
			}
		}

		// Token: 0x17002560 RID: 9568
		// (get) Token: 0x06007FD8 RID: 32728 RVA: 0x003A0064 File Offset: 0x0039E264
		// (set) Token: 0x06007FD9 RID: 32729 RVA: 0x003A006C File Offset: 0x0039E26C
		public long StorageMetricsTotalSize
		{
			get
			{
				return this.m_StorageMetricsTotalSize;
			}
			set
			{
				this.m_StorageMetricsTotalSize = value;
			}
		}

		// Token: 0x17002561 RID: 9569
		// (get) Token: 0x06007FDA RID: 32730 RVA: 0x003A0075 File Offset: 0x0039E275
		// (set) Token: 0x06007FDB RID: 32731 RVA: 0x003A007D File Offset: 0x0039E27D
		public Guid? GroupId
		{
			get
			{
				return this.m_GroupId;
			}
			set
			{
				this.m_GroupId = value;
			}
		}

		// Token: 0x17002562 RID: 9570
		// (get) Token: 0x06007FDC RID: 32732 RVA: 0x003A0086 File Offset: 0x0039E286
		// (set) Token: 0x06007FDD RID: 32733 RVA: 0x003A008E File Offset: 0x0039E28E
		public int? GridFarmId
		{
			get
			{
				return this.m_GridFarmId;
			}
			set
			{
				this.m_GridFarmId = value;
			}
		}

		// Token: 0x17002563 RID: 9571
		// (get) Token: 0x06007FDE RID: 32734 RVA: 0x003A0097 File Offset: 0x0039E297
		// (set) Token: 0x06007FDF RID: 32735 RVA: 0x003A009F File Offset: 0x0039E29F
		public string SiteClassification
		{
			get
			{
				return this.m_SiteClassification;
			}
			set
			{
				this.m_SiteClassification = value;
			}
		}

		// Token: 0x17002564 RID: 9572
		// (get) Token: 0x06007FE0 RID: 32736 RVA: 0x003A00A8 File Offset: 0x0039E2A8
		// (set) Token: 0x06007FE1 RID: 32737 RVA: 0x003A00B0 File Offset: 0x0039E2B0
		public Guid? HubSiteId
		{
			get
			{
				return this.m_HubSiteId;
			}
			set
			{
				this.m_HubSiteId = value;
			}
		}

		// Token: 0x17002565 RID: 9573
		// (get) Token: 0x06007FE2 RID: 32738 RVA: 0x003A00B9 File Offset: 0x0039E2B9
		// (set) Token: 0x06007FE3 RID: 32739 RVA: 0x003A00C1 File Offset: 0x0039E2C1
		public string GeoLocation
		{
			get
			{
				return this.m_GeoLocation;
			}
			set
			{
				this.m_GeoLocation = value;
			}
		}

		// Token: 0x17002566 RID: 9574
		// (get) Token: 0x06007FE4 RID: 32740 RVA: 0x003A00CA File Offset: 0x0039E2CA
		// (set) Token: 0x06007FE5 RID: 32741 RVA: 0x003A00D2 File Offset: 0x0039E2D2
		public Guid? TenantInstanceId
		{
			get
			{
				return this.m_TenantInstanceId;
			}
			set
			{
				this.m_TenantInstanceId = value;
			}
		}

		// Token: 0x06007FE6 RID: 32742 RVA: 0x003A00DC File Offset: 0x0039E2DC
		void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
		{
			info.AddValue("SiteId", this.m_SiteId);
			info.AddValue("ContentDBId", this.m_ContentDBId);
			info.AddValue("TimeCreated", this.m_TimeCreated);
			info.AddValue("DiskUsed", this.m_DiskUsed);
			info.AddValue("DiskQuota", this.m_DiskQuota);
			info.AddValue("LastContentChange", this.m_LastContentChange);
			info.AddValue("SubscriptionId", this.m_SubscriptionId);
			info.AddValue("Deleted", this.m_Deleted);
			info.AddValue("PlatformVersion", this.m_PlatformVersion);
			info.AddValue("SiteOwnerUserLogin", this.m_SiteOwnerUserLogin);
			info.AddValue("SiteOwnerSystemUserKey", this.m_SiteOwnerSystemUserKey);
			info.AddValue("AuditFlags", this.m_AuditFlags);
			info.AddValue("TrimAuditLog", this.m_TrimAuditLog);
			info.AddValue("SiteSecondaryOwnerLogin", this.m_SiteSecondaryOwnerLogin);
			info.AddValue("ShareByEmailEnabled", this.m_ShareByEmailEnabled);
			info.AddValue("ShareByLinkEnabled", this.m_ShareByLinkEnabled);
			info.AddValue("DocumentCount", this.m_DocumentCount);
			info.AddValue("SiteUrl", this.m_SiteUrl);
			info.AddValue("IsOneDrive", this.m_IsOneDrive);
			info.AddValue("SiteOwnerName", this.m_SiteOwnerName);
			info.AddValue("SiteSecondaryOwnerName", this.m_SiteSecondaryOwnerName);
			info.AddValue("StorageMetricsTotalSize", this.m_StorageMetricsTotalSize);
			info.AddValue("GroupId", this.m_GroupId);
			info.AddValue("GridFarmId", this.m_GridFarmId);
			info.AddValue("SiteClassification", this.m_SiteClassification);
			info.AddValue("HubSiteId", this.m_HubSiteId);
			info.AddValue("GeoLocation", this.m_GeoLocation);
			info.AddValue("TenantInstanceId", this.m_TenantInstanceId);
		}

		// Token: 0x0400481C RID: 18460
		private Guid? m_SiteId;

		// Token: 0x0400481D RID: 18461
		private Guid? m_ContentDBId;

		// Token: 0x0400481E RID: 18462
		private DateTime m_TimeCreated;

		// Token: 0x0400481F RID: 18463
		private long m_DiskUsed;

		// Token: 0x04004820 RID: 18464
		private long m_DiskQuota;

		// Token: 0x04004821 RID: 18465
		private DateTime m_LastContentChange;

		// Token: 0x04004822 RID: 18466
		private Guid? m_SubscriptionId;

		// Token: 0x04004823 RID: 18467
		private bool m_Deleted;

		// Token: 0x04004824 RID: 18468
		private string m_PlatformVersion;

		// Token: 0x04004825 RID: 18469
		private string m_SiteOwnerUserLogin;

		// Token: 0x04004826 RID: 18470
		private string m_SiteOwnerSystemUserKey;

		// Token: 0x04004827 RID: 18471
		private int? m_AuditFlags;

		// Token: 0x04004828 RID: 18472
		private bool m_TrimAuditLog;

		// Token: 0x04004829 RID: 18473
		private string m_SiteSecondaryOwnerLogin;

		// Token: 0x0400482A RID: 18474
		private bool m_ShareByEmailEnabled;

		// Token: 0x0400482B RID: 18475
		private bool m_ShareByLinkEnabled;

		// Token: 0x0400482C RID: 18476
		private int? m_DocumentCount;

		// Token: 0x0400482D RID: 18477
		private string m_SiteUrl;

		// Token: 0x0400482E RID: 18478
		private bool m_IsOneDrive;

		// Token: 0x0400482F RID: 18479
		private string m_SiteOwnerName;

		// Token: 0x04004830 RID: 18480
		private string m_SiteSecondaryOwnerName;

		// Token: 0x04004831 RID: 18481
		private long m_StorageMetricsTotalSize;

		// Token: 0x04004832 RID: 18482
		private Guid? m_GroupId;

		// Token: 0x04004833 RID: 18483
		private int? m_GridFarmId;

		// Token: 0x04004834 RID: 18484
		private string m_SiteClassification;

		// Token: 0x04004835 RID: 18485
		private Guid? m_HubSiteId;

		// Token: 0x04004836 RID: 18486
		private string m_GeoLocation;

		// Token: 0x04004837 RID: 18487
		private Guid? m_TenantInstanceId;
	}
}
