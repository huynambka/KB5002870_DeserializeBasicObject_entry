using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200349B RID: 13467
	internal class ContentApprovalChecker : BaseFeatureChecker
	{
		// Token: 0x0601F679 RID: 128633 RVA: 0x00ACAD94 File Offset: 0x00AC8F94
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			return list.EnableModeration;
		}

		// Token: 0x1700A1F7 RID: 41463
		// (get) Token: 0x0601F67A RID: 128634 RVA: 0x00ACAD9C File Offset: 0x00AC8F9C
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3032, "Sync on moderated library is not supported.");
			}
		}

		// Token: 0x1700A1F8 RID: 41464
		// (get) Token: 0x0601F67B RID: 128635 RVA: 0x00ACADAD File Offset: 0x00AC8FAD
		public override Exception MacBetaClientException
		{
			get
			{
				return new SyncNotConfiguredException(3019, "Sync on moderated library is not supported.");
			}
		}
	}
}
