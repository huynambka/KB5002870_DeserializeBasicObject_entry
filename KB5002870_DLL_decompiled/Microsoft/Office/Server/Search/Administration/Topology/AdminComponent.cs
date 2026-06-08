using System;

namespace Microsoft.Office.Server.Search.Administration.Topology;

public sealed class AdminComponent : Component
{
	internal override string AdminAgentName => "AdminService";

	public AdminComponent()
	{
	}

	public AdminComponent(string serverName)
		: base(serverName)
	{
	}

	public AdminComponent(Guid serverId)
		: base(serverId)
	{
	}
}
