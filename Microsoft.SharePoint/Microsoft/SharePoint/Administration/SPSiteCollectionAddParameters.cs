using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020009D0 RID: 2512
	public sealed class SPSiteCollectionAddParameters
	{
		// Token: 0x17001D82 RID: 7554
		// (get) Token: 0x060067F7 RID: 26615 RVA: 0x0030F077 File Offset: 0x0030D277
		// (set) Token: 0x060067F8 RID: 26616 RVA: 0x0030F07F File Offset: 0x0030D27F
		public SPSiteSubscription SiteSubscription { get; set; }

		// Token: 0x17001D83 RID: 7555
		// (get) Token: 0x060067F9 RID: 26617 RVA: 0x0030F088 File Offset: 0x0030D288
		// (set) Token: 0x060067FA RID: 26618 RVA: 0x0030F090 File Offset: 0x0030D290
		public string SiteUrl { get; set; }

		// Token: 0x17001D84 RID: 7556
		// (get) Token: 0x060067FB RID: 26619 RVA: 0x0030F099 File Offset: 0x0030D299
		// (set) Token: 0x060067FC RID: 26620 RVA: 0x0030F0A1 File Offset: 0x0030D2A1
		public string Title { get; set; }

		// Token: 0x17001D85 RID: 7557
		// (get) Token: 0x060067FD RID: 26621 RVA: 0x0030F0AA File Offset: 0x0030D2AA
		// (set) Token: 0x060067FE RID: 26622 RVA: 0x0030F0B2 File Offset: 0x0030D2B2
		public string Description { get; set; }

		// Token: 0x17001D86 RID: 7558
		// (get) Token: 0x060067FF RID: 26623 RVA: 0x0030F0BB File Offset: 0x0030D2BB
		// (set) Token: 0x06006800 RID: 26624 RVA: 0x0030F0C3 File Offset: 0x0030D2C3
		public uint LCID { get; set; }

		// Token: 0x17001D87 RID: 7559
		// (get) Token: 0x06006801 RID: 26625 RVA: 0x0030F0CC File Offset: 0x0030D2CC
		// (set) Token: 0x06006802 RID: 26626 RVA: 0x0030F0D4 File Offset: 0x0030D2D4
		public int TimeZoneId
		{
			get
			{
				return this._timeZoneId;
			}
			set
			{
				this._timeZoneId = value;
			}
		}

		// Token: 0x17001D88 RID: 7560
		// (get) Token: 0x06006803 RID: 26627 RVA: 0x0030F0DD File Offset: 0x0030D2DD
		// (set) Token: 0x06006804 RID: 26628 RVA: 0x0030F0E5 File Offset: 0x0030D2E5
		public int CompatibilityLevel { get; set; }

		// Token: 0x17001D89 RID: 7561
		// (get) Token: 0x06006805 RID: 26629 RVA: 0x0030F0EE File Offset: 0x0030D2EE
		// (set) Token: 0x06006806 RID: 26630 RVA: 0x0030F0F6 File Offset: 0x0030D2F6
		public string WebTemplate { get; set; }

		// Token: 0x17001D8A RID: 7562
		// (get) Token: 0x06006807 RID: 26631 RVA: 0x0030F0FF File Offset: 0x0030D2FF
		// (set) Token: 0x06006808 RID: 26632 RVA: 0x0030F107 File Offset: 0x0030D307
		public string OwnerLogin { get; set; }

		// Token: 0x17001D8B RID: 7563
		// (get) Token: 0x06006809 RID: 26633 RVA: 0x0030F110 File Offset: 0x0030D310
		// (set) Token: 0x0600680A RID: 26634 RVA: 0x0030F118 File Offset: 0x0030D318
		public string OwnerName { get; set; }

		// Token: 0x17001D8C RID: 7564
		// (get) Token: 0x0600680B RID: 26635 RVA: 0x0030F121 File Offset: 0x0030D321
		// (set) Token: 0x0600680C RID: 26636 RVA: 0x0030F129 File Offset: 0x0030D329
		public string OwnerEmail { get; set; }

		// Token: 0x17001D8D RID: 7565
		// (get) Token: 0x0600680D RID: 26637 RVA: 0x0030F132 File Offset: 0x0030D332
		// (set) Token: 0x0600680E RID: 26638 RVA: 0x0030F13A File Offset: 0x0030D33A
		public string SecondaryContactLogin { get; set; }

		// Token: 0x17001D8E RID: 7566
		// (get) Token: 0x0600680F RID: 26639 RVA: 0x0030F143 File Offset: 0x0030D343
		// (set) Token: 0x06006810 RID: 26640 RVA: 0x0030F14B File Offset: 0x0030D34B
		public string SecondaryContactName { get; set; }

		// Token: 0x17001D8F RID: 7567
		// (get) Token: 0x06006811 RID: 26641 RVA: 0x0030F154 File Offset: 0x0030D354
		// (set) Token: 0x06006812 RID: 26642 RVA: 0x0030F15C File Offset: 0x0030D35C
		public string SecondaryContactEmail { get; set; }

		// Token: 0x17001D90 RID: 7568
		// (get) Token: 0x06006813 RID: 26643 RVA: 0x0030F165 File Offset: 0x0030D365
		// (set) Token: 0x06006814 RID: 26644 RVA: 0x0030F16D File Offset: 0x0030D36D
		public string DatabaseServer { get; set; }

		// Token: 0x17001D91 RID: 7569
		// (get) Token: 0x06006815 RID: 26645 RVA: 0x0030F176 File Offset: 0x0030D376
		// (set) Token: 0x06006816 RID: 26646 RVA: 0x0030F17E File Offset: 0x0030D37E
		public string DatabaseName { get; set; }

		// Token: 0x17001D92 RID: 7570
		// (get) Token: 0x06006817 RID: 26647 RVA: 0x0030F187 File Offset: 0x0030D387
		// (set) Token: 0x06006818 RID: 26648 RVA: 0x0030F18F File Offset: 0x0030D38F
		public string UserName { get; set; }

		// Token: 0x17001D93 RID: 7571
		// (get) Token: 0x06006819 RID: 26649 RVA: 0x0030F198 File Offset: 0x0030D398
		// (set) Token: 0x0600681A RID: 26650 RVA: 0x0030F1A0 File Offset: 0x0030D3A0
		public string Password { get; set; }

		// Token: 0x17001D94 RID: 7572
		// (get) Token: 0x0600681B RID: 26651 RVA: 0x0030F1A9 File Offset: 0x0030D3A9
		// (set) Token: 0x0600681C RID: 26652 RVA: 0x0030F1B1 File Offset: 0x0030D3B1
		public string QuotaTemplate { get; set; }

		// Token: 0x17001D95 RID: 7573
		// (get) Token: 0x0600681D RID: 26653 RVA: 0x0030F1BA File Offset: 0x0030D3BA
		// (set) Token: 0x0600681E RID: 26654 RVA: 0x0030F1C2 File Offset: 0x0030D3C2
		public bool UseHostHeaderAsSiteName { get; set; }

		// Token: 0x17001D96 RID: 7574
		// (get) Token: 0x0600681F RID: 26655 RVA: 0x0030F1CB File Offset: 0x0030D3CB
		// (set) Token: 0x06006820 RID: 26656 RVA: 0x0030F1D3 File Offset: 0x0030D3D3
		public bool CreateFromSiteMaster { get; set; }

		// Token: 0x17001D97 RID: 7575
		// (get) Token: 0x06006821 RID: 26657 RVA: 0x0030F1DC File Offset: 0x0030D3DC
		// (set) Token: 0x06006822 RID: 26658 RVA: 0x0030F1E4 File Offset: 0x0030D3E4
		public SPContentDatabase ContentDatabase { get; set; }

		// Token: 0x17001D98 RID: 7576
		// (get) Token: 0x06006823 RID: 26659 RVA: 0x0030F1ED File Offset: 0x0030D3ED
		// (set) Token: 0x06006824 RID: 26660 RVA: 0x0030F1F5 File Offset: 0x0030D3F5
		public string DenyPermMaskGroupId { get; set; }

		// Token: 0x17001D99 RID: 7577
		// (get) Token: 0x06006825 RID: 26661 RVA: 0x0030F1FE File Offset: 0x0030D3FE
		// (set) Token: 0x06006826 RID: 26662 RVA: 0x0030F206 File Offset: 0x0030D406
		public bool ShareByEmailEnabled { get; set; }

		// Token: 0x17001D9A RID: 7578
		// (get) Token: 0x06006827 RID: 26663 RVA: 0x0030F20F File Offset: 0x0030D40F
		// (set) Token: 0x06006828 RID: 26664 RVA: 0x0030F217 File Offset: 0x0030D417
		public Guid DesignPackageId { get; set; }

		// Token: 0x17001D9B RID: 7579
		// (get) Token: 0x06006829 RID: 26665 RVA: 0x0030F220 File Offset: 0x0030D420
		// (set) Token: 0x0600682A RID: 26666 RVA: 0x0030F228 File Offset: 0x0030D428
		public Guid HubSiteId { get; set; }

		// Token: 0x17001D9C RID: 7580
		// (get) Token: 0x0600682B RID: 26667 RVA: 0x0030F231 File Offset: 0x0030D431
		// (set) Token: 0x0600682C RID: 26668 RVA: 0x0030F239 File Offset: 0x0030D439
		public Guid WebTemplateExtensionId { get; set; }

		// Token: 0x17001D9D RID: 7581
		// (get) Token: 0x0600682D RID: 26669 RVA: 0x0030F242 File Offset: 0x0030D442
		// (set) Token: 0x0600682E RID: 26670 RVA: 0x0030F24A File Offset: 0x0030D44A
		internal string SSCRootWebUrl { get; set; }

		// Token: 0x17001D9E RID: 7582
		// (get) Token: 0x0600682F RID: 26671 RVA: 0x0030F253 File Offset: 0x0030D453
		// (set) Token: 0x06006830 RID: 26672 RVA: 0x0030F25B File Offset: 0x0030D45B
		internal bool OverrideCompatibilityRestriction { get; set; }

		// Token: 0x17001D9F RID: 7583
		// (get) Token: 0x06006831 RID: 26673 RVA: 0x0030F264 File Offset: 0x0030D464
		// (set) Token: 0x06006832 RID: 26674 RVA: 0x0030F26C File Offset: 0x0030D46C
		internal bool CreatingSiteMaster { get; set; }

		// Token: 0x17001DA0 RID: 7584
		// (get) Token: 0x06006833 RID: 26675 RVA: 0x0030F275 File Offset: 0x0030D475
		// (set) Token: 0x06006834 RID: 26676 RVA: 0x0030F27D File Offset: 0x0030D47D
		internal bool EffectiveCreateFromSiteMaster { get; set; }

		// Token: 0x17001DA1 RID: 7585
		// (get) Token: 0x06006835 RID: 26677 RVA: 0x0030F286 File Offset: 0x0030D486
		// (set) Token: 0x06006836 RID: 26678 RVA: 0x0030F28E File Offset: 0x0030D48E
		internal bool SiteDatabaseOnSqlAzure { get; set; }

		// Token: 0x17001DA2 RID: 7586
		// (get) Token: 0x06006837 RID: 26679 RVA: 0x0030F297 File Offset: 0x0030D497
		// (set) Token: 0x06006838 RID: 26680 RVA: 0x0030F29F File Offset: 0x0030D49F
		public bool BatchTableCopy { get; set; }

		// Token: 0x17001DA3 RID: 7587
		// (get) Token: 0x06006839 RID: 26681 RVA: 0x0030F2A8 File Offset: 0x0030D4A8
		// (set) Token: 0x0600683A RID: 26682 RVA: 0x0030F2B0 File Offset: 0x0030D4B0
		public int AsyncFeatureActivationDelaySeconds
		{
			get
			{
				return this._asyncFeatureActivationDelaySeconds;
			}
			set
			{
				this._asyncFeatureActivationDelaySeconds = value;
			}
		}

		// Token: 0x17001DA4 RID: 7588
		// (get) Token: 0x0600683B RID: 26683 RVA: 0x0030F2B9 File Offset: 0x0030D4B9
		// (set) Token: 0x0600683C RID: 26684 RVA: 0x0030F2C1 File Offset: 0x0030D4C1
		public string RequestorUserKey { get; set; }

		// Token: 0x17001DA5 RID: 7589
		// (get) Token: 0x0600683D RID: 26685 RVA: 0x0030F2CA File Offset: 0x0030D4CA
		// (set) Token: 0x0600683E RID: 26686 RVA: 0x0030F2D2 File Offset: 0x0030D4D2
		public string RequestorUserLogin { get; set; }

		// Token: 0x17001DA6 RID: 7590
		// (get) Token: 0x0600683F RID: 26687 RVA: 0x0030F2DB File Offset: 0x0030D4DB
		// (set) Token: 0x06006840 RID: 26688 RVA: 0x0030F2E3 File Offset: 0x0030D4E3
		public string RequestorClientIP { get; set; }

		// Token: 0x17001DA7 RID: 7591
		// (get) Token: 0x06006841 RID: 26689 RVA: 0x0030F2EC File Offset: 0x0030D4EC
		// (set) Token: 0x06006842 RID: 26690 RVA: 0x0030F2F4 File Offset: 0x0030D4F4
		public string RequestorUserAgent { get; set; }

		// Token: 0x17001DA8 RID: 7592
		// (get) Token: 0x06006843 RID: 26691 RVA: 0x0030F2FD File Offset: 0x0030D4FD
		// (set) Token: 0x06006844 RID: 26692 RVA: 0x0030F305 File Offset: 0x0030D505
		public string Classification { get; set; }

		// Token: 0x04003DA7 RID: 15783
		private int _timeZoneId;

		// Token: 0x04003DA8 RID: 15784
		private int _asyncFeatureActivationDelaySeconds;
	}
}
