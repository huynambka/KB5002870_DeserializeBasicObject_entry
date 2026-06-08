using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[ClientCallableType(Name = "SpotlightResultCode", ServerTypeId = "467a3c1c-934b-4d8b-a493-890a3b8d1ca2", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal enum SPSpotlightResultCode
{
	Success,
	FolderDoesNotExist,
	ItemDoesNotExist,
	TooManyItems,
	ItemNotInSpotlight,
	InvalidArgument,
	ServerError
}
