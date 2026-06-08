namespace Cobalt.Server;

public sealed class RequestBatchExecutorOperationResult : InstrumentationScope.OperationResult
{
	public RequestBatch RequestBatch { get; private set; }

	public ulong ResponseBytes { get; set; }

	public RequestBatchExecutorOperationResult(RequestBatch requestBatch)
	{
		RequestBatch = requestBatch;
	}
}
