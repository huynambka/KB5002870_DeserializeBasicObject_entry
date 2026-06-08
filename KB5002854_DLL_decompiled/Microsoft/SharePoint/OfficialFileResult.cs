using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[SubsetCallableType]
public enum OfficialFileResult
{
	Success,
	MoreInformation,
	InvalidConfiguration,
	NotFound,
	FileRejected,
	FileCheckedOut,
	UnknownError,
	InvalidArgument,
	InvalidRouterConfiguration,
	InvalidUser,
	FileMoveFailed,
	FileDeleteAccessDenied,
	ReplaceLinkFailed,
	RepositoryNotFound,
	FileExists
}
