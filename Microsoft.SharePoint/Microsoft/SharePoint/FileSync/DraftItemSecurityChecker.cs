using System;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x0200349E RID: 13470
	internal class DraftItemSecurityChecker : BaseFeatureChecker
	{
		// Token: 0x0601F683 RID: 128643 RVA: 0x00ACAE26 File Offset: 0x00AC9026
		public override bool IsFeatureActive(SPList list, SyncClientInfo clientInfo)
		{
			return list.EnableMinorVersions && list.DraftVersionVisibility != DraftVisibilityType.Reader;
		}

		// Token: 0x1700A1FB RID: 41467
		// (get) Token: 0x0601F684 RID: 128644 RVA: 0x00ACAE3E File Offset: 0x00AC903E
		public override Exception Exception
		{
			get
			{
				return new SyncNotConfiguredException(3040, "Sync is not supported when Minor versions are enabled and Draft Item Security is set to other than 'Any user who can read items'");
			}
		}
	}
}
