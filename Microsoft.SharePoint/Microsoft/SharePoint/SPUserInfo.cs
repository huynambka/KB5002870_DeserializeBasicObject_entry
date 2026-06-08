using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020016E0 RID: 5856
	public struct SPUserInfo
	{
		// Token: 0x04009571 RID: 38257
		public string LoginName;

		// Token: 0x04009572 RID: 38258
		public string Name;

		// Token: 0x04009573 RID: 38259
		public string Email;

		// Token: 0x04009574 RID: 38260
		public string Notes;

		// Token: 0x04009575 RID: 38261
		internal bool IsExternalUser;

		// Token: 0x04009576 RID: 38262
		internal string OtherMails;
	}
}
