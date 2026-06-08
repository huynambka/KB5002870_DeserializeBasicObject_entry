using Microsoft.SharePoint.Client;

namespace Microsoft.Office.TranslationServices;

[ClientCallableType(ServerTypeId = "32C17974-D390-4104-81E4-BCFB1B98BADC", ValueObject = true)]
public enum TranslationResult
{
	UnknownFailure = -1,
	Succeeded,
	InputFileNotFound,
	UnauthorizedAccessToInputFile,
	InputFileUserTokenExpired,
	UnauthorizedAccessToOutputFile,
	OutputFileUserTokenExpired,
	InputFileReadError,
	OutputFileWriteError,
	NotAssignedToWorker,
	WorkerFailed,
	Timeout,
	SyncTranslationLimitExceeded,
	SyncTranslationDisabled,
	OutputFileReadOnly,
	InputFileTooLarge,
	InputFileTooLong,
	InputFileCorrupt,
	InputFileIRMProtected,
	InputFileEncrypted,
	InputFileTypeBlocked,
	InputFileTypeNotSupported,
	InputFileHasActiveXControls,
	InputFileCannotBeTranslated,
	TranslationServiceUnavailable
}
