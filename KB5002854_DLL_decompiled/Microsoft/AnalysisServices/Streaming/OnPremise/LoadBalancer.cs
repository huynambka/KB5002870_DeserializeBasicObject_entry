using System;
using System.Collections.Generic;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public abstract class LoadBalancer
{
	public abstract LoadBalancedOperation BeginOperation(OperationRequirements requirements, IEnumerable<Server> availableServers);

	public abstract LoadBalancedOperation BeginOperation(OperationRequirements requirements, IEnumerable<Server> availableServers, Server preferredServer);

	internal static LoadBalancedOperation GetLoadBalancedOperation(OperationRequirements requirements)
	{
		return GetLoadBalancedOperation(() => ServerPool.LoadBalancer.BeginOperation(requirements, ServerPool.GetAvailableServers()));
	}

	internal static LoadBalancedOperation GetLoadBalancedOperation(Server preferredServer, OperationRequirements requirements)
	{
		return GetLoadBalancedOperation(() => ServerPool.LoadBalancer.BeginOperation(requirements, ServerPool.GetAvailableServers(), preferredServer));
	}

	private static LoadBalancedOperation GetLoadBalancedOperation(Func<LoadBalancedOperation> onBegin)
	{
		Queue<Exception> queue = new Queue<Exception>();
		int num = 0;
		do
		{
			LoadBalancedOperation loadBalancedOperation = null;
			if (Operation.Current.UtcTimeout.HasValue)
			{
				DateTime utcNow = DateTime.UtcNow;
				DateTime? utcTimeout = Operation.Current.UtcTimeout;
				if (utcNow >= utcTimeout)
				{
					throw new TimeoutException();
				}
			}
			try
			{
				loadBalancedOperation = onBegin();
				return loadBalancedOperation;
			}
			catch (ServerNotFoundException)
			{
				throw;
			}
			catch (Exception item)
			{
				queue.Enqueue(item);
				if (loadBalancedOperation != null)
				{
					loadBalancedOperation.Dispose();
					loadBalancedOperation = null;
				}
			}
			if (num % 10 == 9)
			{
				ServerPool.Diagnostics.LogMessage(TraceLevel.Monitorable, "Potential infinite loop in load balancer ({0} retries).", num);
			}
			num++;
		}
		while (!Operation.Current.Retries.HasValue || Operation.Current.Retries > num);
		throw new ExceededRetriesException(queue);
	}
}
