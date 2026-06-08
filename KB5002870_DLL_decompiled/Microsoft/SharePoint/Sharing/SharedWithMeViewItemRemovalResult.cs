using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing;

[ClientCallableType(ServerTypeId = "{418572c1-2347-4190-90bd-30a19a251c11}", ValueObject = true)]
internal class SharedWithMeViewItemRemovalResult
{
	[ClientCallableProperty(SetProperty = false)]
	internal bool Success { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal string ErrorMessage { get; private set; }

	[ClientCallableProperty(SetProperty = false)]
	internal RemoveItemsFromSharedWithMeViewErrorCode ErrorCode { get; private set; }

	internal SharedWithMeViewItemRemovalResult()
	{
		Success = true;
		ErrorMessage = null;
		ErrorCode = RemoveItemsFromSharedWithMeViewErrorCode.Success;
	}

	internal SharedWithMeViewItemRemovalResult(string errorMessage, RemoveItemsFromSharedWithMeViewErrorCode errorCode)
	{
		Success = false;
		ErrorMessage = errorMessage;
		ErrorCode = errorCode;
	}
}
