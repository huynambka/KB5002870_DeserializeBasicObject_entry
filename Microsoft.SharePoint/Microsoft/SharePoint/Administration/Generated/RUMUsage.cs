using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000108 RID: 264
	internal class RUMUsage : BaseSlapiEvent
	{
		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0008D404 File Offset: 0x0008B604
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x0008D40C File Offset: 0x0008B60C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long NavigationStart { get; private set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x0008D415 File Offset: 0x0008B615
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x0008D41D File Offset: 0x0008B61D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UnloadEventStart { get; private set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x0008D426 File Offset: 0x0008B626
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x0008D42E File Offset: 0x0008B62E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UnloadEventEnd { get; private set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x0008D437 File Offset: 0x0008B637
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x0008D43F File Offset: 0x0008B63F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long FetchStart { get; private set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0008D448 File Offset: 0x0008B648
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0008D450 File Offset: 0x0008B650
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RedirectStart { get; private set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x0008D459 File Offset: 0x0008B659
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x0008D461 File Offset: 0x0008B661
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RedirectEnd { get; private set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x0008D46A File Offset: 0x0008B66A
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x0008D472 File Offset: 0x0008B672
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomainLookupStart { get; private set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x0008D47B File Offset: 0x0008B67B
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x0008D483 File Offset: 0x0008B683
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomainLookupEnd { get; private set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0008D48C File Offset: 0x0008B68C
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x0008D494 File Offset: 0x0008B694
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectStart { get; private set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x0008D49D File Offset: 0x0008B69D
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x0008D4A5 File Offset: 0x0008B6A5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SecureConnectStart { get; private set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x0008D4AE File Offset: 0x0008B6AE
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x0008D4B6 File Offset: 0x0008B6B6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectEnd { get; private set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x0008D4BF File Offset: 0x0008B6BF
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x0008D4C7 File Offset: 0x0008B6C7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RequestStart { get; private set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0008D4D0 File Offset: 0x0008B6D0
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0008D4D8 File Offset: 0x0008B6D8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ResponseStart { get; private set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0008D4E1 File Offset: 0x0008B6E1
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x0008D4E9 File Offset: 0x0008B6E9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ResponseEnd { get; private set; }

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0008D4F2 File Offset: 0x0008B6F2
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0008D4FA File Offset: 0x0008B6FA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomLoading { get; private set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0008D503 File Offset: 0x0008B703
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x0008D50B File Offset: 0x0008B70B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomLoadEnd { get; private set; }

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0008D514 File Offset: 0x0008B714
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x0008D51C File Offset: 0x0008B71C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LoadEventStart { get; private set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0008D525 File Offset: 0x0008B725
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x0008D52D File Offset: 0x0008B72D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LoadEventEnd { get; private set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0008D536 File Offset: 0x0008B736
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x0008D53E File Offset: 0x0008B73E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TTLBFirst { get; private set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x0008D547 File Offset: 0x0008B747
		// (set) Token: 0x06000B08 RID: 2824 RVA: 0x0008D54F File Offset: 0x0008B74F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long TTLBLast { get; private set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0008D558 File Offset: 0x0008B758
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x0008D560 File Offset: 0x0008B760
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DownloadStart { get; private set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0008D569 File Offset: 0x0008B769
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x0008D571 File Offset: 0x0008B771
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ParseDeltaStart { get; private set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x0008D57A File Offset: 0x0008B77A
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x0008D582 File Offset: 0x0008B782
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ParseDeltaEnd { get; private set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x0008D58B File Offset: 0x0008B78B
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x0008D593 File Offset: 0x0008B793
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GCStart { get; private set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x0008D59C File Offset: 0x0008B79C
		// (set) Token: 0x06000B12 RID: 2834 RVA: 0x0008D5A4 File Offset: 0x0008B7A4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long GCEnd { get; private set; }

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0008D5AD File Offset: 0x0008B7AD
		// (set) Token: 0x06000B14 RID: 2836 RVA: 0x0008D5B5 File Offset: 0x0008B7B5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CSSStart { get; private set; }

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x0008D5BE File Offset: 0x0008B7BE
		// (set) Token: 0x06000B16 RID: 2838 RVA: 0x0008D5C6 File Offset: 0x0008B7C6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CSSEnd { get; private set; }

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x0008D5CF File Offset: 0x0008B7CF
		// (set) Token: 0x06000B18 RID: 2840 RVA: 0x0008D5D7 File Offset: 0x0008B7D7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long InnerHTMLStart { get; private set; }

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000B19 RID: 2841 RVA: 0x0008D5E0 File Offset: 0x0008B7E0
		// (set) Token: 0x06000B1A RID: 2842 RVA: 0x0008D5E8 File Offset: 0x0008B7E8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ScriptLoaderStart { get; private set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x0008D5F1 File Offset: 0x0008B7F1
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x0008D5F9 File Offset: 0x0008B7F9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ScriptLoaderEnd { get; private set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x0008D602 File Offset: 0x0008B802
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x0008D60A File Offset: 0x0008B80A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long AnimationStart { get; private set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x0008D613 File Offset: 0x0008B813
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x0008D61B File Offset: 0x0008B81B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long AnimationEnd { get; private set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x0008D624 File Offset: 0x0008B824
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x0008D62C File Offset: 0x0008B82C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PageTransitionType { get; private set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0008D635 File Offset: 0x0008B835
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0008D63D File Offset: 0x0008B83D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ClientPLT { get; private set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0008D646 File Offset: 0x0008B846
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x0008D64E File Offset: 0x0008B84E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ParallelDownloadStart { get; private set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0008D657 File Offset: 0x0008B857
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0008D65F File Offset: 0x0008B85F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ParallelDownloadEnd { get; private set; }

		// Token: 0x06000B29 RID: 2857 RVA: 0x0008D668 File Offset: 0x0008B868
		public RUMUsage(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("NavigationStart", out obj) && obj is long)
			{
				this.NavigationStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("UnloadEventStart", out obj) && obj is long)
			{
				this.UnloadEventStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("UnloadEventEnd", out obj) && obj is long)
			{
				this.UnloadEventEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("FetchStart", out obj) && obj is long)
			{
				this.FetchStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RedirectStart", out obj) && obj is long)
			{
				this.RedirectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RedirectEnd", out obj) && obj is long)
			{
				this.RedirectEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomainLookupStart", out obj) && obj is long)
			{
				this.DomainLookupStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomainLookupEnd", out obj) && obj is long)
			{
				this.DomainLookupEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ConnectStart", out obj) && obj is long)
			{
				this.ConnectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SecureConnectStart", out obj) && obj is long)
			{
				this.SecureConnectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ConnectEnd", out obj) && obj is long)
			{
				this.ConnectEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RequestStart", out obj) && obj is long)
			{
				this.RequestStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ResponseStart", out obj) && obj is long)
			{
				this.ResponseStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ResponseEnd", out obj) && obj is long)
			{
				this.ResponseEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomLoading", out obj) && obj is long)
			{
				this.DomLoading = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomLoadEnd", out obj) && obj is long)
			{
				this.DomLoadEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LoadEventStart", out obj) && obj is long)
			{
				this.LoadEventStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LoadEventEnd", out obj) && obj is long)
			{
				this.LoadEventEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TTLBFirst", out obj) && obj is long)
			{
				this.TTLBFirst = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("TTLBLast", out obj) && obj is long)
			{
				this.TTLBLast = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DownloadStart", out obj) && obj is long)
			{
				this.DownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ParseDeltaStart", out obj) && obj is long)
			{
				this.ParseDeltaStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ParseDeltaEnd", out obj) && obj is long)
			{
				this.ParseDeltaEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GCStart", out obj) && obj is long)
			{
				this.GCStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("GCEnd", out obj) && obj is long)
			{
				this.GCEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CSSStart", out obj) && obj is long)
			{
				this.CSSStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CSSEnd", out obj) && obj is long)
			{
				this.CSSEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("InnerHTMLStart", out obj) && obj is long)
			{
				this.InnerHTMLStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ScriptLoaderStart", out obj) && obj is long)
			{
				this.ScriptLoaderStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ScriptLoaderEnd", out obj) && obj is long)
			{
				this.ScriptLoaderEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AnimationStart", out obj) && obj is long)
			{
				this.AnimationStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("AnimationEnd", out obj) && obj is long)
			{
				this.AnimationEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PageTransitionType", out obj) && obj is int)
			{
				this.PageTransitionType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ClientPLT", out obj) && obj is int)
			{
				this.ClientPLT = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ParallelDownloadStart", out obj) && obj is long)
			{
				this.ParallelDownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ParallelDownloadEnd", out obj) && obj is long)
			{
				this.ParallelDownloadEnd = (long)obj;
			}
		}
	}
}
