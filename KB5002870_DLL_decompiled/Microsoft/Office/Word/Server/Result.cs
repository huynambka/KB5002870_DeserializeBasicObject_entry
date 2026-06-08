namespace Microsoft.Office.Word.Server;

public enum Result
{
	UnknownFailure = -1,
	NotFailed,
	FileNotFoundInSharepointLibrary,
	InsufficientPermissionsOnDownload,
	UserTokenExpiredBeforeDownload,
	InsufficientPermissionsOnUpload,
	UserTokenExpiredBeforeUpload,
	InputFileCouldNotBeDownloaded,
	ConvertedFileCouldNotBeUploaded,
	ItemNotAssignedToWorker,
	ItemAssignedWorkerDied,
	ItemExceededMaxConversionTime,
	ItemExceededMaxSyncConversion,
	SyncConversionNotAllowed,
	OutputFileReadOnly
}
