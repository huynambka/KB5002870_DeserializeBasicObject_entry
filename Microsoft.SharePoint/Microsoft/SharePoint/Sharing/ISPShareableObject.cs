using System;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x0200143C RID: 5180
	internal interface ISPShareableObject
	{
		// Token: 0x17003F26 RID: 16166
		// (get) Token: 0x0600CFDB RID: 53211
		SPWeb Web { get; }

		// Token: 0x17003F27 RID: 16167
		// (get) Token: 0x0600CFDC RID: 53212
		Guid UniqueId { get; }

		// Token: 0x17003F28 RID: 16168
		// (get) Token: 0x0600CFDD RID: 53213
		string ProgID { get; }

		// Token: 0x17003F29 RID: 16169
		// (get) Token: 0x0600CFDE RID: 53214
		SPSecurableObject Securable { get; }
	}
}
