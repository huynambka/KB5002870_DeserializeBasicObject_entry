namespace Microsoft.Office.CompliancePolicy.PolicySync.FileSync.Client;

internal enum ProcessingStage
{
	RequestReceived,
	GetMessageHandler,
	BuildUrl,
	InvokeAsyncRetries,
	AsyncRetryAttempt,
	SendingResponse
}
