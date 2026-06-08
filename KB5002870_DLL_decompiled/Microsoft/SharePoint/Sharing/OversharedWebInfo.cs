using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "0fc442df-ffc5-4657-b790-694093b9bf73", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class OversharedWebInfo
{
	[ClientCallableProperty(Name = "hasUniqueRoleAssignmentsForList")]
	public bool HasUniqueRoleAssignmentsForList { get; set; }

	[ClientCallableProperty(Name = "principals")]
	public List<Principal> Principals { get; set; }
}
