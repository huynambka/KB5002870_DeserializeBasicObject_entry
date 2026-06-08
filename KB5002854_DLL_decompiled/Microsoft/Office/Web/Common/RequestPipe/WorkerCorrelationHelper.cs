using System;

namespace Microsoft.Office.Web.Common.RequestPipe;

public sealed class WorkerCorrelationHelper : IDisposable
{
	private CorrelationStarter _correlationStarter;

	public WorkerCorrelationHelper(ICorrelatableWorker worker)
	{
		if (worker != null && worker.CorrelationGuid != Guid.Empty)
		{
			_correlationStarter = new CorrelationStarter(worker.CorrelationGuid);
		}
	}

	public void Dispose()
	{
		if (_correlationStarter != null)
		{
			_correlationStarter.Dispose();
			_correlationStarter = null;
		}
		GC.SuppressFinalize(this);
	}
}
