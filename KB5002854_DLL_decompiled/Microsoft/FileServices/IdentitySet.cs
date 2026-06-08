using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint.Client;

namespace Microsoft.FileServices;

[ClientCallableType(ManagedClientNamespace = "oneDrive", ScriptClientNamespace = "oneDrive", Name = "identitySet", RequiredRight = ResourceRight.None, ServerTypeId = "73B497AE-3606-4381-814B-4353F21FA1E6", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class IdentitySet
{
	[ClientCallableProperty(Name = "user", RequiredRight = ResourceRight.None, SetProperty = false)]
	public Identity User { get; internal set; }

	[ClientCallableProperty(Name = "group", RequiredRight = ResourceRight.None, SetProperty = false)]
	public Identity Group { get; internal set; }

	[ClientCallableProperty(Name = "application", RequiredRight = ResourceRight.None, SetProperty = false)]
	public Identity Application { get; internal set; }

	public IdentitySet()
	{
	}

	public IdentitySet(ISPUserWrapper user)
	{
		Identity identity = new Identity
		{
			Email = user.Email,
			Id = user.Id,
			Name = user.Name
		};
		if (user.IsDomainGroup)
		{
			Group = identity;
		}
		else
		{
			User = identity;
		}
	}
}
