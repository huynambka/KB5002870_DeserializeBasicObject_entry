using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.SearchCore.Services;

namespace Microsoft.Ceres.SearchCore.JournalShipper;

internal interface IJournalShipperWorker : IWorkerManaged, IWorker
{
	ReadBufferWrapper ReadBufferWrapper { get; }

	string TargetName { get; }

	void UpdateProgress(UniqueGeneration generation);

	void PerfonInstanceSet(long lag);

	void RequestGeneration(GenerationId generation);
}
