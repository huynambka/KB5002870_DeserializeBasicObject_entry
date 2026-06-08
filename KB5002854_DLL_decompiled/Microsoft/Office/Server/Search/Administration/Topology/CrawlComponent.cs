using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class CrawlComponent : Component
{
	internal override string AdminAgentName => null;

	public CrawlComponent()
	{
	}

	public CrawlComponent(string serverName)
		: base(serverName)
	{
	}

	public CrawlComponent(Guid serverId)
		: base(serverId)
	{
	}
}
