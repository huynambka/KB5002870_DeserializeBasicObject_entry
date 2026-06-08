using System;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.UserActions
{
	// Token: 0x02001F25 RID: 7973
	internal class SPUserActionInformation
	{
		// Token: 0x06013C27 RID: 80935 RVA: 0x007AA2A8 File Offset: 0x007A84A8
		internal SPUserActionInformation()
		{
		}

		// Token: 0x06013C28 RID: 80936 RVA: 0x007AA2B0 File Offset: 0x007A84B0
		internal SPUserActionInformation(SPUser user)
		{
			this.User = SPPrincipalInfo.CreateFromSPUser(user);
		}

		// Token: 0x17005F62 RID: 24418
		// (get) Token: 0x06013C29 RID: 80937 RVA: 0x007AA2C4 File Offset: 0x007A84C4
		// (set) Token: 0x06013C2A RID: 80938 RVA: 0x007AA2CC File Offset: 0x007A84CC
		internal Guid DocId { get; set; }

		// Token: 0x17005F63 RID: 24419
		// (get) Token: 0x06013C2B RID: 80939 RVA: 0x007AA2D5 File Offset: 0x007A84D5
		// (set) Token: 0x06013C2C RID: 80940 RVA: 0x007AA2DD File Offset: 0x007A84DD
		internal SPUserActionEntityType EntityType { get; set; }

		// Token: 0x17005F64 RID: 24420
		// (get) Token: 0x06013C2D RID: 80941 RVA: 0x007AA2E6 File Offset: 0x007A84E6
		// (set) Token: 0x06013C2E RID: 80942 RVA: 0x007AA2EE File Offset: 0x007A84EE
		internal int EntityId { get; set; }

		// Token: 0x17005F65 RID: 24421
		// (get) Token: 0x06013C2F RID: 80943 RVA: 0x007AA2F7 File Offset: 0x007A84F7
		// (set) Token: 0x06013C30 RID: 80944 RVA: 0x007AA2FF File Offset: 0x007A84FF
		internal SPUserActionType Type { get; set; }

		// Token: 0x17005F66 RID: 24422
		// (get) Token: 0x06013C31 RID: 80945 RVA: 0x007AA308 File Offset: 0x007A8508
		// (set) Token: 0x06013C32 RID: 80946 RVA: 0x007AA310 File Offset: 0x007A8510
		internal DateTime Time { get; set; }

		// Token: 0x17005F67 RID: 24423
		// (get) Token: 0x06013C33 RID: 80947 RVA: 0x007AA319 File Offset: 0x007A8519
		// (set) Token: 0x06013C34 RID: 80948 RVA: 0x007AA321 File Offset: 0x007A8521
		internal SPPrincipalInfo User { get; set; }
	}
}
