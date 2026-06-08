using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication
{
	// Token: 0x02000386 RID: 902
	internal interface IApplicationDelegationTable
	{
		// Token: 0x06002AA5 RID: 10917
		SPApplicationDelegation CreateOrUpdateDelegation(SPApplicationDelegationCreationParameters creationParameters);

		// Token: 0x06002AA6 RID: 10918
		List<SPApplicationDelegation> LookupDelegations(SPApplicationDelegationLookupKey lookupKey);

		// Token: 0x06002AA7 RID: 10919
		void DeleteDelegation(SPApplicationDelegationLookupKey lookupKey);
	}
}
