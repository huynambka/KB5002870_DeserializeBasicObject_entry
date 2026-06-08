using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "b541a979-2251-4a29-84e8-4043ebd7f454", Name = "FormRenderMode", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal enum SPFormRenderMode
{
	Classic = 1,
	Modern,
	PowerApps,
	Customized
}
