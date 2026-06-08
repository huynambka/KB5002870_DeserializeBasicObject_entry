using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType]
internal enum RemoveItemsFromSharedWithMeViewErrorCode
{
	Success = 0,
	InvalidListItem = -1,
	InvalidItemSharing = -2,
	UnableToRemoveItem = -3
}
