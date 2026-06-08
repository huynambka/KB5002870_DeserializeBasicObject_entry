using System;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001E50 RID: 7760
	internal class RecipientInternal
	{
		// Token: 0x060132B6 RID: 78518 RVA: 0x0075E194 File Offset: 0x0075C394
		internal RecipientInternal()
		{
			this.Email = null;
			this.Alias = null;
			this.ObjectId = null;
			this.Provider = null;
		}

		// Token: 0x060132B7 RID: 78519 RVA: 0x0075E1B8 File Offset: 0x0075C3B8
		internal RecipientInternal(Recipient recipient)
		{
			this.Email = recipient.Email;
			this.Alias = recipient.Alias;
			this.ObjectId = recipient.ObjectId;
			this.Provider = null;
		}

		// Token: 0x17005CA8 RID: 23720
		// (get) Token: 0x060132B8 RID: 78520 RVA: 0x0075E1EB File Offset: 0x0075C3EB
		// (set) Token: 0x060132B9 RID: 78521 RVA: 0x0075E1F3 File Offset: 0x0075C3F3
		public string Email { get; set; }

		// Token: 0x17005CA9 RID: 23721
		// (get) Token: 0x060132BA RID: 78522 RVA: 0x0075E1FC File Offset: 0x0075C3FC
		// (set) Token: 0x060132BB RID: 78523 RVA: 0x0075E204 File Offset: 0x0075C404
		public string Alias { get; set; }

		// Token: 0x17005CAA RID: 23722
		// (get) Token: 0x060132BC RID: 78524 RVA: 0x0075E20D File Offset: 0x0075C40D
		// (set) Token: 0x060132BD RID: 78525 RVA: 0x0075E215 File Offset: 0x0075C415
		public string ObjectId { get; set; }

		// Token: 0x17005CAB RID: 23723
		// (get) Token: 0x060132BE RID: 78526 RVA: 0x0075E21E File Offset: 0x0075C41E
		// (set) Token: 0x060132BF RID: 78527 RVA: 0x0075E226 File Offset: 0x0075C426
		public string Provider { get; set; }
	}
}
