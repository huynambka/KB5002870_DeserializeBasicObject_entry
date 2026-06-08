using System;
using System.Collections.Generic;
using Microsoft.PerformancePoint.Scorecards.ServerCommon;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.PerformancePoint.Scorecards.WebControls;

[CLSCompliant(false)]
public class ClientConnectableParameterConnections
{
	private readonly string _name;

	private readonly List<SPWebPartConnection> _connections = new List<SPWebPartConnection>();

	private bool _allConsumersAreClientConnectable = true;

	public string Name => _name;

	public bool AllConsumersAreClientConnectable => _allConsumersAreClientConnectable;

	public List<SPWebPartConnection> Connections => _connections;

	public ClientConnectableParameterConnections(string parameterName)
	{
		_name = parameterName;
	}

	public void AddConnection(SPWebPartConnection connection)
	{
		if (_allConsumersAreClientConnectable)
		{
			_allConsumersAreClientConnectable = connection.Consumer is IClientConnectable;
		}
		_connections.Add(connection);
	}
}
