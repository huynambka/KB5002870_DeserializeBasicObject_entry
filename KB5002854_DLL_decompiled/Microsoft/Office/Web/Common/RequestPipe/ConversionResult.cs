namespace Microsoft.Office.Web.Common.RequestPipe;

public enum ConversionResult
{
	Success = 0,
	InProgress = 65537,
	ServiceBusy = 65538,
	Unused = 65539,
	NoManagerAvailable = 65540,
	ManagerDoesNotSupportThisRequest = 65541,
	CantFindSourceDocument = 65542,
	WorkerException = 65543,
	WorkerCrashed = 65544,
	WorkerHung = 65545,
	DocumentFileExtensionDisabled = 65546,
	UnknownResponse = 65547,
	UnknownError = 65548,
	FirstServerResult = 131072
}
