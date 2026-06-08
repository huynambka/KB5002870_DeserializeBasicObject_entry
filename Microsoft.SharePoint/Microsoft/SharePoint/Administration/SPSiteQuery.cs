using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009E9 RID: 2537
	public sealed class SPSiteQuery
	{
		// Token: 0x06006A0F RID: 27151 RVA: 0x003216D6 File Offset: 0x0031F8D6
		public SPSiteQuery(SPWebApplication wa)
		{
			this.Initialize();
			this.WebApplication = wa;
		}

		// Token: 0x06006A10 RID: 27152 RVA: 0x003216F6 File Offset: 0x0031F8F6
		public SPSiteQuery(SPContentDatabase db)
		{
			this.Initialize();
			this.ContentDatabase = db;
		}

		// Token: 0x06006A11 RID: 27153 RVA: 0x00321716 File Offset: 0x0031F916
		private void Initialize()
		{
			this.IsDeleted = new bool?(false);
			this.IsPathFilterExact = false;
			this.ShouldContinueCallback = null;
			this.SiteFlags = (SPSite.BitField)4294967295U;
			this.SiteFlags2 = SPSite.SiteFlags2Field.Invalid;
			this.NotSiteFlags = (SPSite.BitField)4294967295U;
			this.NotSiteFlags2 = SPSite.SiteFlags2Field.Invalid;
		}

		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x06006A12 RID: 27154 RVA: 0x00321750 File Offset: 0x0031F950
		// (set) Token: 0x06006A13 RID: 27155 RVA: 0x00321758 File Offset: 0x0031F958
		public Guid? SiteSubscriptionId { get; set; }

		// Token: 0x17001E13 RID: 7699
		// (get) Token: 0x06006A14 RID: 27156 RVA: 0x00321761 File Offset: 0x0031F961
		// (set) Token: 0x06006A15 RID: 27157 RVA: 0x00321769 File Offset: 0x0031F969
		public string PathFilter { get; set; }

		// Token: 0x17001E14 RID: 7700
		// (get) Token: 0x06006A16 RID: 27158 RVA: 0x00321772 File Offset: 0x0031F972
		// (set) Token: 0x06006A17 RID: 27159 RVA: 0x0032177A File Offset: 0x0031F97A
		internal string ExcludePathFilter { get; set; }

		// Token: 0x17001E15 RID: 7701
		// (get) Token: 0x06006A18 RID: 27160 RVA: 0x00321783 File Offset: 0x0031F983
		// (set) Token: 0x06006A19 RID: 27161 RVA: 0x0032178B File Offset: 0x0031F98B
		public int? TemplateId { get; set; }

		// Token: 0x17001E16 RID: 7702
		// (get) Token: 0x06006A1A RID: 27162 RVA: 0x00321794 File Offset: 0x0031F994
		// (set) Token: 0x06006A1B RID: 27163 RVA: 0x0032179C File Offset: 0x0031F99C
		public Guid DatabaseIdStart { get; set; }

		// Token: 0x17001E17 RID: 7703
		// (get) Token: 0x06006A1C RID: 27164 RVA: 0x003217A5 File Offset: 0x0031F9A5
		// (set) Token: 0x06006A1D RID: 27165 RVA: 0x003217AD File Offset: 0x0031F9AD
		public Guid SiteIdStart { get; set; }

		// Token: 0x17001E18 RID: 7704
		// (get) Token: 0x06006A1E RID: 27166 RVA: 0x003217B6 File Offset: 0x0031F9B6
		// (set) Token: 0x06006A1F RID: 27167 RVA: 0x003217BE File Offset: 0x0031F9BE
		public bool? IsDeleted { get; set; }

		// Token: 0x17001E19 RID: 7705
		// (get) Token: 0x06006A20 RID: 27168 RVA: 0x003217C7 File Offset: 0x0031F9C7
		// (set) Token: 0x06006A21 RID: 27169 RVA: 0x003217CF File Offset: 0x0031F9CF
		public bool IsPathFilterExact { get; set; }

		// Token: 0x17001E1A RID: 7706
		// (get) Token: 0x06006A22 RID: 27170 RVA: 0x003217D8 File Offset: 0x0031F9D8
		// (set) Token: 0x06006A23 RID: 27171 RVA: 0x003217E0 File Offset: 0x0031F9E0
		internal uint PageSize
		{
			get
			{
				return this.m_pageSize;
			}
			set
			{
				this.m_pageSize = ((value == 0U || value > 5000U) ? 5000U : value);
			}
		}

		// Token: 0x17001E1B RID: 7707
		// (get) Token: 0x06006A24 RID: 27172 RVA: 0x003217FB File Offset: 0x0031F9FB
		// (set) Token: 0x06006A25 RID: 27173 RVA: 0x00321803 File Offset: 0x0031FA03
		internal SPSite.BitField SiteFlags { get; set; }

		// Token: 0x17001E1C RID: 7708
		// (get) Token: 0x06006A26 RID: 27174 RVA: 0x0032180C File Offset: 0x0031FA0C
		// (set) Token: 0x06006A27 RID: 27175 RVA: 0x00321814 File Offset: 0x0031FA14
		internal SPSite.SiteFlags2Field SiteFlags2 { get; set; }

		// Token: 0x17001E1D RID: 7709
		// (get) Token: 0x06006A28 RID: 27176 RVA: 0x0032181D File Offset: 0x0031FA1D
		// (set) Token: 0x06006A29 RID: 27177 RVA: 0x00321825 File Offset: 0x0031FA25
		internal SPSite.BitField NotSiteFlags { get; set; }

		// Token: 0x17001E1E RID: 7710
		// (get) Token: 0x06006A2A RID: 27178 RVA: 0x0032182E File Offset: 0x0031FA2E
		// (set) Token: 0x06006A2B RID: 27179 RVA: 0x00321836 File Offset: 0x0031FA36
		internal SPSite.SiteFlags2Field NotSiteFlags2 { get; set; }

		// Token: 0x17001E1F RID: 7711
		// (get) Token: 0x06006A2C RID: 27180 RVA: 0x0032183F File Offset: 0x0031FA3F
		// (set) Token: 0x06006A2D RID: 27181 RVA: 0x00321847 File Offset: 0x0031FA47
		internal int? ProvisionConfigId { get; set; }

		// Token: 0x17001E20 RID: 7712
		// (get) Token: 0x06006A2E RID: 27182 RVA: 0x00321850 File Offset: 0x0031FA50
		// (set) Token: 0x06006A2F RID: 27183 RVA: 0x00321858 File Offset: 0x0031FA58
		private SPSiteQuery.ShouldContinueDelegate ShouldContinueCallback { get; set; }

		// Token: 0x17001E21 RID: 7713
		// (get) Token: 0x06006A30 RID: 27184 RVA: 0x00321861 File Offset: 0x0031FA61
		// (set) Token: 0x06006A31 RID: 27185 RVA: 0x00321869 File Offset: 0x0031FA69
		internal Guid DatabaseIdRestart { get; set; }

		// Token: 0x17001E22 RID: 7714
		// (get) Token: 0x06006A32 RID: 27186 RVA: 0x00321872 File Offset: 0x0031FA72
		// (set) Token: 0x06006A33 RID: 27187 RVA: 0x0032187A File Offset: 0x0031FA7A
		internal Guid SiteIdRestart { get; set; }

		// Token: 0x06006A34 RID: 27188 RVA: 0x00321883 File Offset: 0x0031FA83
		public SPSiteInfoCollection Execute()
		{
			return this.Execute(null);
		}

		// Token: 0x06006A35 RID: 27189 RVA: 0x0032188C File Offset: 0x0031FA8C
		internal SPSiteInfoCollection Execute(SPSiteQuery.ShouldContinueDelegate scDelegate)
		{
			if (this.ContentDatabase == null && string.IsNullOrEmpty(this.PathFilter) && this.SiteSubscriptionId == null && string.IsNullOrEmpty(this.ExcludePathFilter))
			{
				throw new InvalidOperationException(SPResource.GetString("SiteInfoQuery_InvalidQuery", new object[0]));
			}
			if (scDelegate != null)
			{
				this.ShouldContinueCallback = scDelegate;
			}
			return new SPSiteInfoCollection(this);
		}

		// Token: 0x06006A36 RID: 27190 RVA: 0x003218F7 File Offset: 0x0031FAF7
		internal bool ShouldContinue()
		{
			return this.ShouldContinueCallback == null || this.ShouldContinueCallback();
		}

		// Token: 0x17001E23 RID: 7715
		// (get) Token: 0x06006A37 RID: 27191 RVA: 0x0032190E File Offset: 0x0031FB0E
		// (set) Token: 0x06006A38 RID: 27192 RVA: 0x00321916 File Offset: 0x0031FB16
		internal SPWebApplication WebApplication { get; set; }

		// Token: 0x17001E24 RID: 7716
		// (get) Token: 0x06006A39 RID: 27193 RVA: 0x0032191F File Offset: 0x0031FB1F
		// (set) Token: 0x06006A3A RID: 27194 RVA: 0x00321927 File Offset: 0x0031FB27
		internal SPContentDatabase ContentDatabase { get; set; }

		// Token: 0x17001E25 RID: 7717
		// (get) Token: 0x06006A3B RID: 27195 RVA: 0x00321930 File Offset: 0x0031FB30
		// (set) Token: 0x06006A3C RID: 27196 RVA: 0x00321938 File Offset: 0x0031FB38
		internal bool ReadOnlyIntent
		{
			get
			{
				return this.m_readOnlyIntent;
			}
			set
			{
				this.m_readOnlyIntent = value;
			}
		}

		// Token: 0x04003EAB RID: 16043
		private uint m_pageSize = 5000U;

		// Token: 0x04003EAC RID: 16044
		private bool m_readOnlyIntent;

		// Token: 0x020009EA RID: 2538
		// (Invoke) Token: 0x06006A3E RID: 27198
		internal delegate bool ShouldContinueDelegate();
	}
}
