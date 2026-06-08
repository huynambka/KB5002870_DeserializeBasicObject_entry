using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.MobileMessage
{
	// Token: 0x0200157C RID: 5500
	internal class AccountComparer : IEqualityComparer<SPMobileMessagingAccount>
	{
		// Token: 0x0600E0D7 RID: 57559 RVA: 0x0058BD1E File Offset: 0x00589F1E
		bool IEqualityComparer<SPMobileMessagingAccount>.Equals(SPMobileMessagingAccount accountX, SPMobileMessagingAccount accountY)
		{
			return string.Compare(accountX.ServiceUrl, accountY.ServiceUrl, true) == 0;
		}

		// Token: 0x0600E0D8 RID: 57560 RVA: 0x0058BD35 File Offset: 0x00589F35
		int IEqualityComparer<SPMobileMessagingAccount>.GetHashCode(SPMobileMessagingAccount account)
		{
			return account.ServiceUrl.GetHashCode();
		}
	}
}
