using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.ClientSideComponent;

[ClientCallableType(ServerTypeId = "8D9B097F-5E8C-4B6D-95D3-924B96FF21C0", ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
public enum SPExtensionType
{
	Unknown,
	FieldCustomizer,
	ApplicationCustomizer,
	ListViewCommandSet
}
