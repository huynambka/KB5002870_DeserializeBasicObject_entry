namespace Microsoft.Office.Server.Search.DelveEmbed;

internal enum DelveEmbedErrorCode
{
	InvalidRequest = 400000,
	IncorrectApiVersionFormat = 400001,
	InvalidItemURL = 400002,
	InvalidWACItemURL = 400003,
	URLNotFoundInDelveEmbedRequest = 400004,
	HeaderParseError = 400005,
	UserIsNotAuthorized = 401000,
	UserIsNotAuthorizedToAccessThisContent = 401001,
	ItemNotFound = 404000,
	ContentToEmbedNotFound = 404001,
	VideoNotAvailableForTheClient = 404002,
	UnsupportedVersionRequested = 406000,
	UnSupportedDelveEmbedContentRequested = 406001,
	EmbedNotGeneratedForUnexpectedReason = 500000,
	SearchFailed = 500001,
	SearchFailedWithNoResults = 500002,
	SearchFailedWithMappingError = 500003,
	SearchFailedWithNoResultTable = 500004,
	UnexpectedFailure = 500005
}
