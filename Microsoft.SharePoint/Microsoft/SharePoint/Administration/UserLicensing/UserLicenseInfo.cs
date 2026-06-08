using System;

namespace Microsoft.SharePoint.Administration.UserLicensing
{
	// Token: 0x020026F3 RID: 9971
	internal class UserLicenseInfo : SPAutoSerializingObject
	{
		// Token: 0x06018016 RID: 98326 RVA: 0x00914696 File Offset: 0x00912896
		public UserLicenseInfo()
		{
		}

		// Token: 0x06018017 RID: 98327 RVA: 0x009146B0 File Offset: 0x009128B0
		internal UserLicenseInfo(Guid id, bool visible, string[] entities)
		{
			this.Id = id;
			this.Visible = visible;
			this.Entities = entities;
		}

		// Token: 0x170073F4 RID: 29684
		// (get) Token: 0x06018018 RID: 98328 RVA: 0x009146DF File Offset: 0x009128DF
		// (set) Token: 0x06018019 RID: 98329 RVA: 0x009146E7 File Offset: 0x009128E7
		public Guid Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
			}
		}

		// Token: 0x170073F5 RID: 29685
		// (get) Token: 0x0601801A RID: 98330 RVA: 0x009146F0 File Offset: 0x009128F0
		// (set) Token: 0x0601801B RID: 98331 RVA: 0x009146F8 File Offset: 0x009128F8
		public bool Visible
		{
			get
			{
				return this.m_visible;
			}
			set
			{
				this.m_visible = value;
			}
		}

		// Token: 0x170073F6 RID: 29686
		// (get) Token: 0x0601801C RID: 98332 RVA: 0x00914701 File Offset: 0x00912901
		// (set) Token: 0x0601801D RID: 98333 RVA: 0x00914709 File Offset: 0x00912909
		public string[] Entities { get; set; }

		// Token: 0x0400F4A1 RID: 62625
		[Persisted]
		private Guid m_id = Guid.Empty;

		// Token: 0x0400F4A2 RID: 62626
		[Persisted]
		private bool m_visible = true;
	}
}
