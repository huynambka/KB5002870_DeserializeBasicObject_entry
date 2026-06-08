using System;
using System.Collections.Specialized;

namespace Microsoft.Office.OpenWebApplication
{
	// Token: 0x0200217B RID: 8571
	internal class WopiUrlData
	{
		// Token: 0x17006480 RID: 25728
		// (get) Token: 0x06014FAF RID: 85935 RVA: 0x00816A6A File Offset: 0x00814C6A
		// (set) Token: 0x06014FB0 RID: 85936 RVA: 0x00816A72 File Offset: 0x00814C72
		public WopiType WopiType { get; set; }

		// Token: 0x17006481 RID: 25729
		// (get) Token: 0x06014FB1 RID: 85937 RVA: 0x00816A7B File Offset: 0x00814C7B
		// (set) Token: 0x06014FB2 RID: 85938 RVA: 0x00816A83 File Offset: 0x00814C83
		public WopiZone Zone { get; set; }

		// Token: 0x17006482 RID: 25730
		// (get) Token: 0x06014FB3 RID: 85939 RVA: 0x00816A8C File Offset: 0x00814C8C
		// (set) Token: 0x06014FB4 RID: 85940 RVA: 0x00816A94 File Offset: 0x00814C94
		public string Extension { get; set; }

		// Token: 0x17006483 RID: 25731
		// (get) Token: 0x06014FB5 RID: 85941 RVA: 0x00816A9D File Offset: 0x00814C9D
		// (set) Token: 0x06014FB6 RID: 85942 RVA: 0x00816AA5 File Offset: 0x00814CA5
		public string ProgId { get; set; }

		// Token: 0x17006484 RID: 25732
		// (get) Token: 0x06014FB7 RID: 85943 RVA: 0x00816AAE File Offset: 0x00814CAE
		// (set) Token: 0x06014FB8 RID: 85944 RVA: 0x00816AB6 File Offset: 0x00814CB6
		public WopiAction Action { get; set; }

		// Token: 0x17006485 RID: 25733
		// (get) Token: 0x06014FB9 RID: 85945 RVA: 0x00816ABF File Offset: 0x00814CBF
		// (set) Token: 0x06014FBA RID: 85946 RVA: 0x00816AC7 File Offset: 0x00814CC7
		public string WopiSrc { get; set; }

		// Token: 0x17006486 RID: 25734
		// (get) Token: 0x06014FBB RID: 85947 RVA: 0x00816AD0 File Offset: 0x00814CD0
		// (set) Token: 0x06014FBC RID: 85948 RVA: 0x00816AD8 File Offset: 0x00814CD8
		public string AccessToken { get; set; }

		// Token: 0x17006487 RID: 25735
		// (get) Token: 0x06014FBD RID: 85949 RVA: 0x00816AE1 File Offset: 0x00814CE1
		// (set) Token: 0x06014FBE RID: 85950 RVA: 0x00816AE9 File Offset: 0x00814CE9
		public long AccessTokenTtl { get; set; }

		// Token: 0x17006488 RID: 25736
		// (get) Token: 0x06014FBF RID: 85951 RVA: 0x00816AF2 File Offset: 0x00814CF2
		// (set) Token: 0x06014FC0 RID: 85952 RVA: 0x00816AFA File Offset: 0x00814CFA
		public string UiCulture { get; set; }

		// Token: 0x17006489 RID: 25737
		// (get) Token: 0x06014FC1 RID: 85953 RVA: 0x00816B03 File Offset: 0x00814D03
		// (set) Token: 0x06014FC2 RID: 85954 RVA: 0x00816B0B File Offset: 0x00814D0B
		public string DataCulture { get; set; }

		// Token: 0x1700648A RID: 25738
		// (get) Token: 0x06014FC3 RID: 85955 RVA: 0x00816B14 File Offset: 0x00814D14
		// (set) Token: 0x06014FC4 RID: 85956 RVA: 0x00816B1C File Offset: 0x00814D1C
		public NameValueCollection WacDataList { get; set; }

		// Token: 0x1700648B RID: 25739
		// (get) Token: 0x06014FC5 RID: 85957 RVA: 0x00816B25 File Offset: 0x00814D25
		// (set) Token: 0x06014FC6 RID: 85958 RVA: 0x00816B2D File Offset: 0x00814D2D
		public bool ShowPageStats { get; set; }

		// Token: 0x1700648C RID: 25740
		// (get) Token: 0x06014FC7 RID: 85959 RVA: 0x00816B36 File Offset: 0x00814D36
		// (set) Token: 0x06014FC8 RID: 85960 RVA: 0x00816B3E File Offset: 0x00814D3E
		public bool EmbeddedMode { get; set; }

		// Token: 0x1700648D RID: 25741
		// (get) Token: 0x06014FC9 RID: 85961 RVA: 0x00816B47 File Offset: 0x00814D47
		// (set) Token: 0x06014FCA RID: 85962 RVA: 0x00816B4F File Offset: 0x00814D4F
		public bool DisableAsyncNav { get; set; }

		// Token: 0x1700648E RID: 25742
		// (get) Token: 0x06014FCB RID: 85963 RVA: 0x00816B58 File Offset: 0x00814D58
		// (set) Token: 0x06014FCC RID: 85964 RVA: 0x00816B60 File Offset: 0x00814D60
		public bool DisableBroadcast { get; set; }

		// Token: 0x1700648F RID: 25743
		// (get) Token: 0x06014FCD RID: 85965 RVA: 0x00816B69 File Offset: 0x00814D69
		// (set) Token: 0x06014FCE RID: 85966 RVA: 0x00816B71 File Offset: 0x00814D71
		public bool Fullscreen { get; set; }

		// Token: 0x17006490 RID: 25744
		// (get) Token: 0x06014FCF RID: 85967 RVA: 0x00816B7A File Offset: 0x00814D7A
		// (set) Token: 0x06014FD0 RID: 85968 RVA: 0x00816B82 File Offset: 0x00814D82
		public bool Recording { get; set; }

		// Token: 0x17006491 RID: 25745
		// (get) Token: 0x06014FD1 RID: 85969 RVA: 0x00816B8B File Offset: 0x00814D8B
		// (set) Token: 0x06014FD2 RID: 85970 RVA: 0x00816B93 File Offset: 0x00814D93
		public int ThemeId { get; set; }

		// Token: 0x17006492 RID: 25746
		// (get) Token: 0x06014FD3 RID: 85971 RVA: 0x00816B9C File Offset: 0x00814D9C
		// (set) Token: 0x06014FD4 RID: 85972 RVA: 0x00816BA4 File Offset: 0x00814DA4
		public string SessionContext { get; set; }

		// Token: 0x17006493 RID: 25747
		// (get) Token: 0x06014FD5 RID: 85973 RVA: 0x00816BAD File Offset: 0x00814DAD
		// (set) Token: 0x06014FD6 RID: 85974 RVA: 0x00816BB5 File Offset: 0x00814DB5
		public bool dchat { get; set; }

		// Token: 0x17006494 RID: 25748
		// (get) Token: 0x06014FD7 RID: 85975 RVA: 0x00816BBE File Offset: 0x00814DBE
		// (set) Token: 0x06014FD8 RID: 85976 RVA: 0x00816BC6 File Offset: 0x00814DC6
		public string ActivityNavId { get; set; }

		// Token: 0x17006495 RID: 25749
		// (get) Token: 0x06014FD9 RID: 85977 RVA: 0x00816BCF File Offset: 0x00814DCF
		// (set) Token: 0x06014FDA RID: 85978 RVA: 0x00816BD7 File Offset: 0x00814DD7
		public bool LicensedUser { get; set; }

		// Token: 0x17006496 RID: 25750
		// (get) Token: 0x06014FDB RID: 85979 RVA: 0x00816BE0 File Offset: 0x00814DE0
		// (set) Token: 0x06014FDC RID: 85980 RVA: 0x00816BE8 File Offset: 0x00814DE8
		public string HostSessionId { get; set; }

		// Token: 0x17006497 RID: 25751
		// (get) Token: 0x06014FDD RID: 85981 RVA: 0x00816BF1 File Offset: 0x00814DF1
		// (set) Token: 0x06014FDE RID: 85982 RVA: 0x00816BF9 File Offset: 0x00814DF9
		public string UserIdFromFrameRequest { get; set; }

		// Token: 0x17006498 RID: 25752
		// (get) Token: 0x06014FDF RID: 85983 RVA: 0x00816C02 File Offset: 0x00814E02
		// (set) Token: 0x06014FE0 RID: 85984 RVA: 0x00816C0A File Offset: 0x00814E0A
		public string OwnerIdFromFrameRequest { get; set; }

		// Token: 0x17006499 RID: 25753
		// (get) Token: 0x06014FE1 RID: 85985 RVA: 0x00816C13 File Offset: 0x00814E13
		// (set) Token: 0x06014FE2 RID: 85986 RVA: 0x00816C1B File Offset: 0x00814E1B
		public bool FlightingAllowEarlyFeatures { get; set; }
	}
}
