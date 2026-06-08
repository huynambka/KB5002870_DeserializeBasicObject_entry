using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(IsBeta = true, ValueObject = true, ServerTypeId = "3FE76F3E-CABD-4AA2-8091-D0345E2EAC74", ClientLibraryTargets = ClientLibraryTargets.RESTful)]
internal class ShareLinkRequest
{
	[ClientCallableProperty(Name = "peoplePickerInput")]
	public string PeoplePickerInput { get; set; }

	[ClientCallableProperty(Name = "linkKind")]
	public SharingLinkKind LinkKind { get; set; }

	[ClientCallableProperty(Name = "createLink")]
	public bool CreateLink { get; set; }

	[ClientCallableProperty(Name = "emailData")]
	public EmailData EmailData { get; set; }

	[ClientCallableProperty(Name = "expiration")]
	public string Expiration { get; set; }

	[ClientCallableProperty(Name = "settings")]
	public ShareLinkSettings Settings { get; set; }
}
