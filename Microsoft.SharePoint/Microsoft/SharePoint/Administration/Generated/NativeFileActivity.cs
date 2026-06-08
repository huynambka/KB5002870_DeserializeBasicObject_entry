using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated
{
	// Token: 0x0200010E RID: 270
	internal class NativeFileActivity : BaseSlapiEvent
	{
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0008F900 File Offset: 0x0008DB00
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x0008F908 File Offset: 0x0008DB08
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileActivity { get; private set; }

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x0008F911 File Offset: 0x0008DB11
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x0008F919 File Offset: 0x0008DB19
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Succeeded { get; private set; }

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x0008F922 File Offset: 0x0008DB22
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x0008F92A File Offset: 0x0008DB2A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string SiteId { get; private set; }

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x0008F933 File Offset: 0x0008DB33
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x0008F93B File Offset: 0x0008DB3B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string WebTemplateId { get; private set; }

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x0008F944 File Offset: 0x0008DB44
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x0008F94C File Offset: 0x0008DB4C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserKey { get; private set; }

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x0008F955 File Offset: 0x0008DB55
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x0008F95D File Offset: 0x0008DB5D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UserAgent { get; private set; }

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x0008F966 File Offset: 0x0008DB66
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x0008F96E File Offset: 0x0008DB6E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DocId { get; private set; }

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x0008F977 File Offset: 0x0008DB77
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x0008F97F File Offset: 0x0008DB7F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileExt { get; private set; }

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x0008F988 File Offset: 0x0008DB88
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0008F990 File Offset: 0x0008DB90
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string GuidParentId { get; private set; }

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x0008F999 File Offset: 0x0008DB99
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x0008F9A1 File Offset: 0x0008DBA1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string FileSize { get; private set; }

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x0008F9AA File Offset: 0x0008DBAA
		// (set) Token: 0x06000C4E RID: 3150 RVA: 0x0008F9B2 File Offset: 0x0008DBB2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string Level { get; private set; }

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x0008F9BB File Offset: 0x0008DBBB
		// (set) Token: 0x06000C50 RID: 3152 RVA: 0x0008F9C3 File Offset: 0x0008DBC3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IsDir { get; private set; }

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06000C51 RID: 3153 RVA: 0x0008F9CC File Offset: 0x0008DBCC
		// (set) Token: 0x06000C52 RID: 3154 RVA: 0x0008F9D4 File Offset: 0x0008DBD4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DocFetchType { get; private set; }

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06000C53 RID: 3155 RVA: 0x0008F9DD File Offset: 0x0008DBDD
		// (set) Token: 0x06000C54 RID: 3156 RVA: 0x0008F9E5 File Offset: 0x0008DBE5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string PutFlags { get; private set; }

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x0008F9EE File Offset: 0x0008DBEE
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0008F9F6 File Offset: 0x0008DBF6
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DeleteOp { get; private set; }

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x0008F9FF File Offset: 0x0008DBFF
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x0008FA07 File Offset: 0x0008DC07
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string DelFlags { get; private set; }

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x0008FA10 File Offset: 0x0008DC10
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x0008FA18 File Offset: 0x0008DC18
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string MoveFlags { get; private set; }

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06000C5B RID: 3163 RVA: 0x0008FA21 File Offset: 0x0008DC21
		// (set) Token: 0x06000C5C RID: 3164 RVA: 0x0008FA29 File Offset: 0x0008DC29
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string ReturnFlags { get; private set; }

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000C5D RID: 3165 RVA: 0x0008FA32 File Offset: 0x0008DC32
		// (set) Token: 0x06000C5E RID: 3166 RVA: 0x0008FA3A File Offset: 0x0008DC3A
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string OldUrlAttachmentFlag { get; private set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x0008FA43 File Offset: 0x0008DC43
		// (set) Token: 0x06000C60 RID: 3168 RVA: 0x0008FA4B File Offset: 0x0008DC4B
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string NewUrlAttachmentFlag { get; private set; }

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x0008FA54 File Offset: 0x0008DC54
		// (set) Token: 0x06000C62 RID: 3170 RVA: 0x0008FA5C File Offset: 0x0008DC5C
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string HasWebParts { get; private set; }

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x0008FA65 File Offset: 0x0008DC65
		// (set) Token: 0x06000C64 RID: 3172 RVA: 0x0008FA6D File Offset: 0x0008DC6D
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UrlIsSuggestion { get; private set; }

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x0008FA76 File Offset: 0x0008DC76
		// (set) Token: 0x06000C66 RID: 3174 RVA: 0x0008FA7E File Offset: 0x0008DC7E
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IsCopy { get; private set; }

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x0008FA87 File Offset: 0x0008DC87
		// (set) Token: 0x06000C68 RID: 3176 RVA: 0x0008FA8F File Offset: 0x0008DC8F
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string InSameFolder { get; private set; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0008FA98 File Offset: 0x0008DC98
		// (set) Token: 0x06000C6A RID: 3178 RVA: 0x0008FAA0 File Offset: 0x0008DCA0
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IsFetchDocInfo { get; private set; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x0008FAA9 File Offset: 0x0008DCA9
		// (set) Token: 0x06000C6C RID: 3180 RVA: 0x0008FAB1 File Offset: 0x0008DCB1
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string UrlIsAttachment { get; private set; }

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x0008FABA File Offset: 0x0008DCBA
		// (set) Token: 0x06000C6E RID: 3182 RVA: 0x0008FAC2 File Offset: 0x0008DCC2
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string InDocLibrary { get; private set; }

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x0008FACB File Offset: 0x0008DCCB
		// (set) Token: 0x06000C70 RID: 3184 RVA: 0x0008FAD3 File Offset: 0x0008DCD3
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.None)]
		public string IsCurrent { get; private set; }

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x0008FADC File Offset: 0x0008DCDC
		// (set) Token: 0x06000C72 RID: 3186 RVA: 0x0008FAE4 File Offset: 0x0008DCE4
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string NativeUserLogin { get; private set; }

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000C73 RID: 3187 RVA: 0x0008FAED File Offset: 0x0008DCED
		// (set) Token: 0x06000C74 RID: 3188 RVA: 0x0008FAF5 File Offset: 0x0008DCF5
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string UserAddress { get; private set; }

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x0008FAFE File Offset: 0x0008DCFE
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x0008FB06 File Offset: 0x0008DD06
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string FileName { get; private set; }

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x0008FB0F File Offset: 0x0008DD0F
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x0008FB17 File Offset: 0x0008DD17
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string DirName { get; private set; }

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x0008FB20 File Offset: 0x0008DD20
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x0008FB28 File Offset: 0x0008DD28
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string Url { get; private set; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x0008FB31 File Offset: 0x0008DD31
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x0008FB39 File Offset: 0x0008DD39
		[LoggingField(DisableCamelCase = true, ScrubMode = ScrubMode.Hash)]
		public string NewUrl { get; private set; }

		// Token: 0x06000C7D RID: 3197 RVA: 0x0008FB44 File Offset: 0x0008DD44
		public NativeFileActivity(SPLogEventUsageEntry entry)
			: base(entry)
		{
			object obj;
			if (entry.CustomProperties.TryGetValue("FileActivity", out obj))
			{
				this.FileActivity = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Succeeded", out obj))
			{
				this.Succeeded = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("SiteId", out obj))
			{
				this.SiteId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("WebTemplateId", out obj))
			{
				this.WebTemplateId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserKey", out obj))
			{
				this.UserKey = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAgent", out obj))
			{
				this.UserAgent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DocId", out obj))
			{
				this.DocId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileExt", out obj))
			{
				this.FileExt = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("GuidParentId", out obj))
			{
				this.GuidParentId = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileSize", out obj))
			{
				this.FileSize = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Level", out obj))
			{
				this.Level = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsDir", out obj))
			{
				this.IsDir = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DocFetchType", out obj))
			{
				this.DocFetchType = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("PutFlags", out obj))
			{
				this.PutFlags = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DeleteOp", out obj))
			{
				this.DeleteOp = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DelFlags", out obj))
			{
				this.DelFlags = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("MoveFlags", out obj))
			{
				this.MoveFlags = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("ReturnFlags", out obj))
			{
				this.ReturnFlags = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("OldUrlAttachmentFlag", out obj))
			{
				this.OldUrlAttachmentFlag = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NewUrlAttachmentFlag", out obj))
			{
				this.NewUrlAttachmentFlag = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("HasWebParts", out obj))
			{
				this.HasWebParts = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UrlIsSuggestion", out obj))
			{
				this.UrlIsSuggestion = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsCopy", out obj))
			{
				this.IsCopy = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("InSameFolder", out obj))
			{
				this.InSameFolder = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsFetchDocInfo", out obj))
			{
				this.IsFetchDocInfo = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UrlIsAttachment", out obj))
			{
				this.UrlIsAttachment = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("InDocLibrary", out obj))
			{
				this.InDocLibrary = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("IsCurrent", out obj))
			{
				this.IsCurrent = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NativeUserLogin", out obj))
			{
				this.NativeUserLogin = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("UserAddress", out obj))
			{
				this.UserAddress = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("FileName", out obj))
			{
				this.FileName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("DirName", out obj))
			{
				this.DirName = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("Url", out obj))
			{
				this.Url = obj as string;
			}
			if (entry.CustomProperties.TryGetValue("NewUrl", out obj))
			{
				this.NewUrl = obj as string;
			}
		}
	}
}
