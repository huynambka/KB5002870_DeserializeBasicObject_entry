using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ApplicationPages.ClientPickerQuery;

[ClientCallableType(Name = "PeoplePickerQuerySettings", ServerTypeId = "{836910B9-5DD8-4CDB-9863-4E7154DE92D2}", ValueObject = true, IsBeta = true)]
public sealed class PeoplePickerQuerySettings
{
	[ClientCallable]
	public bool ExcludeAllUsersOnTenantClaim { get; set; }

	[ClientCallable]
	public bool IsSharing { get; set; }
}
