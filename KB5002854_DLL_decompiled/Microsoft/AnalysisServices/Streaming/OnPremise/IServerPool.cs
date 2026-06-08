using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Streaming.OnPremise.Tasks;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

internal interface IServerPool : IBaseServerPool, IDisposable
{
	Scheduler TaskScheduler { get; }

	IEnumerable<Server> GetAvailableServers();

	IConnection CreateConnection(Guid imageId);

	IConnection CreateConnection(Guid imageId, Func<Allocation> allocationFactory);
}
