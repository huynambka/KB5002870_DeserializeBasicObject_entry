using System.Collections.Generic;

namespace Microsoft.SharePoint.Authentication;

internal interface IApplicationDelegationTable
{
	SPApplicationDelegation CreateOrUpdateDelegation(SPApplicationDelegationCreationParameters creationParameters);

	List<SPApplicationDelegation> LookupDelegations(SPApplicationDelegationLookupKey lookupKey);

	void DeleteDelegation(SPApplicationDelegationLookupKey lookupKey);
}
