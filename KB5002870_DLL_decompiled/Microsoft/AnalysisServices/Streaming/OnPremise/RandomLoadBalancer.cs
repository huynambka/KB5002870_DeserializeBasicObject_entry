using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public class RandomLoadBalancer : LoadBalancer
{
	private ThreadLocal<Random> localRandom;

	private Random Random => localRandom.Value;

	public RandomLoadBalancer()
	{
		localRandom = new ThreadLocal<Random>(() => new Random(Guid.NewGuid().GetHashCode()));
	}

	public override LoadBalancedOperation BeginOperation(OperationRequirements requirements, IEnumerable<Server> availableServers)
	{
		Server[] array = availableServers.Where((Server server) => server.MeetsRequirements(requirements)).ToArray();
		return new LoadBalancedOperation(array[Random.Next(array.Length)]);
	}

	public override LoadBalancedOperation BeginOperation(OperationRequirements requirements, IEnumerable<Server> availableServers, Server preferredServer)
	{
		if (preferredServer.MeetsRequirements(requirements))
		{
			return new LoadBalancedOperation(preferredServer);
		}
		return BeginOperation(requirements, availableServers);
	}
}
