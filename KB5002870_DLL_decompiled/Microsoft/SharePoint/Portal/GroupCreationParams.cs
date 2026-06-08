using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Portal;

[ClientCallableType(ServerTypeId = "{5BF34645-A2DF-4FE2-8D91-934E87CCA066}", ValueObject = true, IsBeta = true)]
public class GroupCreationParams
{
	[ClientCallable]
	public string Description { get; set; }

	[ClientCallable]
	public string[] Owners { get; set; }

	[ClientCallable]
	public string[] CreationOptions { get; set; }

	[ClientCallable]
	public string Classification { get; set; }
}
