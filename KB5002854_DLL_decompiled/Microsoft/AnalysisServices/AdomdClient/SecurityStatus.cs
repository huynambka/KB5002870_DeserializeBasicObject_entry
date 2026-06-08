namespace Microsoft.AnalysisServices.AdomdClient;

internal enum SecurityStatus
{
	OK = 0,
	InsufficientMemory = -2146893056,
	InvalidHandle = -2146893055,
	UnsupportedFunction = -2146893054,
	ContinueNeeded = 590610,
	CompleteNeeded = 590611,
	CompleteAndContinue = 590612,
	IncompleteMessage = -2146893032,
	IncompleteCredentials = -2146893024
}
