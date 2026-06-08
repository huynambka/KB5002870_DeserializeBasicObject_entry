namespace Microsoft.Office.Server.ReputationModel;

internal enum SPReputationStatusCode
{
	InvalidItem_NotFound = 0,
	InvalidLikeRequest_MissingFields = 4,
	InvalidLikeRequest_UserAlreadyLiked = 3,
	InvalidListID_NotGuid = 2,
	InvalidList_NotFound = 1,
	InvalidRateRequest_InvalidRating = 6,
	InvalidRateRequest_MissingFields = 7,
	InvalidRequest_SiteReadOnly = 8,
	InvalidUnLikeRequest_UserNotFound = 5
}
