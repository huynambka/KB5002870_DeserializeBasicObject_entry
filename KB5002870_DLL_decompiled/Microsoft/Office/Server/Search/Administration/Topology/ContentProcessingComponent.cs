using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class ContentProcessingComponent : Component
{
	internal override string AdminAgentName => "ContentTransformation/ContentEngine";

	public ContentProcessingComponent()
	{
	}

	public ContentProcessingComponent(string serverName)
		: base(serverName)
	{
	}

	public ContentProcessingComponent(Guid serverId)
		: base(serverId)
	{
	}
}
