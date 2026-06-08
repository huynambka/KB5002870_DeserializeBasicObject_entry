using System.Collections.Generic;

namespace Microsoft.SharePoint.MobileMessage;

internal class AccountComparer : IEqualityComparer<SPMobileMessagingAccount>
{
	bool IEqualityComparer<SPMobileMessagingAccount>.Equals(SPMobileMessagingAccount accountX, SPMobileMessagingAccount accountY)
	{
		return string.Compare(accountX.ServiceUrl, accountY.ServiceUrl, ignoreCase: true) == 0;
	}

	int IEqualityComparer<SPMobileMessagingAccount>.GetHashCode(SPMobileMessagingAccount account)
	{
		return account.ServiceUrl.GetHashCode();
	}
}
