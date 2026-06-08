using System;

namespace Microsoft.SharePoint.Activities
{
	// Token: 0x02000221 RID: 545
	internal interface ISPActivityUser
	{
		// Token: 0x170006C5 RID: 1733
		// (get) Token: 0x06001CFD RID: 7421
		string Email { get; }

		// Token: 0x170006C6 RID: 1734
		// (get) Token: 0x06001CFE RID: 7422
		string Title { get; }

		// Token: 0x170006C7 RID: 1735
		// (get) Token: 0x06001CFF RID: 7423
		string LoginName { get; }

		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x06001D00 RID: 7424
		bool IsActive { get; }

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x06001D01 RID: 7425
		bool IsShareByLinkGuestUser { get; }

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001D02 RID: 7426
		bool IsShareByEmailGuestUser { get; }

		// Token: 0x06001D03 RID: 7427
		void SetIdentity(ActivityIdentity identity);
	}
}
