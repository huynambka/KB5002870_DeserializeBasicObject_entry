namespace Microsoft.AnalysisServices.Streaming.Azure;

public interface IBIAzureOperationResult
{
	bool Success { get; }

	int Id { get; }

	string Message { get; }
}
