using System;
using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class ClientConnectableProviderConnections
{
	private readonly IClientConnectable _provider;

	private readonly List<ClientConnectableParameterConnections> _parameters = new List<ClientConnectableParameterConnections>();

	public IClientConnectable Provider => _provider;

	public List<ClientConnectableParameterConnections> Parameters => _parameters;

	public ClientConnectableProviderConnections(IClientConnectable provider)
	{
		_provider = provider;
	}
}
