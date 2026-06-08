using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E5 RID: 2533
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSiteInfo
	{
		// Token: 0x060069AA RID: 27050 RVA: 0x0032001E File Offset: 0x0031E21E
		internal SPSiteInfo()
		{
			this.StorageMetrics = new SPStorageMetrics();
		}

		// Token: 0x17001DE6 RID: 7654
		// (get) Token: 0x060069AB RID: 27051 RVA: 0x00320031 File Offset: 0x0031E231
		// (set) Token: 0x060069AC RID: 27052 RVA: 0x00320039 File Offset: 0x0031E239
		public Guid WebApplicationId { get; internal set; }

		// Token: 0x17001DE7 RID: 7655
		// (get) Token: 0x060069AD RID: 27053 RVA: 0x00320042 File Offset: 0x0031E242
		// (set) Token: 0x060069AE RID: 27054 RVA: 0x0032004A File Offset: 0x0031E24A
		public Guid DatabaseId { get; internal set; }

		// Token: 0x17001DE8 RID: 7656
		// (get) Token: 0x060069AF RID: 27055 RVA: 0x00320053 File Offset: 0x0031E253
		// (set) Token: 0x060069B0 RID: 27056 RVA: 0x0032005B File Offset: 0x0031E25B
		public Guid SiteSubscriptionId { get; internal set; }

		// Token: 0x17001DE9 RID: 7657
		// (get) Token: 0x060069B1 RID: 27057 RVA: 0x00320064 File Offset: 0x0031E264
		// (set) Token: 0x060069B2 RID: 27058 RVA: 0x0032006C File Offset: 0x0031E26C
		public Guid SiteId { get; internal set; }

		// Token: 0x17001DEA RID: 7658
		// (get) Token: 0x060069B3 RID: 27059 RVA: 0x00320075 File Offset: 0x0031E275
		// (set) Token: 0x060069B4 RID: 27060 RVA: 0x0032007D File Offset: 0x0031E27D
		public string Path { get; internal set; }

		// Token: 0x17001DEB RID: 7659
		// (get) Token: 0x060069B5 RID: 27061 RVA: 0x00320086 File Offset: 0x0031E286
		// (set) Token: 0x060069B6 RID: 27062 RVA: 0x0032008E File Offset: 0x0031E28E
		public long DiskQuota { get; internal set; }

		// Token: 0x17001DEC RID: 7660
		// (get) Token: 0x060069B7 RID: 27063 RVA: 0x00320097 File Offset: 0x0031E297
		// (set) Token: 0x060069B8 RID: 27064 RVA: 0x0032009F File Offset: 0x0031E29F
		public long DiskUsed { get; internal set; }

		// Token: 0x17001DED RID: 7661
		// (get) Token: 0x060069B9 RID: 27065 RVA: 0x003200A8 File Offset: 0x0031E2A8
		// (set) Token: 0x060069BA RID: 27066 RVA: 0x003200B0 File Offset: 0x0031E2B0
		public long DiskWarning { get; internal set; }

		// Token: 0x17001DEE RID: 7662
		// (get) Token: 0x060069BB RID: 27067 RVA: 0x003200B9 File Offset: 0x0031E2B9
		// (set) Token: 0x060069BC RID: 27068 RVA: 0x003200C1 File Offset: 0x0031E2C1
		public int TemplateId { get; internal set; }

		// Token: 0x17001DEF RID: 7663
		// (get) Token: 0x060069BD RID: 27069 RVA: 0x003200CA File Offset: 0x0031E2CA
		// (set) Token: 0x060069BE RID: 27070 RVA: 0x003200D2 File Offset: 0x0031E2D2
		public DateTime TimeCreated { get; internal set; }

		// Token: 0x17001DF0 RID: 7664
		// (get) Token: 0x060069BF RID: 27071 RVA: 0x003200DB File Offset: 0x0031E2DB
		// (set) Token: 0x060069C0 RID: 27072 RVA: 0x003200E3 File Offset: 0x0031E2E3
		public DateTime TimeDeleted { get; internal set; }

		// Token: 0x17001DF1 RID: 7665
		// (get) Token: 0x060069C1 RID: 27073 RVA: 0x003200EC File Offset: 0x0031E2EC
		// (set) Token: 0x060069C2 RID: 27074 RVA: 0x003200F4 File Offset: 0x0031E2F4
		public DateTime LastContentChange { get; internal set; }

		// Token: 0x17001DF2 RID: 7666
		// (get) Token: 0x060069C3 RID: 27075 RVA: 0x003200FD File Offset: 0x0031E2FD
		// (set) Token: 0x060069C4 RID: 27076 RVA: 0x00320105 File Offset: 0x0031E305
		public string PlatformVersion { get; internal set; }

		// Token: 0x17001DF3 RID: 7667
		// (get) Token: 0x060069C5 RID: 27077 RVA: 0x0032010E File Offset: 0x0031E30E
		// (set) Token: 0x060069C6 RID: 27078 RVA: 0x00320116 File Offset: 0x0031E316
		internal uint SiteFlags { get; set; }

		// Token: 0x17001DF4 RID: 7668
		// (get) Token: 0x060069C7 RID: 27079 RVA: 0x0032011F File Offset: 0x0031E31F
		// (set) Token: 0x060069C8 RID: 27080 RVA: 0x00320127 File Offset: 0x0031E327
		internal SPSite.SiteFlags2Field SiteFlags2 { get; set; }

		// Token: 0x17001DF5 RID: 7669
		// (get) Token: 0x060069C9 RID: 27081 RVA: 0x00320130 File Offset: 0x0031E330
		// (set) Token: 0x060069CA RID: 27082 RVA: 0x00320138 File Offset: 0x0031E338
		public string SiteOwnerLogin { get; internal set; }

		// Token: 0x17001DF6 RID: 7670
		// (get) Token: 0x060069CB RID: 27083 RVA: 0x00320141 File Offset: 0x0031E341
		// (set) Token: 0x060069CC RID: 27084 RVA: 0x00320149 File Offset: 0x0031E349
		public string SiteOwnerSystemUserKey { get; internal set; }

		// Token: 0x17001DF7 RID: 7671
		// (get) Token: 0x060069CD RID: 27085 RVA: 0x00320152 File Offset: 0x0031E352
		// (set) Token: 0x060069CE RID: 27086 RVA: 0x0032015A File Offset: 0x0031E35A
		public int AuditFlags { get; internal set; }

		// Token: 0x17001DF8 RID: 7672
		// (get) Token: 0x060069CF RID: 27087 RVA: 0x00320163 File Offset: 0x0031E363
		// (set) Token: 0x060069D0 RID: 27088 RVA: 0x0032016B File Offset: 0x0031E36B
		public bool TrimAuditLog { get; internal set; }

		// Token: 0x17001DF9 RID: 7673
		// (get) Token: 0x060069D1 RID: 27089 RVA: 0x00320174 File Offset: 0x0031E374
		// (set) Token: 0x060069D2 RID: 27090 RVA: 0x0032017C File Offset: 0x0031E37C
		public string SiteSecondaryOwnerLogin { get; internal set; }

		// Token: 0x17001DFA RID: 7674
		// (get) Token: 0x060069D3 RID: 27091 RVA: 0x00320185 File Offset: 0x0031E385
		// (set) Token: 0x060069D4 RID: 27092 RVA: 0x0032018D File Offset: 0x0031E38D
		public string SiteOwnerName { get; internal set; }

		// Token: 0x17001DFB RID: 7675
		// (get) Token: 0x060069D5 RID: 27093 RVA: 0x00320196 File Offset: 0x0031E396
		// (set) Token: 0x060069D6 RID: 27094 RVA: 0x0032019E File Offset: 0x0031E39E
		public string SiteSecondaryOwnerName { get; internal set; }

		// Token: 0x17001DFC RID: 7676
		// (get) Token: 0x060069D7 RID: 27095 RVA: 0x003201A7 File Offset: 0x0031E3A7
		// (set) Token: 0x060069D8 RID: 27096 RVA: 0x003201AF File Offset: 0x0031E3AF
		public CultureInfo Locale { get; internal set; }

		// Token: 0x17001DFD RID: 7677
		// (get) Token: 0x060069D9 RID: 27097 RVA: 0x003201B8 File Offset: 0x0031E3B8
		// (set) Token: 0x060069DA RID: 27098 RVA: 0x003201C0 File Offset: 0x0031E3C0
		public SPTimeZone TimeZone { get; internal set; }

		// Token: 0x17001DFE RID: 7678
		// (get) Token: 0x060069DB RID: 27099 RVA: 0x003201C9 File Offset: 0x0031E3C9
		// (set) Token: 0x060069DC RID: 27100 RVA: 0x003201D1 File Offset: 0x0031E3D1
		public double CurrentResourceUsage { get; internal set; }

		// Token: 0x17001DFF RID: 7679
		// (get) Token: 0x060069DD RID: 27101 RVA: 0x003201DA File Offset: 0x0031E3DA
		// (set) Token: 0x060069DE RID: 27102 RVA: 0x003201E2 File Offset: 0x0031E3E2
		public double UserCodeMaximumLevel { get; internal set; }

		// Token: 0x17001E00 RID: 7680
		// (get) Token: 0x060069DF RID: 27103 RVA: 0x003201EB File Offset: 0x0031E3EB
		// (set) Token: 0x060069E0 RID: 27104 RVA: 0x003201F3 File Offset: 0x0031E3F3
		public double UserCodeWarningLevel { get; internal set; }

		// Token: 0x17001E01 RID: 7681
		// (get) Token: 0x060069E1 RID: 27105 RVA: 0x003201FC File Offset: 0x0031E3FC
		// (set) Token: 0x060069E2 RID: 27106 RVA: 0x00320204 File Offset: 0x0031E404
		public string Title { get; internal set; }

		// Token: 0x17001E02 RID: 7682
		// (get) Token: 0x060069E3 RID: 27107 RVA: 0x0032020D File Offset: 0x0031E40D
		// (set) Token: 0x060069E4 RID: 27108 RVA: 0x00320215 File Offset: 0x0031E415
		public SPStorageMetrics StorageMetrics { get; private set; }

		// Token: 0x17001E03 RID: 7683
		// (get) Token: 0x060069E5 RID: 27109 RVA: 0x0032021E File Offset: 0x0031E41E
		// (set) Token: 0x060069E6 RID: 27110 RVA: 0x00320226 File Offset: 0x0031E426
		public string DatabaseName { get; internal set; }

		// Token: 0x17001E04 RID: 7684
		// (get) Token: 0x060069E7 RID: 27111 RVA: 0x0032022F File Offset: 0x0031E42F
		// (set) Token: 0x060069E8 RID: 27112 RVA: 0x00320237 File Offset: 0x0031E437
		internal bool HostHeaderIsSiteName { get; set; }

		// Token: 0x17001E05 RID: 7685
		// (get) Token: 0x060069E9 RID: 27113 RVA: 0x00320240 File Offset: 0x0031E440
		// (set) Token: 0x060069EA RID: 27114 RVA: 0x00320248 File Offset: 0x0031E448
		public uint Language { get; internal set; }

		// Token: 0x17001E06 RID: 7686
		// (get) Token: 0x060069EB RID: 27115 RVA: 0x00320251 File Offset: 0x0031E451
		// (set) Token: 0x060069EC RID: 27116 RVA: 0x00320259 File Offset: 0x0031E459
		public Guid GroupId { get; internal set; }

		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x060069ED RID: 27117 RVA: 0x00320262 File Offset: 0x0031E462
		// (set) Token: 0x060069EE RID: 27118 RVA: 0x0032026A File Offset: 0x0031E46A
		internal short Configuration { get; set; }

		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x060069EF RID: 27119 RVA: 0x00320273 File Offset: 0x0031E473
		// (set) Token: 0x060069F0 RID: 27120 RVA: 0x0032027B File Offset: 0x0031E47B
		internal long DenyPermMask { get; set; }

		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x060069F1 RID: 27121 RVA: 0x00320284 File Offset: 0x0031E484
		// (set) Token: 0x060069F2 RID: 27122 RVA: 0x0032028C File Offset: 0x0031E48C
		internal int LifeCycleFlags { get; set; }

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x060069F3 RID: 27123 RVA: 0x00320295 File Offset: 0x0031E495
		// (set) Token: 0x060069F4 RID: 27124 RVA: 0x0032029D File Offset: 0x0031E49D
		internal string SiteUrls { get; set; }

		// Token: 0x17001E0B RID: 7691
		// (get) Token: 0x060069F5 RID: 27125 RVA: 0x003202A6 File Offset: 0x0031E4A6
		// (set) Token: 0x060069F6 RID: 27126 RVA: 0x003202AE File Offset: 0x0031E4AE
		internal bool IsProjectEnabled { get; set; }

		// Token: 0x17001E0C RID: 7692
		// (get) Token: 0x060069F7 RID: 27127 RVA: 0x003202B7 File Offset: 0x0031E4B7
		// (set) Token: 0x060069F8 RID: 27128 RVA: 0x003202BF File Offset: 0x0031E4BF
		internal string SiteClassification { get; set; }

		// Token: 0x17001E0D RID: 7693
		// (get) Token: 0x060069F9 RID: 27129 RVA: 0x003202C8 File Offset: 0x0031E4C8
		// (set) Token: 0x060069FA RID: 27130 RVA: 0x003202D0 File Offset: 0x0031E4D0
		internal string SiteOwnerEmail { get; set; }

		// Token: 0x17001E0E RID: 7694
		// (get) Token: 0x060069FB RID: 27131 RVA: 0x003202D9 File Offset: 0x0031E4D9
		// (set) Token: 0x060069FC RID: 27132 RVA: 0x003202E1 File Offset: 0x0031E4E1
		internal string SiteSecondaryOwnerEmail { get; set; }

		// Token: 0x17001E0F RID: 7695
		// (get) Token: 0x060069FD RID: 27133 RVA: 0x003202EA File Offset: 0x0031E4EA
		// (set) Token: 0x060069FE RID: 27134 RVA: 0x003202F2 File Offset: 0x0031E4F2
		public Guid HubSiteId { get; set; }
	}
}
