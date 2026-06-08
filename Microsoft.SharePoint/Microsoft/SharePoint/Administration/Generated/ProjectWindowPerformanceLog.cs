using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200011F RID: 287
	internal class ProjectWindowPerformanceLog : BaseSlapiEvent
	{
		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x000919D4 File Offset: 0x0008FBD4
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x000919DC File Offset: 0x0008FBDC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x000919E5 File Offset: 0x0008FBE5
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x000919ED File Offset: 0x0008FBED
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HostName { get; private set; }

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x000919F6 File Offset: 0x0008FBF6
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x000919FE File Offset: 0x0008FBFE
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PathName { get; private set; }

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00091A07 File Offset: 0x0008FC07
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x00091A0F File Offset: 0x0008FC0F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long NavigationStart { get; private set; }

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x00091A18 File Offset: 0x0008FC18
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x00091A20 File Offset: 0x0008FC20
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UnloadEventStart { get; private set; }

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00091A29 File Offset: 0x0008FC29
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x00091A31 File Offset: 0x0008FC31
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long UnloadEventEnd { get; private set; }

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00091A3A File Offset: 0x0008FC3A
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00091A42 File Offset: 0x0008FC42
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RedirectStart { get; private set; }

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00091A4B File Offset: 0x0008FC4B
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00091A53 File Offset: 0x0008FC53
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RedirectEnd { get; private set; }

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00091A5C File Offset: 0x0008FC5C
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00091A64 File Offset: 0x0008FC64
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long FetchStart { get; private set; }

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00091A6D File Offset: 0x0008FC6D
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x00091A75 File Offset: 0x0008FC75
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomainLookupStart { get; private set; }

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00091A7E File Offset: 0x0008FC7E
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00091A86 File Offset: 0x0008FC86
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomainLookupEnd { get; private set; }

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x00091A8F File Offset: 0x0008FC8F
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x00091A97 File Offset: 0x0008FC97
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectStart { get; private set; }

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x00091AA0 File Offset: 0x0008FCA0
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x00091AA8 File Offset: 0x0008FCA8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ConnectEnd { get; private set; }

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x00091AB1 File Offset: 0x0008FCB1
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x00091AB9 File Offset: 0x0008FCB9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long RequestStart { get; private set; }

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00091AC2 File Offset: 0x0008FCC2
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x00091ACA File Offset: 0x0008FCCA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ResponseStart { get; private set; }

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x00091AD3 File Offset: 0x0008FCD3
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x00091ADB File Offset: 0x0008FCDB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ResponseEnd { get; private set; }

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x00091AE4 File Offset: 0x0008FCE4
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x00091AEC File Offset: 0x0008FCEC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomLoading { get; private set; }

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x00091AF5 File Offset: 0x0008FCF5
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00091AFD File Offset: 0x0008FCFD
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomInteractive { get; private set; }

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x00091B06 File Offset: 0x0008FD06
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x00091B0E File Offset: 0x0008FD0E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomContentLoadedEventStart { get; private set; }

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00091B17 File Offset: 0x0008FD17
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x00091B1F File Offset: 0x0008FD1F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomContentLoadedEventEnd { get; private set; }

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x00091B28 File Offset: 0x0008FD28
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x00091B30 File Offset: 0x0008FD30
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long DomComplete { get; private set; }

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x00091B39 File Offset: 0x0008FD39
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x00091B41 File Offset: 0x0008FD41
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LoadEventStart { get; private set; }

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00091B4A File Offset: 0x0008FD4A
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00091B52 File Offset: 0x0008FD52
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long LoadEventEnd { get; private set; }

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00091B5B File Offset: 0x0008FD5B
		// (set) Token: 0x06000DAD RID: 3501 RVA: 0x00091B63 File Offset: 0x0008FD63
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int RedirectCount { get; private set; }

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00091B6C File Offset: 0x0008FD6C
		// (set) Token: 0x06000DAF RID: 3503 RVA: 0x00091B74 File Offset: 0x0008FD74
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int NavigationType { get; private set; }

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x00091B7D File Offset: 0x0008FD7D
		// (set) Token: 0x06000DB1 RID: 3505 RVA: 0x00091B85 File Offset: 0x0008FD85
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ScriptResourceCount { get; private set; }

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00091B8E File Offset: 0x0008FD8E
		// (set) Token: 0x06000DB3 RID: 3507 RVA: 0x00091B96 File Offset: 0x0008FD96
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ScriptResourceDownloadStart { get; private set; }

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00091B9F File Offset: 0x0008FD9F
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x00091BA7 File Offset: 0x0008FDA7
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ScriptResourceDownloadEnd { get; private set; }

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x00091BB0 File Offset: 0x0008FDB0
		// (set) Token: 0x06000DB7 RID: 3511 RVA: 0x00091BB8 File Offset: 0x0008FDB8
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ThemeResourceCount { get; private set; }

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00091BC1 File Offset: 0x0008FDC1
		// (set) Token: 0x06000DB9 RID: 3513 RVA: 0x00091BC9 File Offset: 0x0008FDC9
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ThemeResourceDownloadStart { get; private set; }

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00091BD2 File Offset: 0x0008FDD2
		// (set) Token: 0x06000DBB RID: 3515 RVA: 0x00091BDA File Offset: 0x0008FDDA
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ThemeResourceDownloadEnd { get; private set; }

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00091BE3 File Offset: 0x0008FDE3
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x00091BEB File Offset: 0x0008FDEB
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public int ImageResourceCount { get; private set; }

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x00091BF4 File Offset: 0x0008FDF4
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x00091BFC File Offset: 0x0008FDFC
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ImageResourceDownloadStart { get; private set; }

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00091C05 File Offset: 0x0008FE05
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x00091C0D File Offset: 0x0008FE0D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public long ImageResourceDownloadEnd { get; private set; }

		// Token: 0x06000DC2 RID: 3522 RVA: 0x00091C18 File Offset: 0x0008FE18
		public ProjectWindowPerformanceLog(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HostName", out obj))
			{
				this.HostName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PathName", out obj))
			{
				this.PathName = obj as string;
			}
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
			if (entry.CustomProperties.TryGetValue("RedirectStart", out obj) && obj is long)
			{
				this.RedirectStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RedirectEnd", out obj) && obj is long)
			{
				this.RedirectEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("FetchStart", out obj) && obj is long)
			{
				this.FetchStart = (long)obj;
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
			if (entry.CustomProperties.TryGetValue("DomInteractive", out obj) && obj is long)
			{
				this.DomInteractive = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomContentLoadedEventStart", out obj) && obj is long)
			{
				this.DomContentLoadedEventStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomContentLoadedEventEnd", out obj) && obj is long)
			{
				this.DomContentLoadedEventEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("DomComplete", out obj) && obj is long)
			{
				this.DomComplete = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LoadEventStart", out obj) && obj is long)
			{
				this.LoadEventStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("LoadEventEnd", out obj) && obj is long)
			{
				this.LoadEventEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("RedirectCount", out obj) && obj is int)
			{
				this.RedirectCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("NavigationType", out obj) && obj is int)
			{
				this.NavigationType = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ScriptResourceCount", out obj) && obj is int)
			{
				this.ScriptResourceCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ScriptResourceDownloadStart", out obj) && obj is long)
			{
				this.ScriptResourceDownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ScriptResourceDownloadEnd", out obj) && obj is long)
			{
				this.ScriptResourceDownloadEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThemeResourceCount", out obj) && obj is int)
			{
				this.ThemeResourceCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThemeResourceDownloadStart", out obj) && obj is long)
			{
				this.ThemeResourceDownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ThemeResourceDownloadEnd", out obj) && obj is long)
			{
				this.ThemeResourceDownloadEnd = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ImageResourceCount", out obj) && obj is int)
			{
				this.ImageResourceCount = (int)obj;
			}
			if (entry.CustomProperties.TryGetValue("ImageResourceDownloadStart", out obj) && obj is long)
			{
				this.ImageResourceDownloadStart = (long)obj;
			}
			if (entry.CustomProperties.TryGetValue("ImageResourceDownloadEnd", out obj) && obj is long)
			{
				this.ImageResourceDownloadEnd = (long)obj;
			}
		}
	}
}
