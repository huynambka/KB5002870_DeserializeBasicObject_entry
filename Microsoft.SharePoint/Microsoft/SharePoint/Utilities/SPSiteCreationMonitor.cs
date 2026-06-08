using System;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020FC RID: 8444
	internal sealed class SPSiteCreationMonitor : ISPScopedPerformanceMonitor, IDisposable, ISPPerformanceMonitor
	{
		// Token: 0x1700635C RID: 25436
		// (get) Token: 0x06014B8D RID: 84877 RVA: 0x007FFB77 File Offset: 0x007FDD77
		public string Name
		{
			get
			{
				return "Site Creation Monitor";
			}
		}

		// Token: 0x1700635D RID: 25437
		// (get) Token: 0x06014B8E RID: 84878 RVA: 0x007FFB7E File Offset: 0x007FDD7E
		public object Value
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700635E RID: 25438
		// (get) Token: 0x06014B8F RID: 84879 RVA: 0x007FFB81 File Offset: 0x007FDD81
		public string Description
		{
			get
			{
				return "Record performance data related to site creation";
			}
		}

		// Token: 0x1700635F RID: 25439
		// (get) Token: 0x06014B90 RID: 84880 RVA: 0x007FFB88 File Offset: 0x007FDD88
		public bool ValueIsExcessive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06014B92 RID: 84882 RVA: 0x007FFB93 File Offset: 0x007FDD93
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06014B93 RID: 84883 RVA: 0x007FFB95 File Offset: 0x007FDD95
		public string RenderValueForWeb()
		{
			return "";
		}

		// Token: 0x17006360 RID: 25440
		// (get) Token: 0x06014B94 RID: 84884 RVA: 0x007FFB9C File Offset: 0x007FDD9C
		// (set) Token: 0x06014B95 RID: 84885 RVA: 0x007FFBA4 File Offset: 0x007FDDA4
		public long SiteCopyTimeMs { get; set; }

		// Token: 0x17006361 RID: 25441
		// (get) Token: 0x06014B96 RID: 84886 RVA: 0x007FFBAD File Offset: 0x007FDDAD
		// (set) Token: 0x06014B97 RID: 84887 RVA: 0x007FFBB5 File Offset: 0x007FDDB5
		public long SiteCopySqlQueryCount { get; set; }

		// Token: 0x17006362 RID: 25442
		// (get) Token: 0x06014B98 RID: 84888 RVA: 0x007FFBBE File Offset: 0x007FDDBE
		// (set) Token: 0x06014B99 RID: 84889 RVA: 0x007FFBC6 File Offset: 0x007FDDC6
		public long FeatureActivationTimeMs { get; set; }

		// Token: 0x17006363 RID: 25443
		// (get) Token: 0x06014B9A RID: 84890 RVA: 0x007FFBCF File Offset: 0x007FDDCF
		// (set) Token: 0x06014B9B RID: 84891 RVA: 0x007FFBD7 File Offset: 0x007FDDD7
		public long FeatureActivationSqlQueryCount { get; set; }

		// Token: 0x17006364 RID: 25444
		// (get) Token: 0x06014B9C RID: 84892 RVA: 0x007FFBE0 File Offset: 0x007FDDE0
		// (set) Token: 0x06014B9D RID: 84893 RVA: 0x007FFBE8 File Offset: 0x007FDDE8
		public long RowCopyTimeMs { get; set; }

		// Token: 0x17006365 RID: 25445
		// (get) Token: 0x06014B9E RID: 84894 RVA: 0x007FFBF1 File Offset: 0x007FDDF1
		// (set) Token: 0x06014B9F RID: 84895 RVA: 0x007FFBF9 File Offset: 0x007FDDF9
		public long DatabaseCheckMillisec { get; set; }

		// Token: 0x17006366 RID: 25446
		// (get) Token: 0x06014BA0 RID: 84896 RVA: 0x007FFC02 File Offset: 0x007FDE02
		// (set) Token: 0x06014BA1 RID: 84897 RVA: 0x007FFC0A File Offset: 0x007FDE0A
		public long SiteMasterCheckMillisec { get; set; }

		// Token: 0x17006367 RID: 25447
		// (get) Token: 0x06014BA2 RID: 84898 RVA: 0x007FFC13 File Offset: 0x007FDE13
		// (set) Token: 0x06014BA3 RID: 84899 RVA: 0x007FFC1B File Offset: 0x007FDE1B
		public long ConfigDBCreateSiteMillisec { get; set; }

		// Token: 0x17006368 RID: 25448
		// (get) Token: 0x06014BA4 RID: 84900 RVA: 0x007FFC24 File Offset: 0x007FDE24
		// (set) Token: 0x06014BA5 RID: 84901 RVA: 0x007FFC2C File Offset: 0x007FDE2C
		public long SpRequestCreateSiteMillisec { get; set; }

		// Token: 0x17006369 RID: 25449
		// (get) Token: 0x06014BA6 RID: 84902 RVA: 0x007FFC35 File Offset: 0x007FDE35
		// (set) Token: 0x06014BA7 RID: 84903 RVA: 0x007FFC3D File Offset: 0x007FDE3D
		public long QuotaTemplateMillisec { get; set; }

		// Token: 0x1700636A RID: 25450
		// (get) Token: 0x06014BA8 RID: 84904 RVA: 0x007FFC46 File Offset: 0x007FDE46
		// (set) Token: 0x06014BA9 RID: 84905 RVA: 0x007FFC4E File Offset: 0x007FDE4E
		public long NonSiteMasterBasedCreationMillisec { get; set; }

		// Token: 0x1700636B RID: 25451
		// (get) Token: 0x06014BAA RID: 84906 RVA: 0x007FFC57 File Offset: 0x007FDE57
		// (set) Token: 0x06014BAB RID: 84907 RVA: 0x007FFC5F File Offset: 0x007FDE5F
		public long EnsureSiteMasterMillisec { get; set; }

		// Token: 0x1700636C RID: 25452
		// (get) Token: 0x06014BAC RID: 84908 RVA: 0x007FFC68 File Offset: 0x007FDE68
		// (set) Token: 0x06014BAD RID: 84909 RVA: 0x007FFC70 File Offset: 0x007FDE70
		public long UpdateSiteSettingsMillisec { get; set; }

		// Token: 0x1700636D RID: 25453
		// (get) Token: 0x06014BAE RID: 84910 RVA: 0x007FFC79 File Offset: 0x007FDE79
		// (set) Token: 0x06014BAF RID: 84911 RVA: 0x007FFC81 File Offset: 0x007FDE81
		public long UpdateRootWebPropertiesMillisec { get; set; }

		// Token: 0x1700636E RID: 25454
		// (get) Token: 0x06014BB0 RID: 84912 RVA: 0x007FFC8A File Offset: 0x007FDE8A
		// (set) Token: 0x06014BB1 RID: 84913 RVA: 0x007FFC92 File Offset: 0x007FDE92
		public long CopyFinalizationMillisec { get; set; }

		// Token: 0x1700636F RID: 25455
		// (get) Token: 0x06014BB2 RID: 84914 RVA: 0x007FFC9B File Offset: 0x007FDE9B
		// (set) Token: 0x06014BB3 RID: 84915 RVA: 0x007FFCA3 File Offset: 0x007FDEA3
		public long UpdateSiteSettingsUserInfoMillisec { get; set; }

		// Token: 0x17006370 RID: 25456
		// (get) Token: 0x06014BB4 RID: 84916 RVA: 0x007FFCAC File Offset: 0x007FDEAC
		// (set) Token: 0x06014BB5 RID: 84917 RVA: 0x007FFCB4 File Offset: 0x007FDEB4
		public long UpdateSiteSettingsOwnerMillisec { get; set; }

		// Token: 0x17006371 RID: 25457
		// (get) Token: 0x06014BB6 RID: 84918 RVA: 0x007FFCBD File Offset: 0x007FDEBD
		// (set) Token: 0x06014BB7 RID: 84919 RVA: 0x007FFCC5 File Offset: 0x007FDEC5
		public long UpdateSiteSettingsSubscriptionMillisec { get; set; }

		// Token: 0x17006372 RID: 25458
		// (get) Token: 0x06014BB8 RID: 84920 RVA: 0x007FFCCE File Offset: 0x007FDECE
		// (set) Token: 0x06014BB9 RID: 84921 RVA: 0x007FFCD6 File Offset: 0x007FDED6
		public long SPUnifiedAuditingMillisec { get; set; }
	}
}
