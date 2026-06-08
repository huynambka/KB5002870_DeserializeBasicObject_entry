using System;

namespace Microsoft.SharePoint
{
	// Token: 0x02001665 RID: 5733
	[Serializable]
	public abstract class SPMigrationParameters
	{
		// Token: 0x0600E8C8 RID: 59592 RVA: 0x005B1F08 File Offset: 0x005B0108
		public SPMigrationParameters()
		{
			this.EncryptionMethod = SPMigrationJobEncryptionMethod.None;
		}

		// Token: 0x17004718 RID: 18200
		// (get) Token: 0x0600E8C9 RID: 59593 RVA: 0x005B1F17 File Offset: 0x005B0117
		// (set) Token: 0x0600E8CA RID: 59594 RVA: 0x005B1F1F File Offset: 0x005B011F
		public byte[] Key { get; set; }

		// Token: 0x17004719 RID: 18201
		// (get) Token: 0x0600E8CB RID: 59595 RVA: 0x005B1F28 File Offset: 0x005B0128
		// (set) Token: 0x0600E8CC RID: 59596 RVA: 0x005B1F30 File Offset: 0x005B0130
		public SPMigrationJobEncryptionMethod EncryptionMethod { get; set; }

		// Token: 0x1700471A RID: 18202
		// (get) Token: 0x0600E8CD RID: 59597 RVA: 0x005B1F39 File Offset: 0x005B0139
		// (set) Token: 0x0600E8CE RID: 59598 RVA: 0x005B1F41 File Offset: 0x005B0141
		public int UserId { get; set; }

		// Token: 0x1700471B RID: 18203
		// (get) Token: 0x0600E8CF RID: 59599 RVA: 0x005B1F4A File Offset: 0x005B014A
		// (set) Token: 0x0600E8D0 RID: 59600 RVA: 0x005B1F52 File Offset: 0x005B0152
		public SPUserToken UserToken { get; set; }

		// Token: 0x1700471C RID: 18204
		// (get) Token: 0x0600E8D1 RID: 59601 RVA: 0x005B1F5B File Offset: 0x005B015B
		// (set) Token: 0x0600E8D2 RID: 59602 RVA: 0x005B1F63 File Offset: 0x005B0163
		public bool IsMove { get; set; }

		// Token: 0x1700471D RID: 18205
		// (get) Token: 0x0600E8D3 RID: 59603 RVA: 0x005B1F6C File Offset: 0x005B016C
		// (set) Token: 0x0600E8D4 RID: 59604 RVA: 0x005B1F74 File Offset: 0x005B0174
		public bool IsCrossGeoCopy { get; set; }
	}
}
