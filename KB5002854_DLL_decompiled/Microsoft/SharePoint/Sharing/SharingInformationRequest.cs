using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "F66716BA-8B69-477C-8509-BAF98B4F60DE", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal sealed class SharingInformationRequest
{
	[ClientCallableProperty(Name = "maxPrincipalsToReturn")]
	public int MaxPrincipalsToReturn { get; set; }

	[ClientCallableProperty(Name = "clientSupportedFeatures")]
	public string ClientSupportedFeatures { get; set; }
}
