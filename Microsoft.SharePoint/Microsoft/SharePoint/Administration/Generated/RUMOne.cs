using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x02000109 RID: 265
	internal class RUMOne : BaseSlapiEvent
	{
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x0008DC1C File Offset: 0x0008BE1C
		// (set) Token: 0x06000B2B RID: 2859 RVA: 0x0008DC24 File Offset: 0x0008BE24
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public Guid ServerCorrelationId { get; private set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x0008DC2D File Offset: 0x0008BE2D
		// (set) Token: 0x06000B2D RID: 2861 RVA: 0x0008DC35 File Offset: 0x0008BE35
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ScenarioId { get; private set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x0008DC3E File Offset: 0x0008BE3E
		// (set) Token: 0x06000B2F RID: 2863 RVA: 0x0008DC46 File Offset: 0x0008BE46
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int EUPL { get; private set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x0008DC4F File Offset: 0x0008BE4F
		// (set) Token: 0x06000B31 RID: 2865 RVA: 0x0008DC57 File Offset: 0x0008BE57
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string ServerUrl { get; private set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000B32 RID: 2866 RVA: 0x0008DC60 File Offset: 0x0008BE60
		// (set) Token: 0x06000B33 RID: 2867 RVA: 0x0008DC68 File Offset: 0x0008BE68
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Browser { get; private set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000B34 RID: 2868 RVA: 0x0008DC71 File Offset: 0x0008BE71
		// (set) Token: 0x06000B35 RID: 2869 RVA: 0x0008DC79 File Offset: 0x0008BE79
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.HashAndEncrypt)]
		public string ClientIP { get; private set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000B36 RID: 2870 RVA: 0x0008DC82 File Offset: 0x0008BE82
		// (set) Token: 0x06000B37 RID: 2871 RVA: 0x0008DC8A File Offset: 0x0008BE8A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000B38 RID: 2872 RVA: 0x0008DC93 File Offset: 0x0008BE93
		// (set) Token: 0x06000B39 RID: 2873 RVA: 0x0008DC9B File Offset: 0x0008BE9B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Flights { get; private set; }

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0008DCA4 File Offset: 0x0008BEA4
		// (set) Token: 0x06000B3B RID: 2875 RVA: 0x0008DCAC File Offset: 0x0008BEAC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PageTransitionType { get; private set; }

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x0008DCB5 File Offset: 0x0008BEB5
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x0008DCBD File Offset: 0x0008BEBD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool AppCache { get; private set; }

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0008DCC6 File Offset: 0x0008BEC6
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x0008DCCE File Offset: 0x0008BECE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool FolderNav { get; private set; }

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x0008DCD7 File Offset: 0x0008BED7
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x0008DCDF File Offset: 0x0008BEDF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int InitiationTimeOffset { get; private set; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x0008DCE8 File Offset: 0x0008BEE8
		// (set) Token: 0x06000B43 RID: 2883 RVA: 0x0008DCF0 File Offset: 0x0008BEF0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ServerRequestDuration { get; private set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x0008DCF9 File Offset: 0x0008BEF9
		// (set) Token: 0x06000B45 RID: 2885 RVA: 0x0008DD01 File Offset: 0x0008BF01
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int IISLatency { get; private set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x0008DD0A File Offset: 0x0008BF0A
		// (set) Token: 0x06000B47 RID: 2887 RVA: 0x0008DD12 File Offset: 0x0008BF12
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TTFB { get; private set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x0008DD1B File Offset: 0x0008BF1B
		// (set) Token: 0x06000B49 RID: 2889 RVA: 0x0008DD23 File Offset: 0x0008BF23
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int TTLB { get; private set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x0008DD2C File Offset: 0x0008BF2C
		// (set) Token: 0x06000B4B RID: 2891 RVA: 0x0008DD34 File Offset: 0x0008BF34
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ParseTime { get; private set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000B4C RID: 2892 RVA: 0x0008DD3D File Offset: 0x0008BF3D
		// (set) Token: 0x06000B4D RID: 2893 RVA: 0x0008DD45 File Offset: 0x0008BF45
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RenderTime { get; private set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000B4E RID: 2894 RVA: 0x0008DD4E File Offset: 0x0008BF4E
		// (set) Token: 0x06000B4F RID: 2895 RVA: 0x0008DD56 File Offset: 0x0008BF56
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control1Id { get; private set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0008DD5F File Offset: 0x0008BF5F
		// (set) Token: 0x06000B51 RID: 2897 RVA: 0x0008DD67 File Offset: 0x0008BF67
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control1RenderTime { get; private set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0008DD70 File Offset: 0x0008BF70
		// (set) Token: 0x06000B53 RID: 2899 RVA: 0x0008DD78 File Offset: 0x0008BF78
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control2Id { get; private set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000B54 RID: 2900 RVA: 0x0008DD81 File Offset: 0x0008BF81
		// (set) Token: 0x06000B55 RID: 2901 RVA: 0x0008DD89 File Offset: 0x0008BF89
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control2RenderTime { get; private set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x0008DD92 File Offset: 0x0008BF92
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x0008DD9A File Offset: 0x0008BF9A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control3Id { get; private set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x0008DDA3 File Offset: 0x0008BFA3
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x0008DDAB File Offset: 0x0008BFAB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control3RenderTime { get; private set; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x0008DDB4 File Offset: 0x0008BFB4
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x0008DDBC File Offset: 0x0008BFBC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control4Id { get; private set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0008DDC5 File Offset: 0x0008BFC5
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x0008DDCD File Offset: 0x0008BFCD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control4RenderTime { get; private set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x0008DDD6 File Offset: 0x0008BFD6
		// (set) Token: 0x06000B5F RID: 2911 RVA: 0x0008DDDE File Offset: 0x0008BFDE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestCountTotal { get; private set; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x0008DDE7 File Offset: 0x0008BFE7
		// (set) Token: 0x06000B61 RID: 2913 RVA: 0x0008DDEF File Offset: 0x0008BFEF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestCountASPX { get; private set; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x0008DDF8 File Offset: 0x0008BFF8
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x0008DE00 File Offset: 0x0008C000
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestCountJS { get; private set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x0008DE09 File Offset: 0x0008C009
		// (set) Token: 0x06000B65 RID: 2917 RVA: 0x0008DE11 File Offset: 0x0008C011
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestCountCSS { get; private set; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x0008DE1A File Offset: 0x0008C01A
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x0008DE22 File Offset: 0x0008C022
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestCountIMG { get; private set; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0008DE2B File Offset: 0x0008C02B
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0008DE33 File Offset: 0x0008C033
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestCountNoneCached { get; private set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x0008DE3C File Offset: 0x0008C03C
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x0008DE44 File Offset: 0x0008C044
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long SharePointRequestBytes { get; private set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000B6C RID: 2924 RVA: 0x0008DE4D File Offset: 0x0008C04D
		// (set) Token: 0x06000B6D RID: 2925 RVA: 0x0008DE55 File Offset: 0x0008C055
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int SharePointRequestDownloadTime { get; private set; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0008DE5E File Offset: 0x0008C05E
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x0008DE66 File Offset: 0x0008C066
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestCountTotal { get; private set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0008DE6F File Offset: 0x0008C06F
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x0008DE77 File Offset: 0x0008C077
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestCountASPX { get; private set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0008DE80 File Offset: 0x0008C080
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0008DE88 File Offset: 0x0008C088
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestCountJS { get; private set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0008DE91 File Offset: 0x0008C091
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x0008DE99 File Offset: 0x0008C099
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestCountCSS { get; private set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0008DEA2 File Offset: 0x0008C0A2
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x0008DEAA File Offset: 0x0008C0AA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestCountIMG { get; private set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0008DEB3 File Offset: 0x0008C0B3
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x0008DEBB File Offset: 0x0008C0BB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestCountNoneCached { get; private set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x0008DEC4 File Offset: 0x0008C0C4
		// (set) Token: 0x06000B7B RID: 2939 RVA: 0x0008DECC File Offset: 0x0008C0CC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long CDNRequestBytes { get; private set; }

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0008DED5 File Offset: 0x0008C0D5
		// (set) Token: 0x06000B7D RID: 2941 RVA: 0x0008DEDD File Offset: 0x0008C0DD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int CDNRequestDownloadTime { get; private set; }

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x0008DEE6 File Offset: 0x0008C0E6
		// (set) Token: 0x06000B7F RID: 2943 RVA: 0x0008DEEE File Offset: 0x0008C0EE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestCountTotal { get; private set; }

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000B80 RID: 2944 RVA: 0x0008DEF7 File Offset: 0x0008C0F7
		// (set) Token: 0x06000B81 RID: 2945 RVA: 0x0008DEFF File Offset: 0x0008C0FF
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestCountASPX { get; private set; }

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0008DF08 File Offset: 0x0008C108
		// (set) Token: 0x06000B83 RID: 2947 RVA: 0x0008DF10 File Offset: 0x0008C110
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestCountJS { get; private set; }

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x0008DF19 File Offset: 0x0008C119
		// (set) Token: 0x06000B85 RID: 2949 RVA: 0x0008DF21 File Offset: 0x0008C121
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestCountCSS { get; private set; }

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x0008DF2A File Offset: 0x0008C12A
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x0008DF32 File Offset: 0x0008C132
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestCountIMG { get; private set; }

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x0008DF3B File Offset: 0x0008C13B
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x0008DF43 File Offset: 0x0008C143
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestCountNoneCached { get; private set; }

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x0008DF4C File Offset: 0x0008C14C
		// (set) Token: 0x06000B8B RID: 2955 RVA: 0x0008DF54 File Offset: 0x0008C154
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ThirdPartyRequestBytes { get; private set; }

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0008DF5D File Offset: 0x0008C15D
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x0008DF65 File Offset: 0x0008C165
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThirdPartyRequestDownloadTime { get; private set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x0008DF6E File Offset: 0x0008C16E
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0008DF76 File Offset: 0x0008C176
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool FromEdge { get; private set; }

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0008DF7F File Offset: 0x0008C17F
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x0008DF87 File Offset: 0x0008C187
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int APICallCount { get; private set; }

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0008DF90 File Offset: 0x0008C190
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x0008DF98 File Offset: 0x0008C198
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long APICallDurationSum { get; private set; }

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0008DFA1 File Offset: 0x0008C1A1
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x0008DFA9 File Offset: 0x0008C1A9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PreRender { get; private set; }

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x0008DFB2 File Offset: 0x0008C1B2
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x0008DFBA File Offset: 0x0008C1BA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int DataFetch { get; private set; }

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0008DFC3 File Offset: 0x0008C1C3
		// (set) Token: 0x06000B99 RID: 2969 RVA: 0x0008DFCB File Offset: 0x0008C1CB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int PostRender { get; private set; }

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x0008DFD4 File Offset: 0x0008C1D4
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x0008DFDC File Offset: 0x0008C1DC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cNavigationStart { get; private set; }

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x0008DFE5 File Offset: 0x0008C1E5
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0008DFED File Offset: 0x0008C1ED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cUnloadEventStart { get; private set; }

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000B9E RID: 2974 RVA: 0x0008DFF6 File Offset: 0x0008C1F6
		// (set) Token: 0x06000B9F RID: 2975 RVA: 0x0008DFFE File Offset: 0x0008C1FE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cUnloadEventEnd { get; private set; }

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x0008E007 File Offset: 0x0008C207
		// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x0008E00F File Offset: 0x0008C20F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cFetchStart { get; private set; }

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x0008E018 File Offset: 0x0008C218
		// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x0008E020 File Offset: 0x0008C220
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cRedirectStart { get; private set; }

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x0008E029 File Offset: 0x0008C229
		// (set) Token: 0x06000BA5 RID: 2981 RVA: 0x0008E031 File Offset: 0x0008C231
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cRedirectEnd { get; private set; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x0008E03A File Offset: 0x0008C23A
		// (set) Token: 0x06000BA7 RID: 2983 RVA: 0x0008E042 File Offset: 0x0008C242
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cDomainLookupStart { get; private set; }

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x0008E04B File Offset: 0x0008C24B
		// (set) Token: 0x06000BA9 RID: 2985 RVA: 0x0008E053 File Offset: 0x0008C253
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cDomainLookupEnd { get; private set; }

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x0008E05C File Offset: 0x0008C25C
		// (set) Token: 0x06000BAB RID: 2987 RVA: 0x0008E064 File Offset: 0x0008C264
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cConnectStart { get; private set; }

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x0008E06D File Offset: 0x0008C26D
		// (set) Token: 0x06000BAD RID: 2989 RVA: 0x0008E075 File Offset: 0x0008C275
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cSecureConnectStart { get; private set; }

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x0008E07E File Offset: 0x0008C27E
		// (set) Token: 0x06000BAF RID: 2991 RVA: 0x0008E086 File Offset: 0x0008C286
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cConnectEnd { get; private set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x0008E08F File Offset: 0x0008C28F
		// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x0008E097 File Offset: 0x0008C297
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cRequestStart { get; private set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x0008E0A0 File Offset: 0x0008C2A0
		// (set) Token: 0x06000BB3 RID: 2995 RVA: 0x0008E0A8 File Offset: 0x0008C2A8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cResponseStart { get; private set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x0008E0B1 File Offset: 0x0008C2B1
		// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x0008E0B9 File Offset: 0x0008C2B9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cResponseEnd { get; private set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x0008E0C2 File Offset: 0x0008C2C2
		// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x0008E0CA File Offset: 0x0008C2CA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cDomLoading { get; private set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x0008E0D3 File Offset: 0x0008C2D3
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x0008E0DB File Offset: 0x0008C2DB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cDomLoadEnd { get; private set; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x0008E0E4 File Offset: 0x0008C2E4
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x0008E0EC File Offset: 0x0008C2EC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cLoadEventStart { get; private set; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x0008E0F5 File Offset: 0x0008C2F5
		// (set) Token: 0x06000BBD RID: 3005 RVA: 0x0008E0FD File Offset: 0x0008C2FD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long W3cLoadEventEnd { get; private set; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0008E106 File Offset: 0x0008C306
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0008E10E File Offset: 0x0008C30E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSDownloadStart { get; private set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x0008E117 File Offset: 0x0008C317
		// (set) Token: 0x06000BC1 RID: 3009 RVA: 0x0008E11F File Offset: 0x0008C31F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSParseDeltaStart { get; private set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x0008E128 File Offset: 0x0008C328
		// (set) Token: 0x06000BC3 RID: 3011 RVA: 0x0008E130 File Offset: 0x0008C330
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSParseDeltaEnd { get; private set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x0008E139 File Offset: 0x0008C339
		// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x0008E141 File Offset: 0x0008C341
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSGCStart { get; private set; }

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x0008E14A File Offset: 0x0008C34A
		// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x0008E152 File Offset: 0x0008C352
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSGCEnd { get; private set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0008E15B File Offset: 0x0008C35B
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x0008E163 File Offset: 0x0008C363
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSCSSStart { get; private set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x0008E16C File Offset: 0x0008C36C
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x0008E174 File Offset: 0x0008C374
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSCSSEnd { get; private set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0008E17D File Offset: 0x0008C37D
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x0008E185 File Offset: 0x0008C385
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSInnerHTMLStart { get; private set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0008E18E File Offset: 0x0008C38E
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x0008E196 File Offset: 0x0008C396
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSScriptLoaderStart { get; private set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0008E19F File Offset: 0x0008C39F
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x0008E1A7 File Offset: 0x0008C3A7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSScriptLoaderEnd { get; private set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0008E1B0 File Offset: 0x0008C3B0
		// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x0008E1B8 File Offset: 0x0008C3B8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSAnimationStart { get; private set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x0008E1C1 File Offset: 0x0008C3C1
		// (set) Token: 0x06000BD5 RID: 3029 RVA: 0x0008E1C9 File Offset: 0x0008C3C9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSAnimationEnd { get; private set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x0008E1D2 File Offset: 0x0008C3D2
		// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x0008E1DA File Offset: 0x0008C3DA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSParallelDownloadStart { get; private set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x0008E1E3 File Offset: 0x0008C3E3
		// (set) Token: 0x06000BD9 RID: 3033 RVA: 0x0008E1EB File Offset: 0x0008C3EB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long MDSParallelDownloadEnd { get; private set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x0008E1F4 File Offset: 0x0008C3F4
		// (set) Token: 0x06000BDB RID: 3035 RVA: 0x0008E1FC File Offset: 0x0008C3FC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string APICalls { get; private set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0008E205 File Offset: 0x0008C405
		// (set) Token: 0x06000BDD RID: 3037 RVA: 0x0008E20D File Offset: 0x0008C40D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SharePointRequestNames { get; private set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x0008E216 File Offset: 0x0008C416
		// (set) Token: 0x06000BDF RID: 3039 RVA: 0x0008E21E File Offset: 0x0008C41E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string CDNRequestNames { get; private set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0008E227 File Offset: 0x0008C427
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x0008E22F File Offset: 0x0008C42F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ThirdPartyRequestNames { get; private set; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x0008E238 File Offset: 0x0008C438
		// (set) Token: 0x06000BE3 RID: 3043 RVA: 0x0008E240 File Offset: 0x0008C440
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string EUPLBreakdown { get; private set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x0008E249 File Offset: 0x0008C449
		// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x0008E251 File Offset: 0x0008C451
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control5Id { get; private set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0008E25A File Offset: 0x0008C45A
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x0008E262 File Offset: 0x0008C462
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control5RenderTime { get; private set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0008E26B File Offset: 0x0008C46B
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x0008E273 File Offset: 0x0008C473
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control6Id { get; private set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x0008E27C File Offset: 0x0008C47C
		// (set) Token: 0x06000BEB RID: 3051 RVA: 0x0008E284 File Offset: 0x0008C484
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control6RenderTime { get; private set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0008E28D File Offset: 0x0008C48D
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x0008E295 File Offset: 0x0008C495
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control7Id { get; private set; }

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0008E29E File Offset: 0x0008C49E
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0008E2A6 File Offset: 0x0008C4A6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control7RenderTime { get; private set; }

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x0008E2AF File Offset: 0x0008C4AF
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x0008E2B7 File Offset: 0x0008C4B7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control8Id { get; private set; }

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0008E2C0 File Offset: 0x0008C4C0
		// (set) Token: 0x06000BF3 RID: 3059 RVA: 0x0008E2C8 File Offset: 0x0008C4C8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control8RenderTime { get; private set; }

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0008E2D1 File Offset: 0x0008C4D1
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0008E2D9 File Offset: 0x0008C4D9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control9Id { get; private set; }

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0008E2E2 File Offset: 0x0008C4E2
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x0008E2EA File Offset: 0x0008C4EA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control9RenderTime { get; private set; }

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x0008E2F3 File Offset: 0x0008C4F3
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x0008E2FB File Offset: 0x0008C4FB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Control10Id { get; private set; }

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x0008E304 File Offset: 0x0008C504
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x0008E30C File Offset: 0x0008C50C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int Control10RenderTime { get; private set; }

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x0008E315 File Offset: 0x0008C515
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x0008E31D File Offset: 0x0008C51D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ServerMetrics { get; private set; }

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x0008E326 File Offset: 0x0008C526
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x0008E32E File Offset: 0x0008C52E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Referrer { get; private set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x0008E337 File Offset: 0x0008C537
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x0008E33F File Offset: 0x0008C53F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public bool BrowserIsMobile { get; private set; }

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x0008E348 File Offset: 0x0008C548
		// (set) Token: 0x06000C03 RID: 3075 RVA: 0x0008E350 File Offset: 0x0008C550
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SharePointServerVersion { get; private set; }

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x0008E359 File Offset: 0x0008C559
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x0008E361 File Offset: 0x0008C561
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string RUMOneError { get; private set; }

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0008E36A File Offset: 0x0008C56A
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x0008E372 File Offset: 0x0008C572
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PUID { get; private set; }

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x0008E37B File Offset: 0x0008C57B
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x0008E383 File Offset: 0x0008C583
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string UserLoginName { get; private set; }

		// Token: 0x06000C0A RID: 3082 RVA: 0x0008E38C File Offset: 0x0008C58C
		public RUMOne(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("ServerCorrelationId", out obj) && obj is Guid)
			{
				this.ServerCorrelationId = (Guid)obj;
			}
			if (entry.CustomProperties.TryGetValue("ScenarioId", out obj))
			{
				this.ScenarioId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EUPL", out obj) && obj is int)
			{
				this.EUPL = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServerUrl", out obj))
			{
				this.ServerUrl = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Browser", out obj))
			{
				this.Browser = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ClientIP", out obj))
			{
				this.ClientIP = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Flights", out obj))
			{
				this.Flights = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PageTransitionType", out obj) && obj is int)
			{
				this.PageTransitionType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("AppCache", out obj) && obj is bool)
			{
				this.AppCache = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("FolderNav", out obj) && obj is bool)
			{
				this.FolderNav = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("InitiationTimeOffset", out obj) && obj is int)
			{
				this.InitiationTimeOffset = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServerRequestDuration", out obj) && obj is int)
			{
				this.ServerRequestDuration = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("IISLatency", out obj) && obj is int)
			{
				this.IISLatency = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TTFB", out obj) && obj is int)
			{
				this.TTFB = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("TTLB", out obj) && obj is int)
			{
				this.TTLB = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ParseTime", out obj) && obj is int)
			{
				this.ParseTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("RenderTime", out obj) && obj is int)
			{
				this.RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control1Id", out obj))
			{
				this.Control1Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control1RenderTime", out obj) && obj is int)
			{
				this.Control1RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control2Id", out obj))
			{
				this.Control2Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control2RenderTime", out obj) && obj is int)
			{
				this.Control2RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control3Id", out obj))
			{
				this.Control3Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control3RenderTime", out obj) && obj is int)
			{
				this.Control3RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control4Id", out obj))
			{
				this.Control4Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control4RenderTime", out obj) && obj is int)
			{
				this.Control4RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestCountTotal", out obj) && obj is int)
			{
				this.SharePointRequestCountTotal = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestCountASPX", out obj) && obj is int)
			{
				this.SharePointRequestCountASPX = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestCountJS", out obj) && obj is int)
			{
				this.SharePointRequestCountJS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestCountCSS", out obj) && obj is int)
			{
				this.SharePointRequestCountCSS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestCountIMG", out obj) && obj is int)
			{
				this.SharePointRequestCountIMG = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestCountNoneCached", out obj) && obj is int)
			{
				this.SharePointRequestCountNoneCached = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestBytes", out obj) && obj is long)
			{
				this.SharePointRequestBytes = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestDownloadTime", out obj) && obj is int)
			{
				this.SharePointRequestDownloadTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestCountTotal", out obj) && obj is int)
			{
				this.CDNRequestCountTotal = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestCountASPX", out obj) && obj is int)
			{
				this.CDNRequestCountASPX = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestCountJS", out obj) && obj is int)
			{
				this.CDNRequestCountJS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestCountCSS", out obj) && obj is int)
			{
				this.CDNRequestCountCSS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestCountIMG", out obj) && obj is int)
			{
				this.CDNRequestCountIMG = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestCountNoneCached", out obj) && obj is int)
			{
				this.CDNRequestCountNoneCached = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestBytes", out obj) && obj is long)
			{
				this.CDNRequestBytes = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestDownloadTime", out obj) && obj is int)
			{
				this.CDNRequestDownloadTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountTotal", out obj) && obj is int)
			{
				this.ThirdPartyRequestCountTotal = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountASPX", out obj) && obj is int)
			{
				this.ThirdPartyRequestCountASPX = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountJS", out obj) && obj is int)
			{
				this.ThirdPartyRequestCountJS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountCSS", out obj) && obj is int)
			{
				this.ThirdPartyRequestCountCSS = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountIMG", out obj) && obj is int)
			{
				this.ThirdPartyRequestCountIMG = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestCountNoneCached", out obj) && obj is int)
			{
				this.ThirdPartyRequestCountNoneCached = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestBytes", out obj) && obj is long)
			{
				this.ThirdPartyRequestBytes = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestDownloadTime", out obj) && obj is int)
			{
				this.ThirdPartyRequestDownloadTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("FromEdge", out obj) && obj is bool)
			{
				this.FromEdge = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("APICallCount", out obj) && obj is int)
			{
				this.APICallCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("APICallDurationSum", out obj) && obj is long)
			{
				this.APICallDurationSum = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("PreRender", out obj) && obj is int)
			{
				this.PreRender = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("DataFetch", out obj) && obj is int)
			{
				this.DataFetch = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("PostRender", out obj) && obj is int)
			{
				this.PostRender = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cNavigationStart", out obj) && obj is long)
			{
				this.W3cNavigationStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cUnloadEventStart", out obj) && obj is long)
			{
				this.W3cUnloadEventStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cUnloadEventEnd", out obj) && obj is long)
			{
				this.W3cUnloadEventEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cFetchStart", out obj) && obj is long)
			{
				this.W3cFetchStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cRedirectStart", out obj) && obj is long)
			{
				this.W3cRedirectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cRedirectEnd", out obj) && obj is long)
			{
				this.W3cRedirectEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cDomainLookupStart", out obj) && obj is long)
			{
				this.W3cDomainLookupStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cDomainLookupEnd", out obj) && obj is long)
			{
				this.W3cDomainLookupEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cConnectStart", out obj) && obj is long)
			{
				this.W3cConnectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cSecureConnectStart", out obj) && obj is long)
			{
				this.W3cSecureConnectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cConnectEnd", out obj) && obj is long)
			{
				this.W3cConnectEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cRequestStart", out obj) && obj is long)
			{
				this.W3cRequestStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cResponseStart", out obj) && obj is long)
			{
				this.W3cResponseStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cResponseEnd", out obj) && obj is long)
			{
				this.W3cResponseEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cDomLoading", out obj) && obj is long)
			{
				this.W3cDomLoading = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cDomLoadEnd", out obj) && obj is long)
			{
				this.W3cDomLoadEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cLoadEventStart", out obj) && obj is long)
			{
				this.W3cLoadEventStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("W3cLoadEventEnd", out obj) && obj is long)
			{
				this.W3cLoadEventEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSDownloadStart", out obj) && obj is long)
			{
				this.MDSDownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSParseDeltaStart", out obj) && obj is long)
			{
				this.MDSParseDeltaStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSParseDeltaEnd", out obj) && obj is long)
			{
				this.MDSParseDeltaEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSGCStart", out obj) && obj is long)
			{
				this.MDSGCStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSGCEnd", out obj) && obj is long)
			{
				this.MDSGCEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSCSSStart", out obj) && obj is long)
			{
				this.MDSCSSStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSCSSEnd", out obj) && obj is long)
			{
				this.MDSCSSEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSInnerHTMLStart", out obj) && obj is long)
			{
				this.MDSInnerHTMLStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSScriptLoaderStart", out obj) && obj is long)
			{
				this.MDSScriptLoaderStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSScriptLoaderEnd", out obj) && obj is long)
			{
				this.MDSScriptLoaderEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSAnimationStart", out obj) && obj is long)
			{
				this.MDSAnimationStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSAnimationEnd", out obj) && obj is long)
			{
				this.MDSAnimationEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSParallelDownloadStart", out obj) && obj is long)
			{
				this.MDSParallelDownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("MDSParallelDownloadEnd", out obj) && obj is long)
			{
				this.MDSParallelDownloadEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("APICalls", out obj))
			{
				this.APICalls = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SharePointRequestNames", out obj))
			{
				this.SharePointRequestNames = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("CDNRequestNames", out obj))
			{
				this.CDNRequestNames = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ThirdPartyRequestNames", out obj))
			{
				this.ThirdPartyRequestNames = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("EUPLBreakdown", out obj))
			{
				this.EUPLBreakdown = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control5Id", out obj))
			{
				this.Control5Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control5RenderTime", out obj) && obj is int)
			{
				this.Control5RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control6Id", out obj))
			{
				this.Control6Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control6RenderTime", out obj) && obj is int)
			{
				this.Control6RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control7Id", out obj))
			{
				this.Control7Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control7RenderTime", out obj) && obj is int)
			{
				this.Control7RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control8Id", out obj))
			{
				this.Control8Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control8RenderTime", out obj) && obj is int)
			{
				this.Control8RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control9Id", out obj))
			{
				this.Control9Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control9RenderTime", out obj) && obj is int)
			{
				this.Control9RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("Control10Id", out obj))
			{
				this.Control10Id = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Control10RenderTime", out obj) && obj is int)
			{
				this.Control10RenderTime = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ServerMetrics", out obj))
			{
				this.ServerMetrics = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Referrer", out obj))
			{
				this.Referrer = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("BrowserIsMobile", out obj) && obj is bool)
			{
				this.BrowserIsMobile = (bool)obj;
			}
			if (entry.CustomProperties.TryGetValue("SharePointServerVersion", out obj))
			{
				this.SharePointServerVersion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("RUMOneError", out obj))
			{
				this.RUMOneError = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PUID", out obj))
			{
				this.PUID = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserLoginName", out obj))
			{
				this.UserLoginName = obj as string;
			}
		}
	}
}
