using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "077C1FD2-6569-452B-862E-405EE70AC93F", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class Recipient
{
	[ClientCallableProperty(Name = "email")]
	public string Email { get; set; }

	[ClientCallableProperty(Name = "alias")]
	public string Alias { get; set; }

	[ClientCallableProperty(Name = "objectId")]
	public string ObjectId { get; set; }
}
