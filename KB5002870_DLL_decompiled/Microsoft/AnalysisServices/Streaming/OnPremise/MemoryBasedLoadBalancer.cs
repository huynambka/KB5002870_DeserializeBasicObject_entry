using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AnalysisServices.Streaming.Diagnostics;

namespace Microsoft.AnalysisServices.Streaming.OnPremise;

public class MemoryBasedLoadBalancer : LoadBalancer
{
	private class MemoryComparer : IComparer<Server>
	{
		public int Compare(Server x, Server y)
		{
			int num = y.Memory.AvailableLowLimit.CompareTo(x.Memory.AvailableLowLimit);
			if (num == 0)
			{
				num = y.Memory.AvailableHighLimit.CompareTo(x.Memory.AvailableHighLimit);
			}
			if (num == 0)
			{
				long value = x.Memory.AvailableLowLimit + x.Memory.Shrinkable;
				num = (y.Memory.AvailableLowLimit + y.Memory.Shrinkable).CompareTo(value);
			}
			if (num == 0)
			{
				long value2 = x.Memory.AvailableHighLimit + x.Memory.Shrinkable;
				num = (y.Memory.AvailableHighLimit + y.Memory.Shrinkable).CompareTo(value2);
			}
			return num;
		}
	}

	public override LoadBalancedOperation BeginOperation(OperationRequirements requirements, IEnumerable<Server> availableServers)
	{
		MemoryComparer comparer = new MemoryComparer();
		Server[] array = availableServers.OrderBy((Server result) => result, comparer).ToArray();
		ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "MBLB: {0} available server{1} (ordered by memory availability)", array.Length, (array.Length == 1) ? "" : "s");
		Server[] array2 = array;
		foreach (Server server in array2)
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "MBLB: --> {0} ({1})", server, server.Memory);
		}
		Server server2;
		try
		{
			server2 = array.First((Server s) => s.MeetsRequirements(requirements));
		}
		catch (InvalidOperationException innerException)
		{
			throw new ServerNotFoundException("No eligible servers meet the operation's requirements.", innerException);
		}
		return new LoadBalancedOperation(server2);
	}

	public override LoadBalancedOperation BeginOperation(OperationRequirements requirements, IEnumerable<Server> availableServers, Server preferredServer)
	{
		if (preferredServer.MeetsRequirements(requirements))
		{
			ServerPool.Diagnostics.LogMessage(TraceLevel.Verbose, "MBLB: Server meets requirements ({0}): {1}.", requirements.MinimumMemory, preferredServer.Memory);
			return new LoadBalancedOperation(preferredServer);
		}
		return BeginOperation(requirements, availableServers);
	}
}
