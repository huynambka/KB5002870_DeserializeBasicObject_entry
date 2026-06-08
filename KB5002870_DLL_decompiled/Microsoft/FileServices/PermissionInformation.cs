using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(RequiredRight = ResourceRight.None, ServerTypeId = "A51C765C-0F5A-4F9A-A110-D614D48C339F", ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful, ValueObject = true)]
internal class PermissionInformation
{
	[ClientCallableProperty(Name = "roles", RequiredRight = ResourceRight.None)]
	public string[] Roles { get; set; }

	[ClientCallable(Name = "expirationDateTime", RequiredRight = ResourceRight.None)]
	public DateTime ExpirationDateTime { get; set; }

	[ClientCallable(Name = "grantedToIdentities", RequiredRight = ResourceRight.None)]
	public List<IdentitySet> GrantedToIdentities { get; set; }
}
