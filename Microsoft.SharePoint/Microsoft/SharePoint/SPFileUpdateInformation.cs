using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001436 RID: 5174
	internal class SPFileUpdateInformation
	{
		// Token: 0x17003F0B RID: 16139
		// (get) Token: 0x0600CFA2 RID: 53154 RVA: 0x0052B126 File Offset: 0x00529326
		// (set) Token: 0x0600CFA3 RID: 53155 RVA: 0x0052B12E File Offset: 0x0052932E
		internal bool MigrationSemantics { get; set; }

		// Token: 0x17003F0C RID: 16140
		// (get) Token: 0x0600CFA4 RID: 53156 RVA: 0x0052B137 File Offset: 0x00529337
		// (set) Token: 0x0600CFA5 RID: 53157 RVA: 0x0052B13F File Offset: 0x0052933F
		internal bool SystemUpdate { get; set; }

		// Token: 0x17003F0D RID: 16141
		// (get) Token: 0x0600CFA6 RID: 53158 RVA: 0x0052B148 File Offset: 0x00529348
		// (set) Token: 0x0600CFA7 RID: 53159 RVA: 0x0052B150 File Offset: 0x00529350
		internal bool UseIncomingLastModifiedTime { get; set; }

		// Token: 0x17003F0E RID: 16142
		// (get) Token: 0x0600CFA8 RID: 53160 RVA: 0x0052B159 File Offset: 0x00529359
		// (set) Token: 0x0600CFA9 RID: 53161 RVA: 0x0052B161 File Offset: 0x00529361
		internal bool UseIncomingCreatedTime { get; set; }

		// Token: 0x17003F0F RID: 16143
		// (get) Token: 0x0600CFAA RID: 53162 RVA: 0x0052B16A File Offset: 0x0052936A
		// (set) Token: 0x0600CFAB RID: 53163 RVA: 0x0052B172 File Offset: 0x00529372
		internal string MatchingETag { get; set; }

		// Token: 0x17003F10 RID: 16144
		// (get) Token: 0x0600CFAC RID: 53164 RVA: 0x0052B17B File Offset: 0x0052937B
		// (set) Token: 0x0600CFAD RID: 53165 RVA: 0x0052B183 File Offset: 0x00529383
		internal string CheckLockId { get; set; }

		// Token: 0x17003F11 RID: 16145
		// (get) Token: 0x0600CFAE RID: 53166 RVA: 0x0052B18C File Offset: 0x0052938C
		// (set) Token: 0x0600CFAF RID: 53167 RVA: 0x0052B194 File Offset: 0x00529394
		internal Guid OriginatorId { get; set; }

		// Token: 0x17003F12 RID: 16146
		// (get) Token: 0x0600CFB0 RID: 53168 RVA: 0x0052B19D File Offset: 0x0052939D
		// (set) Token: 0x0600CFB1 RID: 53169 RVA: 0x0052B1A5 File Offset: 0x005293A5
		internal bool IncrementItemVersion { get; set; }

		// Token: 0x17003F13 RID: 16147
		// (get) Token: 0x0600CFB2 RID: 53170 RVA: 0x0052B1AE File Offset: 0x005293AE
		// (set) Token: 0x0600CFB3 RID: 53171 RVA: 0x0052B1B6 File Offset: 0x005293B6
		internal bool UpdateNoVersion { get; set; }

		// Token: 0x0600CFB4 RID: 53172 RVA: 0x0052B1C0 File Offset: 0x005293C0
		internal SPFileUpdateInformation()
		{
			this.MigrationSemantics = false;
			this.SystemUpdate = false;
			this.UseIncomingLastModifiedTime = false;
			this.UseIncomingCreatedTime = false;
			this.MatchingETag = null;
			this.CheckLockId = null;
			this.OriginatorId = default(Guid);
			this.IncrementItemVersion = true;
			this.UpdateNoVersion = false;
		}
	}
}
