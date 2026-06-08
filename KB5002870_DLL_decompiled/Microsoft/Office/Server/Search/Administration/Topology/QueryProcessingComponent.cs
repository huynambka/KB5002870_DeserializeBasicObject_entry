using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class QueryProcessingComponent : Component
{
	internal override string AdminAgentName => "InteractionEngine";

	public QueryProcessingComponent()
	{
	}

	public QueryProcessingComponent(string serverName)
		: base(serverName)
	{
	}

	public QueryProcessingComponent(Guid serverId)
		: base(serverId)
	{
	}
}
